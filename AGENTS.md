# AGENTS.md

For AI and automation agents working in this repository. The same rules apply to human contributors.

This repository is **g0v0!resources**: it provides the textures, fonts, skins, samples, shaders and
localisation strings used by the g0v0! client. Most of the content started as upstream material and has been
modified since.

The fork was **detached from upstream on 2026-12-13**, when the history was rewritten so that every binary
asset is stored behind Git LFS. Upstream is reference material only now: §5 explains why it is no longer
merged, how the LFS-backed repository is worked with, and what must never be done to this history.

---

## 1. Non-negotiable rules

1. **Never introduce the string `osu!`** (trademark; see [README.md](README.md) and [LICENCE.md](LICENCE.md)). See §4.
2. **Do not merge or rebase `upstream/*`.** History was rewritten for Git LFS on 2026-12-13, so a merge would
   re-inject plain blobs into an LFS tree. Read §5 before touching history at all; a past bad conflict
   resolution lost work outright, and "CI is green" is not a substitute for reading it.
3. **Localisation lives in `.lang` tables, not in `.resx`.** English comes from the code and is regenerated;
   the other 45 locales are committed tables. Do not re-introduce resx. See §3.

---

## 2. Project structure

```
.
├── .github/workflows/        CI: build / localisation / release
├── assets/medals/            Medal source material + build.sh (not runtime assets, not packed)
├── osu.Game.Resources/       ← the only project directory; this is the NuGet package content
│   ├── Fonts/                Fonts (some carry their own licence file)
│   ├── Localisation/         the work surface: one table per locale
│   │   ├── en.lang               neutral culture, generated from the code - DO NOT EDIT
│   │   ├── <culture>.lang        ar, de, fil, ja, zh, zh-Hant, ... (45 of them)
│   │   ├── Web/*.cs              osu-web interface strings that live in *this* repository
│   │   └── .pruned.tsv           record of Web keys removed for having no code reference
│   ├── Localisation.targets  generates obj/…/GeneratedLocalisation/*.resx at build time
│   ├── Samples/ Shaders/ Skins/ Textures/ Tracks/ Beatmaps/
│   ├── ResourceAssembly.cs   `OsuResources.ResourceAssembly`, loaded reflectively by the client
│   └── osu.Game.Resources.csproj
├── tools/localisation/       the tooling that keeps the tables honest (§3.5)
├── LICENCE.md                CC-BY-NC 4.0 + dual-copyright notice
└── README.md                 Trademark and disclaimer notices (read first)
```

Things that bite:

- Every top-level asset directory under `osu.Game.Resources/` is mounted in the csproj via
  `<EmbeddedResource Include="Xxx\**\*" />`. **A new top-level directory must get its own entry**, or the
  assets silently fail to ship — the build stays green and the failure only appears at runtime in the client.
- The `osu.Game.Resources` namespace and assembly name are **deliberately kept**: upstream client code resolves
  the resource assembly by that path. Only the package ID is `g0v0.osu.Game.Resources`. Do not "tidy up" the
  namespace to g0v0.
- `bin/`, `obj/`, `.idea/`, `.vscode/`, `.workbuddy/` and `assets/medals/output/` are covered by `.gitignore`.
  Do not commit them.

Build (the only command needed to verify locally):

```bash
dotnet build -c Release osu.Game.Resources   # .NET 10.0.x, net10.0
```

It takes ~15 s, most of which is regenerating and compiling 6,200 resource sets from the tables.

---

## 3. Localisation strings

### 3.1 Where a string comes from

A localised string is assembled from **two repositories**, and there are exactly three places a string can
live:

| Place | Content | Who owns it |
|---|---|---|
| client, `osu.Game/Localisation/<X>Strings.cs` | key constants + English text | the client repository |
| this repo, `Localisation/Web/<X>Strings.cs` | key constants + English text for the embedded web pages | this repository |
| this repo, `Localisation/<culture>.lang` | key → translation | this repository |

