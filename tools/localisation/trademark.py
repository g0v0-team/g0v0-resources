r"""Brand normalisation for localisable text (AGENTS.md §4).

The fork must not ship the upstream trademark. Every string that reaches a `.lang` table goes
through `apply()` first, including the English one, so `en.lang` is code text *with* these rules
applied; `scan_strings.py` applies them on both write and `--check`, so the two stay in sync.

Three cases, decided by what follows `osu!`:

1. A client or service brand name - `osu!stable`, `osu!lazer`, `osu!supporter`, `osu!direct`, ...
   The brand prefix is dropped, because g0v0 has no `stable` release, no `lazer`, no supporter
   tier and no `direct` service *by that name*: keeping `g0v0!stable` would be a false claim.
   A single `-` between the two is dropped as well (`osu!-version` -> `version`).
   Translations attach local case endings to the token (`osu!n`, `osu!-t`, `osu!가`), which keeps
   working because the suffix stays glued to whatever the brand turns into.
2. Anything else - the game itself as a bare word, or compounds like `osu!-beatmap`.
   -> `g0v0!`, with the rest of the compound untouched.
3. Keys in `KEEP` - the upstream project is named on purpose (legal notice). Left alone.

Not touched: `.osu` (a file extension, no `!`, and a compatibility contract), and bare `osu`
without the bang (URLs, identifiers).

`apply()` is idempotent and order free; `violations()` is what CI gates on.
"""

import re

# (section, key) pairs whose text names the upstream project on purpose.
KEEP = {
    ('osu.Game.Resources.Localisation.Disclaimer', 'community_project_paragraph'),
}

# Prefixes that mean "this names a client/service, not the game". Matched case-insensitively
# against what follows `osu!` (after an optional `-`). Localised stems are grouped with the
# English one they translate: Finnish tukijamerkki, Turkish destekçi, Lithuanian rėmėjas,
# Japanese サポーター are all "supporter"; Catalan estable is "stable".
STRIP_PREFIXES = (
    # supporter / supporter tag
    'supporter', 'supporters',
    'tukijamerk', 'tukijaks', 'destekçi', 'rėmėj', 'サポーター',
    # release channels and clients
    'stable', 'estable', 'lazer', 'laser',
    # services
    'direct', 'store', 'news', 'developer',
)

_BRAND = re.compile(r'(?<![0-9A-Za-z])osu!', re.IGNORECASE)


def _is_strip(body):
    low = body.lower()
    return any(low.startswith(p) for p in STRIP_PREFIXES)


def apply(text):
    """Return `text` with the upstream brand replaced or removed."""
    if not text or 'osu!' not in text.lower():
        return text
    out = []
    pos = 0
    for m in _BRAND.finditer(text):
        out.append(text[pos:m.start()])
        rest = text[m.end():]
        hyphen = rest.startswith('-')
        body = rest[1:] if hyphen else rest
        if _is_strip(body):
            pos = m.end() + (1 if hyphen else 0)
            continue
        out.append('g0v0!')
        pos = m.end()
    out.append(text[pos:])
    return ''.join(out)


def apply_value(section, key, text):
    """`apply()` unless the key is allowed to keep the upstream name."""
    if (section, key) in KEEP:
        return text
    return apply(text)


def violations(texts):
    """Yield (section, key, occurrence) for every `osu!` still present."""
    for section, key, value in texts:
        if (section, key) in KEEP:
            continue
        for m in _BRAND.finditer(value):
            yield section, key, value[max(0, m.start() - 20):m.end() + 20]
