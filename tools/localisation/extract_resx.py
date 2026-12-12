r"""Imports a historical .resx tree into per-locale .lang tables.

One-shot migration helper, and afterwards the import half of an upstream sync: point it at a
checkout that still has resx (the `g0v0-master` branch keeps one) and it rewrites the matching
`<culture>.lang` from it.

Mapping: `<root>/<A>/<B>.<culture>.resx` -> section `osu.Game.Resources.Localisation.<A>.<B>`,
culture `.<culture>`; `<root>/<A>/<B>.resx` is the neutral culture (English) and is **not**
imported - English comes from the code, via scan_strings.py.

Only keys that exist in en.lang are imported, so anything the pruned/reworded code no longer
declares disappears instead of lingering. Everything else is reported, not silently dropped.
Values are normalised to `\n` and passed through trademark.apply(), which is what keeps a sync
from re-introducing the upstream brand.

Usage:
    python -I extract_resx.py <resx root> <en.lang> <out dir> [--only CULTURE ...] [--report FILE] [--dry-run]
"""

import os
import re
import sys
import collections
import xml.etree.ElementTree as ET

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import langfile  # noqa: E402
import trademark  # noqa: E402

NAMESPACE = 'osu.Game.Resources.Localisation'
# zh-Hant, pt-BR, es-419, si-LK, fil, lv ... two or three letters, optional region.
CULTURE = re.compile(r'^[a-z]{2,3}(-[A-Za-z0-9]+)?$')

def collect(root):
    """-> (culture -> section -> key -> value, problems)."""
    data = collections.defaultdict(lambda: collections.defaultdict(dict))
    problems = []
    for dp, dns, fns in os.walk(root):
        dns.sort()
        for fn in sorted(fns):
            if not fn.endswith('.resx'):
                continue
            path = os.path.join(dp, fn)
            rel = os.path.relpath(path, root).replace(os.sep, '/')
            stem = rel[:-len('.resx')]
            culture = None
            if '.' in stem:
                head, tail = stem.rsplit('.', 1)
                if CULTURE.match(tail):
                    stem, culture = head, tail
            if culture is None:
                continue
            section = NAMESPACE + '.' + stem.replace('/', '.')
            try:
                tree = ET.parse(path)
            except ET.ParseError as e:
                problems.append(f'{rel}: not well-formed XML ({e}); skipped')
                continue
            bucket = data[culture][section]
            for d in tree.getroot().iter('data'):
                key = d.get('name')
                raw = d.findtext('value')
                if raw is None:
                    raw = d.findtext('comment') or ''
                value = trademark.apply_value(section, key, raw.replace('\r\n', '\n').replace('\r', '\n'))
                if key in bucket and bucket[key] != value:
                    problems.append(f'{rel}: [{section}] {key} appears twice with different text; last wins')
                bucket[key] = value
    return data, problems


def main():
    argv = sys.argv[1:]
    only = []
    report = None
    dry = '--dry-run' in argv
    positional = []
    i = 0
    while i < len(argv):
        a = argv[i]
        if a == '--only':
            only.append(argv[i + 1])
            i += 2
        elif a == '--report':
            report = argv[i + 1]
            i += 2
        elif a.startswith('--'):
            i += 1
        else:
            positional.append(a)
            i += 1
    if len(positional) != 3:
        print(__doc__)
        sys.exit(2)
    root, en_path, out_dir = positional

    en = langfile.read(en_path)
    data, problems = collect(root)

    lines = []
    lines.append(f'resx root: {root}')
    lines.append(f'cultures found: {len(data)}')
    for culture in sorted(only or data):
        if culture not in data:
            print(f'warning: no resx for {culture}', file=sys.stderr)
            continue
        sections = data[culture]
        out = collections.OrderedDict()
        unknown_sections = []
        missing = 0
        for section in sorted(sections):
            if section not in en:
                unknown_sections.append((section, len(sections[section])))
                continue
            entries = collections.OrderedDict()
            for key in en[section]:
                if key in sections[section]:
                    entries[key] = sections[section][key]
                else:
                    missing += 1
            if entries:
                out[section] = entries
        unknown_keys = sum(1 for section, entries in sections.items() if section in en
                           for key in entries if key not in en[section])
        total = sum(len(v) for v in out.values())
        lines.append(f'{culture}: {len(out)} sections, {total} keys, {unknown_keys} dropped keys, '
                     f'{len(unknown_sections)} dropped sections, {missing} keys without a translation')
        for section, n in unknown_sections:
            lines.append(f'    dropped section [{section}] ({n} keys, no code declares it)')
        path = os.path.join(out_dir, culture + '.lang')
        if not dry:
            langfile.write(path, out, langfile.culture_header(culture))
        print(f'{culture}: {len(out)} sections, {total} keys -> {path}', file=sys.stderr)

    text = '\n'.join(lines) + '\n'
    if report:
        with open(report, 'w', encoding='utf-8', newline='\n') as f:
            f.write(text)
    print(text)
    for p in problems:
        print('warning:', p, file=sys.stderr)


if __name__ == '__main__':
    main()