`Localisation/en.lang` is **generated** from the two `*Strings.cs` trees and carries the English text with §4's
brand normalisation applied. Everything else is a translation table.

At runtime `ResourceManagerLocalisationStore` catches `MissingManifestResourceException` and returns null, so
**a wrong or missing key produces no error at all** — just a string that stays English forever. That is why the
checks in §3.5 exist.

### 3.2 How the table becomes a resource

`Localisation.targets` runs a small MSBuild task before `PrepareResourceNames`:

1. every `[section]` in a `.lang` file becomes `obj/Release/net10.0/GeneratedLocalisation/<section>[.<culture>].resx`;
2. `ManifestResourceName` is set to the file name verbatim, so the assembly carries
   `osu.Game.Resources.Localisation.Editor` (neutral) and `osu.Game.Resources.Localisation.Editor.zh` (in the
   `zh/` satellite assembly) — byte-identical to what the hand-written resx used to produce.

A section is the full manifest resource name because that is what the game asks for; the generated resx is
named after it verbatim. **Never rename a section.**

### 3.3 Editing a translation

- The key must already exist in `en.lang`, i.e. in the C# `getKey(@"...")` call. A key that is not declared
  there can never be looked up; `check_lang.py` fails on it (stale).
- Edit only the `<culture>.lang` you mean to change. **Do not edit `en.lang`** — it is regenerated, and CI
  fails when it is out of date (§3.5).
- Keys are lowercase `snake_case`, optionally dot-grouped (`show.extra.kudosu.title`).
- Values are written on one line. `\n`, `\r`, `\t`, `\\` and `\uXXXX` are escapes; a value that starts or ends
  with a space writes it as `\u0020`, because otherwise a formatter will eat it:

```
supporter_first=\u0020已成为支持者，感谢你的慷慨支持！
```

- Keep the section and key order. A one-string change should produce a one-line diff. If the diff shows a
  whole-file replacement, the tool reformatted the file — start over.
- Files are LF (see `.gitattributes`). Do not let an editor convert them.

### 3.4 Changing an English string

1. Change the C# literal (and its `getKey` if the key changes) in the client or in `Localisation/Web/`.
2. Before rebuilding, snapshot the tables, then regenerate:

```bash
python -I tools/localisation/scan_strings.py osu.Game.Resources/Localisation/en.lang
```

3. Remove or add the same key in the translations you maintain (`zh`, `zh-Hant`). The other locales are no
   longer fed automatically (§5.2); a missing key falls back to English, which is a legitimate state.
4. `python -I tools/localisation/check_lang.py osu.Game.Resources/Localisation --code <client checkout>`.

`scan_strings.py` reads `$G0V0_OSU_PATH` (default `../osu`) for the client tree and always includes
`Localisation/Web` from this repository.

### 3.5 Checks

| Tool | Question | Fails on |
|---|---|---|
| `scan_strings.py … --check` | does `en.lang` still match the code? | any difference |
| `check_lang.py <dir> --code <checkout>` | are the tables consistent and on-brand? | stale key/section, `osu!`, outdated `en.lang` |
| `dotnet build` | does a duplicate key or a bad escape break the task? | MSBuild error |

`check_lang.py` reports missing translations and placeholder mismatches (`{0}` vs none) but does not fail on
them: upstream translations legitimately spell shortcuts out ("Ctrl-O" instead of `{0}`), so that noise is
not a gate. `--strict` turns both into failures, `--all` lists every missing key.

### 3.6 Brand normalisation is part of the pipeline

`tools/localisation/trademark.py` is applied to **every** value that enters a table, including English:

- `osu!<client or service brand>` (stable, lazer, supporter, direct, store, news, developer, and their localised
  stems) loses the prefix — `osu!stable` → `stable`, `osu!supporter` → `supporter`. The fork has no such
  release, tier or service by that name, so `g0v0!stable` would be a false claim.
