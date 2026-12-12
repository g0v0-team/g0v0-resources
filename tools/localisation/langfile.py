r"""Reader/writer for the `.lang` localisation tables (one file per locale).

Format (UTF-8, no BOM, LF):

    # comment
    [osu.Game.Resources.Localisation.VideoRecording]
    video_bitrate=Video bitrate
    bitrate_value={0} Mbps

- A `[section]` is the full manifest resource name of a *Strings.cs class, i.e. the assembly
  resource name the game asks for. In this repository that is `<class prefix>`, and the generated
  resx is named after it verbatim (`Localisation.targets`).
- `key=value` splits on the first `=`; keys may contain spaces and dots but not `=`, and may not
  start with `#` or `[`.
- Values escape `\\`, `\n`, `\r`, `\t`; leading/trailing spaces are written as `\u0020`
  (any `\uXXXX` is accepted when reading).
- Blank lines and `#` comment lines are ignored. Order is preserved.

The MSBuild task in osu.Game.Resources/Localisation.targets implements the same reading rules.
"""

import re

_UNESCAPE = re.compile(r'\\(u[0-9a-fA-F]{4}|.)')


def escape(value):
    out = value.replace('\\', '\\\\').replace('\n', '\\n').replace('\r', '\\r').replace('\t', '\\t')
    lead = len(out) - len(out.lstrip(' '))
    trail = len(out) - len(out.rstrip(' '))
    if lead == len(out):
        return '\\u0020' * len(out)
    return '\\u0020' * lead + out[lead:len(out) - trail] + '\\u0020' * trail


def unescape(value):
    def rep(m):
        s = m.group(1)
        if s[0] == 'u' and len(s) == 5:
            return chr(int(s[1:], 16))
        return {'n': '\n', 'r': '\r', 't': '\t', '\\': '\\'}.get(s, '\\' + s)
    return _UNESCAPE.sub(rep, value)


def culture_header(culture):
    """The one header every table carries, so a sync does not churn the files."""
    return f'{culture}. Keys must exist in en.lang; the English text lives in the code.'


def check_key(key):
    if not key or '=' in key or key[0] in '#[' or key != key.strip() or '\n' in key:
        raise ValueError(f'key cannot be represented in a .lang file: {key!r}')


def read(path):
    """-> dict section -> dict key -> value (insertion ordered)."""
    data = {}
    section = None
    with open(path, encoding='utf-8-sig') as f:
        for no, raw in enumerate(f, 1):
            line = raw.rstrip('\r\n')
            if not line.strip() or line.lstrip().startswith('#'):
                continue
            if line.startswith('[') and line.rstrip().endswith(']'):
                section = line.strip()[1:-1].strip()
                data.setdefault(section, {})
                continue
            if section is None:
                raise ValueError(f'{path}:{no}: entry before any [section]')
            if '=' not in line:
                raise ValueError(f'{path}:{no}: expected key=value')
            key, value = line.split('=', 1)
            data[section][key] = unescape(value)
    return data


def write(path, data, header=None):
    lines = []
    if header:
        lines += ['# ' + h if h else '#' for h in header.splitlines()]
        lines.append('')
    for section, entries in data.items():
        lines.append(f'[{section}]')
        for key, value in entries.items():
            check_key(key)
            lines.append(f'{key}={escape(value)}')
        lines.append('')
    with open(path, 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(lines).rstrip('\n') + '\n')
