r'''Scans the *Strings.cs classes and writes the English base table (en.lang).

Every `new TranslatableString(getKey(<key>), <English> ...)` in a class that declares
`private const string prefix = ...` becomes `[prefix]` / `key=English`. The English text lives in
code (it is also the runtime fallback), so en.lang is always regenerated, never hand-edited.

Two sources make up this repository's English text:

  * the client checkout (`$G0V0_OSU_PATH`, default `../osu`), `osu.Game/Localisation/*Strings.cs`
  * this repository itself, `osu.Game.Resources/Localisation/Web/*Strings.cs`

Section names are the `prefix` constants verbatim - in g0v0 these already are the manifest resource
names (`osu.Game.Resources.Localisation.*`), which is exactly the name the generated resx carries.

Every value is passed through `trademark.apply()`, so en.lang is code text with the upstream brand
normalised (AGENTS.md §4). `--check` applies the same rules, so the two never disagree.

String literals are lexed properly: regular, verbatim (@"..."), raw ("""...""", multi-line with
indentation removal) and `+` concatenation of literals. Comments and char literals are skipped.

Usage:
    python -I scan_strings.py --root <dir> [--root <dir> ...] <en.lang>          # write
    python -I scan_strings.py --root <dir> ... <en.lang> --check                 # exit 1 if stale
    python -I scan_strings.py <en.lang> --check                                  # default roots
'''

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import langfile  # noqa: E402
import trademark  # noqa: E402

SKIP_DIRS = {'bin', 'obj', '.git', 'artifacts', 'publish', 'TestResults', 'Templates', 'node_modules'}

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def default_roots():
    osu = os.environ.get('G0V0_OSU_PATH') or os.path.join(os.path.dirname(REPO), 'osu')
    return [
        os.path.join(REPO, 'osu.Game.Resources', 'Localisation', 'Web'),
        os.path.join(osu, 'osu.Game', 'Localisation'),
    ]


class LexError(Exception):
    pass


def _regular(src, i):
    """src[i] == '"'; returns (value, end)."""
    out = []
    i += 1
    while True:
        if i >= len(src):
            raise LexError('unterminated string')
        c = src[i]
        if c == '"':
            return ''.join(out), i + 1
        if c == '\n':
            raise LexError('newline in string')
        if c == '\\':
            e = src[i + 1]
            simple = {'n': '\n', 't': '\t', 'r': '\r', '0': '\0', '"': '"', "'": "'", '\\': '\\', 'a': '\a', 'b': '\b',
                      'f': '\f', 'v': '\v'}
            if e in simple:
                out.append(simple[e])
                i += 2
            elif e == 'u':
                out.append(chr(int(src[i + 2:i + 6], 16)))
                i += 6
            elif e == 'U':
                out.append(chr(int(src[i + 2:i + 10], 16)))
                i += 10
            elif e == 'x':
                j = i + 2
                while j < len(src) and j < i + 6 and src[j] in '0123456789abcdefABCDEF':
                    j += 1
                out.append(chr(int(src[i + 2:j], 16)))
                i = j
            else:
                raise LexError(f'unknown escape \\{e}')
            continue
        out.append(c)
        i += 1


def _verbatim(src, i):
    """src[i] == '"' of @"..."; returns (value, end)."""
    out = []
    i += 1
    while True:
        if i >= len(src):
            raise LexError('unterminated verbatim string')
        if src[i] == '"':
            if i + 1 < len(src) and src[i + 1] == '"':
                out.append('"')
                i += 2
                continue
            return ''.join(out), i + 1
        out.append(src[i])
        i += 1


def _raw(src, i):
    """src[i:] starts with 3+ quotes; returns (value, end)."""
    n = 0
    while src[i + n] == '"':
        n += 1
    delim = '"' * n
    start = i + n
    end = src.find(delim, start)
    if end < 0:
        raise LexError('unterminated raw string')
    body = src[start:end]
    if '\n' not in body:
        return body, end + n
    # multi-line: drop the opening line break, and the closing line's indentation from every line
    lines = body.replace('\r\n', '\n').split('\n')
    if lines[0].strip():
        raise LexError('raw string content must start on a new line')
    indent = lines[-1]
    if indent.strip():
        raise LexError('raw string closing delimiter must be on its own line')
    content = []
    for line in lines[1:-1]:
        if line.strip() and not line.startswith(indent):
            raise LexError('raw string line is less indented than the closing delimiter')
        content.append(line[len(indent):] if line.strip() else '')
    return '\n'.join(content), end + n


def tokenize(src):
    """Yields ('str', value) | ('id', name) | ('p', char). Interpolated strings yield ('istr', raw)."""
    i = 0
    n = len(src)
    while i < n:
        c = src[i]
        if c in ' \t\r\n':
            i += 1
        elif src.startswith('//', i):
            j = src.find('\n', i)
            i = n if j < 0 else j
        elif src.startswith('/*', i):
            j = src.find('*/', i + 2)
            i = n if j < 0 else j + 2
        elif c == "'":
            j = i + 1
            while src[j] != "'":
                j += 2 if src[j] == '\\' else 1
            i = j + 1
        elif src.startswith('"""', i):
            v, i = _raw(src, i)
            yield 'str', v
        elif c == '"':
            v, i = _regular(src, i)
            yield 'str', v
        elif src.startswith('@"', i):
            v, i = _verbatim(src, i + 1)
            yield 'str', v
        elif c == '$' or (c == '@' and i + 1 < n and src[i + 1] == '$'):
            # interpolated: find the literal and skip it, keeping its raw text
            j = i
            while src[j] in '$@':
                j += 1
            verbatim = '@' in src[i:j]
            if src.startswith('"""', j):
                _, k = _raw(src, j)
            elif verbatim:
                _, k = _verbatim(src, j)
            else:
                k = j + 1
                depth = 0
                while True:
                    ch = src[k]
                    if ch == '\\':
                        k += 2
                        continue
                    if ch == '{':
                        depth += 1
                    elif ch == '}':
                        depth -= 1
                    elif ch == '"' and depth == 0:
                        break
                    k += 1
                k += 1
            yield 'istr', src[i:k]
            i = k
        elif c.isalpha() or c == '_':
            j = i
            while j < n and (src[j].isalnum() or src[j] == '_'):
                j += 1
            yield 'id', src[i:j]
            i = j
        else:
            yield 'p', c
            i += 1