- any other `osu!` → `g0v0!`.
- a small `KEEP` set names the upstream project on purpose (the disclaimer) and is left alone.

Do not hand-fix brand strings in a table: fix the code, or extend the rules, so any future import applies the
same rule instead of looking like a fork edit (§5.6).

---

## 4. Trademark wording: no `osu!`

This repository is distributed as a rebrand fork. User-visible strings, new assets, comments and documentation
**must not contain `osu!`**. Use `g0v0!` or neutral wording (`the game`, `the client`).

Where the boundary sits:

- **Cannot be changed**: the `osu.Game.Resources` namespace / assembly / package prefix, section names and
  `*Strings` class names, and the `.osu` file format. These are compatibility contracts. (`.osu` has no `!`, so
  no rule touches it.)
- **The one nominative exception**: `Disclaimer.community_project_paragraph` names ppy and the upstream project;
  it is in `trademark.KEEP` and must stay.
- **Sync used to re-inject them.** Commit `49bb984a` exists precisely because an upstream translation sync
  brought forbidden strings back. `trademark.py` ran on that path for exactly that reason (§5.6). Upstream is
  no longer merged (§5.2), but `check_lang.py` remains the gate for anything that does arrive.
- `osu!` appearing in an upstream PR is read-only: make the change on the fork side.

Self-check:

```bash
python -I tools/localisation/check_lang.py osu.Game.Resources/Localisation      # brand gate
grep -rn "osu!" --include=*.lang osu.Game.Resources/Localisation                 # what it looks at
```

---

## 5. History policy: Git LFS, and the retired upstream sync

### 5.1 The repository is LFS-backed, and history was rewritten on 2026-12-13

Every binary asset — `*.png`, `*.wav`, `*.mp3`, `*.ogg`, `*.jpg`, `*.jpeg`, `*.ttf`, `*.otf`, `*.osz` — goes
through Git LFS (the rules are in `.gitattributes`). The entire history was rewritten to achieve that
(`git lfs migrate import --everything`), so **every commit hash from before 2026-12-13 is gone**. The old
history survives only in the backup mirror and in clones made before that date.

Working rules:

- **Run `git lfs install` before cloning.** Without the filter registered, a checkout writes 130-byte pointer
  files into the working tree, `dotnet build` packs them into the assembly, and the build still reports
  success. That silent failure is what the rest of this section exists to prevent.
- **See 130-byte files starting with `version https://git-lfs.github.com/spec/`?** That is a pointer, not an
  asset. Run `git lfs install --local && git lfs checkout`.
- **`git lfs pull`** fetches real content for the current checkout; `git lfs ls-files` lists what is tracked.
- **Never `git lfs prune`.** It drops objects that no ref reaches, and the local cache is the only copy of
  every historical revision. Pruning after a rewrite can lose versions that history still references.
- **Never rewrite history again.** No `git filter-repo`, no second `migrate`, no `--amend` on pushed commits.
  A second rewrite changes every hash again and strands every collaborator.
- Local `.git` is deliberately larger than the clone it produces (446 MB of LFS objects against a 32 MiB
  pack). That cache is what makes checking out an old revision work offline.

### 5.2 Why `upstream/*` is no longer merged

Three independent reasons, any one of which is enough:

1. **LFS vs plain blobs.** Upstream stores the same assets as ordinary blobs. Merging it writes those blobs
   back into the object graph, so a path ends up sometimes a blob and sometimes a pointer. Every diff then
   shows the file as modified, and every asset conflict becomes "pointer vs binary".
2. **Rewritten history.** Both sides descend from commits that no longer exist on this side, so `git merge`
   sees unrelated histories for identical content.
3. **resx vs `.lang`.** `v2` carries compressed `.lang` tables and no resx. Merging a resx-era branch into it
   resolves into thousands of modify/delete conflicts and, in the best case, resurrects 5,000 deleted files.

