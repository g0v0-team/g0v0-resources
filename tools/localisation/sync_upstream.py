r"""Three-way merge of upstream resx translations into the .lang tables.

`v2` does not merge the branch that still carries resx - doing so would resurrect 5,000 files the
migration deleted. Translations are brought over at the content level instead, one key at a time:

    ours   = Localisation/<culture>.lang          (this branch, hand-edited)
    base   = resx at <base ref>                   (the upstream state we last synced from)
    theirs = resx at <target ref>                 (the upstream state after merging upstream/master)

Rules:

  theirs absent            -> keep ours (upstream has no opinion; a dropped upstream translation
                              does not erase ours)
  ours absent              -> take theirs (new translation)
  ours == theirs           -> keep
  ours == base             -> take theirs (we never touched it, follow upstream)
  theirs == base           -> keep ours (upstream did not touch it)
  otherwise                -> keep ours **and report a conflict**: both sides changed the same key

The neutral English table is never synced: it is generated from code, so upstream English text is
irrelevant here. Both sides are passed through trademark.apply(), so a resx side that still says
`osu!` compares equal to the cleaned .lang value instead of looking like a fork edit.

Usage:
    python -I sync_upstream.py <lang dir> --repo <git repo> --base <ref> --target <ref> [--report FILE] [--dry-run]

Typical run, after `g0v0-master` has merged upstream and `v2` needs to catch up:

    python -I tools/localisation/sync_upstream.py osu.Game.Resources/Localisation \
        --repo . --base <sha recorded in Localisation/.upstream-base> --target g0v0-master
"""

import collections
import os
import re
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import langfile  # noqa: E402
import trademark  # noqa: E402

NAMESPACE = 'osu.Game.Resources.Localisation'
SUBTREE = 'osu.Game.Resources/Localisation'
CULTURE = re.compile(r'^[a-z]{2,3}(-[A-Za-z0-9]+)?$')


def export(repo, ref):
    """Materialise <repo>:<SUBTREE> at <ref> into a temporary directory."""
    tmp = tempfile.mkdtemp(prefix='l10n-')
    archive = subprocess.run(['git', '-C', repo, 'archive', '--format=tar', ref, SUBTREE],
                             check=True, capture_output=True)
    subprocess.run(['tar', '-x', '-C', tmp], input=archive.stdout, check=True)
    return tmp


def collect(root):
    """-> culture -> section -> key -> value."""
    data = collections.defaultdict(lambda: collections.defaultdict(dict))
    for dp, dns, fns in os.walk(root):
        dns.sort()
        for fn in sorted(fns):
            if not fn.endswith('.resx'):
                continue
            path = os.path.join(dp, fn)
            stem = os.path.relpath(path, root).replace(os.sep, '/')[:-len('.resx')]
            culture = None
            if '.' in stem:
                head, tail = stem.rsplit('.', 1)
                if CULTURE.match(tail):
                    stem, culture = head, tail
            if culture is None:
                continue
            section = NAMESPACE + '.' + stem.replace('/', '.')
            bucket = data[culture][section]
            for d in ET.parse(path).getroot().iter('data'):
                bucket[d.get('name')] = trademark.apply_value(
                    section, d.get('name'),
                    (d.findtext('value') or '').replace('\r\n', '\n').replace('\r', '\n'))
    return data


def merge(ours, base, theirs):
    """-> (value or None, status) where status is one of keep/add/update/conflict/drop."""
    if theirs is None:
        # Upstream removed the translation. Ours stays: it is still a valid rendering of a key the
        # code still declares, and the next Crowdin run would not have removed it from a fork.
        return ours, 'kept-upstream-dropped' if ours is not None and base is not None else 'keep'
    if ours is None:
        return theirs, 'add'
    if ours == theirs:
        return ours, 'keep'
    if base is not None and ours == base:
        return theirs, 'update'
    if base is not None and theirs == base:
        return ours, 'keep'
    return ours, 'conflict'


def main():
    argv = sys.argv[1:]
    positional = []
    opts = {}
    i = 0
    while i < len(argv):
        a = argv[i]
        if a in ('--repo', '--base', '--target', '--report'):
            if i + 1 >= len(argv):
                print(f'{a} needs a value', file=sys.stderr)
                sys.exit(2)
            opts[a[2:]] = argv[i + 1]
            i += 2
            continue
        if a.startswith('--'):
            i += 1
            continue
        positional.append(a)
        i += 1
    if len(positional) != 1 or 'base' not in opts or 'target' not in opts:
        print(__doc__)
        sys.exit(2)
    lang_dir = positional[0]
    repo = opts.get('repo', '.')
    base_ref = opts['base']
    target_ref = opts['target']
    report_path = opts.get('report')
    dry = '--dry-run' in sys.argv

    en = langfile.read(os.path.join(lang_dir, 'en.lang'))
    base = collect(os.path.join(export(repo, base_ref), SUBTREE))
    target = collect(os.path.join(export(repo, target_ref), SUBTREE))

    counts = collections.Counter()
    conflicts = []
    # Sections and keys come from en.lang, so a key the code no longer declares cannot come back.
    for culture in sorted(set(target) | set(base)):
        path = os.path.join(lang_dir, culture + '.lang')
        ours = langfile.read(path) if os.path.exists(path) else {}
        out = collections.OrderedDict()
        for section, entries in en.items():
            merged = collections.OrderedDict()
            for key in entries:
                value, status = merge(ours.get(section, {}).get(key),
                                      base.get(culture, {}).get(section, {}).get(key),
                                      target.get(culture, {}).get(section, {}).get(key))
                counts[status] += 1
                if status == 'conflict':
                    conflicts.append((culture, section, key,
                                      base.get(culture, {}).get(section, {}).get(key),
                                      target.get(culture, {}).get(section, {}).get(key),
                                      ours[section][key]))
                if value is not None:
                    merged[key] = value
            if merged:
                out[section] = merged
        if dry:
            print(f'{culture}: {sum(len(v) for v in out.values())} keys (dry run)', file=sys.stderr)
            continue
        langfile.write(path, out, langfile.culture_header(culture))

    lines = [f'base   {base_ref}', f'target {target_ref}', '',
             '  '.join(f'{k}={v}' for k, v in sorted(counts.items())), '']
    for culture, section, key, b, t, o in conflicts:
        lines.append(f'conflict {culture} [{section}] {key}')
        lines.append(f'    base   {b!r}')
        lines.append(f'    theirs {t!r}')
        lines.append(f'    ours   {o!r}')
    text = '\n'.join(lines) + '\n'
    if report_path:
        with open(report_path, 'w', encoding='utf-8', newline='\n') as f:
            f.write(text)
    print(text)


if __name__ == '__main__':
    main()