def _string_expr(toks, k):
    """Parse STR ( + STR )* starting at toks[k]; returns (value, next index) or (None, k)."""
    if toks[k][0] != 'str':
        return None, k
    value = toks[k][1]
    k += 1
    while k + 1 < len(toks) and toks[k] == ('p', '+') and toks[k + 1][0] == 'str':
        value += toks[k + 1][1]
        k += 2
    return value, k


def scan_file(path):
    with open(path, encoding='utf-8-sig') as f:
        src = f.read()
    toks = list(tokenize(src))
    prefix = None
    entries = []
    problems = []
    for k, t in enumerate(toks):
        if t == ('id', 'prefix') and k >= 2 and toks[k - 1] == ('id', 'string') and toks[k - 2] == ('id', 'const') \
                and toks[k + 1] == ('p', '='):
            prefix, _ = _string_expr(toks, k + 2)
        if t == ('id', 'TranslatableString') and toks[k + 1] == ('p', '(') and toks[k + 2] == ('id', 'getKey') \
                and toks[k + 3] == ('p', '('):
            key, j = _string_expr(toks, k + 4)
            if key is None or toks[j] != ('p', ')') or toks[j + 1] != ('p', ','):
                problems.append(f'{path}: unrecognised getKey call near token {k}')
                continue
            text, j2 = _string_expr(toks, j + 2)
            if text is None or toks[j2] not in (('p', ','), ('p', ')')):
                problems.append(f'{path}: key {key!r}: English text is not a plain string literal')
                continue
            entries.append((key, text))
    return prefix, entries, problems


def scan(roots):
    sections = {}
    problems = []
    total = 0
    for root in roots:
        if not os.path.isdir(root):
            problems.append(f'{root}: not a directory')
            continue
        for dp, dns, fns in os.walk(root):
            dns[:] = sorted(d for d in dns if d not in SKIP_DIRS)
            for fn in sorted(fns):
                if not fn.endswith('.cs'):
                    continue
                path = os.path.join(dp, fn)
                with open(path, encoding='utf-8-sig') as f:
                    if 'getKey(' not in f.read():
                        continue
                prefix, entries, probs = scan_file(path)
                problems += probs
                if not entries:
                    continue
                if prefix is None:
                    problems.append(f'{path}: has getKey entries but no const prefix')
                    continue
                sec = sections.setdefault(prefix, {})
                for key, text in entries:
                    total += 1
                    text = trademark.apply_value(prefix, key, text.replace('\r\n', '\n'))
                    if key in sec and sec[key] != text:
                        problems.append(f'{path}: [{prefix}] {key!r} has two different English texts')
                    sec[key] = text
    return dict(sorted(sections.items())), total, problems


HEADER = """Generated by tools/localisation/scan_strings.py from the *Strings.cs classes.
Do not edit: the English text lives in code. Re-run the scanner after changing strings.

Both sides of this repository contribute: osu.Game/Localisation in the client checkout, and
osu.Game.Resources/Localisation/Web here. Values are passed through tools/localisation/trademark.py,
so the upstream brand never appears here even when the C# literal still carries it."""


def main():
    args = []
    roots = []
    argv = sys.argv[1:]
    i = 0
    while i < len(argv):
        a = argv[i]
        if a == '--root':
            roots.append(argv[i + 1])
            i += 2
        elif a.startswith('--'):
            i += 1
        else:
            args.append(a)
            i += 1
    if len(args) != 1:
        print(__doc__)
        sys.exit(2)
    out = args[0]
    if not roots:
        roots = default_roots()

    sections, total, problems = scan(roots)
    for p in problems:
        print('warning:', p, file=sys.stderr)
    keys = sum(len(v) for v in sections.values())
    print(f'{len(sections)} sections, {total} declarations, {keys} unique keys')

    if '--check' in sys.argv:
        current = langfile.read(out) if os.path.exists(out) else {}
        if current != sections:
            missing = sorted(set(sections) - set(current))
            extra = sorted(set(current) - set(sections))
            for s in missing[:10]:
                print(f'  missing section {s}', file=sys.stderr)
            for s in extra[:10]:
                print(f'  stale section {s}', file=sys.stderr)
            for s in sorted(set(sections) & set(current)):
                a, b = sections[s], current[s]
                for k in sorted(set(a) - set(b))[:5]:
                    print(f'  missing key [{s}] {k}', file=sys.stderr)
                for k in sorted(set(b) - set(a))[:5]:
                    print(f'  stale key [{s}] {k}', file=sys.stderr)
                for k in sorted(set(a) & set(b)):
                    if a[k] != b[k]:
                        print(f'  text differs [{s}] {k}: {b[k]!r} -> {a[k]!r}', file=sys.stderr)
            print(f'{out} is out of date; re-run without --check', file=sys.stderr)
            sys.exit(1)
        print(f'{out} is up to date')
        return
    langfile.write(out, sections, HEADER)


if __name__ == '__main__':
    main()