The fork was detached from upstream on purpose. Reading upstream for reference is fine; merging it is not.
When a specific upstream asset is wanted, copy the file in as a normal commit — the `clean` filter turns it
into an LFS pointer on `git add`, which is exactly what the rest of the tree looks like.

### 5.3 Branch layout

| Branch | Content | Role |
|---|---|---|
| `v2` | `.lang` tables | the branch that is built, tagged and released; **all new work goes here** |
| `g0v0-master` | the resx-era tree, tracks `g0v0/master` | historical; never merge this into `v2` |
| `master` | upstream ppy mirror (`origin/master`) | historical, frozen |

`g0v0-master` and `master` are kept only so older history stays reachable. Translations used to move between
them **at the content level** (resx in, three-way merge, tables out); that path is retired with the rest of §5.

### 5.4 Incident record (historical, still instructive)

Two precedents, different causes, identical outcome — **fork work disappears inside a merge commit and is very
hard to recover afterwards**:

- **`f726298e`** (`Merge remote-tracking branch 'upstream/master'`): conflict resolution took the upstream side
  wholesale, so fork-side localisation files were eaten. Fork-only files that upstream does not have vanished
  outright.
- **`b598e03f`** (`Revert localizations around score submission`): the clean-up afterwards, restoring
  `ScoreSubmission.resx` / `ScoreSubmission.zh.resx` from upstream content. **That is damage control, not a
  process.**

Loss takes exactly two shapes, and neither is obvious in a diff:

1. a fork-only file does not exist upstream, so resolving in favour of `theirs` deletes it wholesale;
2. a fork rewrite (de-branding, reworded copy) is overwritten by the upstream version — the file survives, the
   content reverts to upstream.

resx files are the worst case: they are one file made of many small entries, so `git checkout --ours/--theirs`
on a single file is a bet on an entire language or an entire screen — and the usual loss is dozens of
translations. **This is why `v2` no longer has them.**

### 5.5 Merging upstream into `g0v0-master` (retired — do not perform)

Nothing below may be run today: every step assumes plain blobs and pre-rewrite hashes. It is kept because the
conflict rules still describe exactly how fork work disappears, and that reasoning holds for any future
three-way merge of asset trees.

```bash
# 0. Three remotes: upstream=ppy/osu-resources, origin=personal fork, g0v0=GooGuTeam/g0v0-resources
git switch g0v0-master
git fetch upstream --prune

# 1. Before merging, record the current file list as a baseline
git ls-tree -r --name-only HEAD > .git/pre-merge-files.txt
git log --oneline upstream/master..HEAD > .git/fork-commits.txt   # fork-only commits; read them one by one

# 2. Merge (do not one-shot it with -X ours / -X theirs)
git merge upstream/master
```

Conflict rules:

- **Never** run `git checkout --ours <file>` / `--theirs <file>` on a whole `.resx`.
- Never `git merge -X ours` / `-X theirs`: it treats conflicts and non-conflicting changes together, which is the
  most common source of silent loss.
- Resolve `.resx` conflicts **key by key**: keep keys upstream added, keep fork rewrites of existing keys. If you
  cannot tell, stop and ask — do not guess.
- Binary asset conflicts (png/wav/mp3/font): keep the fork version by default; take upstream only when updating
  that asset is the actual point of this sync.

```bash
# 3. Post-merge checks, all required
git ls-tree -r --name-only HEAD > .git/post-merge-files.txt
comm -23 .git/pre-merge-files.txt .git/post-merge-files.txt   # must be empty
git log --diff-filter=D --summary HEAD^1..HEAD                # every deletion must be explainable
```

### 5.6 Moving the result into `v2` (retired)

This described how the `.lang` tables were kept in step with the resx-era tree. It cannot run: `.upstream-base`
records a ref whose commit no longer exists on this side. It is kept as the specification of the per-key merge
semantics and its two guards — `en.lang` ordering, and `trademark.py` applied to both sides — which remain the
right rules if a one-off import is ever needed.

