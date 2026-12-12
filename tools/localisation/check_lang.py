r"""Consistency check for the .lang tables.

Checks, for `<Localisation dir>`:

  stale        a section or key that exists in a translation but no longer in en.lang
              -> hard failure: it can never be looked up, so it is either a typo or leftovers
  placeholders `{0}`, `{1:N0}`, ... differ between English and the translation
              -> reported; a failure with --strict. Upstream translations legitimately spell the
                 shortcut out ("Space" instead of {0}), so this starts as noise, not as a gate
  brand        `osu!` still present anywhere (trademark.py decides what counts)
              -> hard failure, AGENTS.md §4; pass --no-brand to skip
  missing      a key without a translation in a culture
              -> expected (the client falls back to English); counted, listed with --all,
                 and only a failure with --strict
  en.lang      with --code <client checkout>, en.lang must equal a fresh scan of the code

Usage:
    python -I check_lang.py <Localisation dir> [--code <osu checkout>] [--strict] [--all] [--no-brand]

Exit code 1 on stale keys, brand hits or a stale en.lang; with --strict also on missing
translations and placeholder mismatches.
"""

import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import langfile  # noqa: E402
import scan_strings  # noqa: E402
import trademark  # noqa: E402

PLACEHOLDER = re.compile(r'(?<!\{)\{(\d+)(?:[,:][^}]*)?\}(?!\})')


def placeholders(s):
    return sorted(set(PLACEHOLDER.findall(s)))


def opt(name, default=None):
    if name in sys.argv:
        return sys.argv[sys.argv.index(name) + 1]
    return default


def main():
    positional = []
    argv = sys.argv[1:]
    i = 0
    while i < len(argv):
        a = argv[i]
        if a == '--code':
            i += 2
            continue
        if a.startswith('--'):
            i += 1
            continue
        positional.append(a)
        i += 1
    if len(positional) != 1:
        print(__doc__)
        sys.exit(2)
    loc = positional[0]
    strict = '--strict' in sys.argv
    show_all = '--all' in sys.argv
    check_brand = '--no-brand' not in sys.argv
    failed = False

    en = langfile.read(os.path.join(loc, 'en.lang'))

    code = opt('--code')
    if code:
        client = os.path.join(code, 'osu.Game', 'Localisation')
        roots = [os.path.join(loc, 'Web'), client if os.path.isdir(client) else code]
        roots = [r for r in roots if os.path.isdir(r)]
        sections, _, problems = scan_strings.scan(roots)
        for p in problems:
            print('warning:', p)
        if sections != en:
            print(f'FAIL en.lang is out of date with {code}; run scan_strings.py')
            failed = True
        else:
            print('ok   en.lang matches the code')

    if check_brand:
        hits = list(trademark.violations((s, k, v) for s, e in en.items() for k, v in e.items()))
        for section, key, where in hits:
            print(f'FAIL brand [en] [{section}] {key}: {where!r}')
        if hits:
            failed = True

    cultures = sorted(f[:-len('.lang')] for f in os.listdir(loc) if f.endswith('.lang') and f != 'en.lang')
    for culture in cultures:
        tr = langfile.read(os.path.join(loc, culture + '.lang'))
        missing = stale = bad = brand = translated = total = 0

        for section, entries in en.items():
            have = tr.get(section, {})
            for key, english in entries.items():
                total += 1
                if key not in have:
                    missing += 1
                    if show_all:
                        print(f'miss {culture} [{section}] {key}')
                    continue
                translated += 1
                if placeholders(english) != placeholders(have[key]):
                    bad += 1
                    # Historical Crowdin translations spell out the shortcut ("Space", "Ctrl-O")
                    # instead of keeping {0}; not a reason to fail the build, but a reason to look.
                    print(f'warn {culture} [{section}] {key}: placeholders '
                          f'{placeholders(english)} vs {placeholders(have[key])}')
                if check_brand and trademark._BRAND.search(have[key]) and (section, key) not in trademark.KEEP:
                    brand += 1
                    print(f'FAIL {culture} [{section}] {key}: osu! in {have[key]!r}')

        for section, entries in tr.items():
            if section not in en:
                stale += len(entries)
                print(f'FAIL {culture} [{section}] section not in en.lang ({len(entries)} keys)')
                continue
            for key in entries:
                if key not in en[section]:
                    stale += 1
                    print(f'FAIL {culture} [{section}] {key}: not in en.lang')

        print(f'---- {culture}: {translated}/{total} translated, {missing} missing, {stale} stale, '
              f'{bad} placeholder mismatches, {brand} brand hits')
        if stale or brand or (strict and (missing or bad)):
            failed = True

    print(f'{len(cultures)} cultures checked')
    sys.exit(1 if failed else 0)


if __name__ == '__main__':
    main()