```bash
git switch v2
python -I tools/localisation/sync_upstream.py osu.Game.Resources/Localisation \
    --repo . --base "$(cat osu.Game.Resources/Localisation/.upstream-base)" \
    --target g0v0-master --report /tmp/l10n-sync.txt
```

The merge is per key, `ours` = the table, `base` = resx at `.upstream-base`, `theirs` = resx at the target:

| Situation | Result |
|---|---|
| upstream has no translation | ours stays — upstream deleting a translation does not erase ours |
| we have no translation | theirs is taken |
| we never changed it (`ours == base`) | theirs is taken, upstream updates flow through |
| upstream did not change it | ours stays |
| **both changed it** | **ours stays and the key is reported as a conflict** — review them one by one |

Two guards make this safe: keys are emitted in `en.lang` order, so keys the code no longer declares cannot come
back (that is also how the Web prune stays pruned, without a separate drop list); and every value on both sides
passes through `trademark.py`, so a resx that still says `osu!` compares equal to the cleaned table instead of
looking like a fork edit.

Afterwards:

1. read every reported conflict and keep the better text;
2. `check_lang.py` must pass;
3. write the target commit into `.upstream-base` in the same commit;
4. do not touch `en.lang` — English is code, not upstream (§3.1).

### 5.7 After damage

- Do not `git reset --hard` or force-push pushed merge history; that discards work others have built on it.
- Do what `b598e03f` did: **add a commit that restores the lost content**, with a message saying what was lost
  and which parent it came from. Dirty but traceable history beats clean history with missing content.
- Restore with `git show <known-good-commit>:<path>`; if a file was never committed, look for the blob: an
  accidental `git add` leaves it in `.git/objects` even after `git restore --staged`
  (`git cat-file --batch-all-objects`), which is how the uncommitted `ManageScreen` translations were recovered
  on 2026-12-12.

---

## 6. Commits and CI

- Commit messages are English and imperative (`Remove ...`, `Fix ...`, `Merge ...`). When strings change, say in
  the body whether keys were added or translations rewritten, and whether trademark wording was handled.
- One PR, one thing. Do not mix localisation with asset or build changes.
- CI:
  - **Every workflow checks out with `lfs: true`.** Without it the working tree holds pointers, the packaged
    assembly ships broken resources, and the build stays green (§5.1). A new workflow needs that option too.
  - `Build` — `dotnet build -c Release osu.Game.Resources` (push + PR).
  - `Localisation` — PR / push to `master` / manual. Checks out `osu.Game/Localisation` from `g0v0-team/g0v0@v2`
    and runs `scan_strings.py --check` plus `check_lang.py`. It goes red when strings change in the client and
    `en.lang` has not caught up — that is a real signal, not a false positive.
  - `Release` — triggered only by a `v*-g0v0` tag (or a manual dispatch with a version). The package version is
    derived from the tag (`v2026.913.0-g0v0` → NuGet `2026.913.0`). A pointer-laden package published here
    reaches NuGet.org permanently, so `lfs: true` is not optional on this one either.
- Do not bump `<Version>` in the csproj by hand to release; the tag is the entry point.

---

## 7. Explicitly out of bounds

- Do not commit `bin/`, `obj/`, generated medal output, or IDE/agent configuration.
- Do not re-add `.resx` files, and do not merge `g0v0-master` into `v2`.
- Do not merge or rebase `upstream/*`, and do not rewrite history again (§5.2, §5.1).
- Do not run `git lfs prune` (§5.1), and do not commit a 130-byte pointer where an asset belongs.
- Do not hand-edit `en.lang`; do not reorder or bulk-"format" a `.lang` file.
- Do not translate keys that `en.lang` does not declare.
- Do not "unify" the `osu.Game.Resources` namespace or the packaged assembly name.
- Do not chase a merge until the conflict list is empty — emptying it usually costs content.
- Do not delete the standalone licence files inside the font directories.
