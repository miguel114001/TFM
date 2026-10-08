# CLAUDE.md — L'Anada Eterna

Unity 6.3 LTS project (Universal 2D / URP). Roguelike deckbuilder developed as a Master's thesis (TFM). Read this file first, then `CONVENTIONS.md` and `TASQUES-sistema-cartes.md`.

## How to work with the user (always applies)

- **Ask, don't assume.** If anything about the approach is ambiguous or you have any doubt, ask and let the user clarify. Never take a design decision without confirmation when the approach is not clear.
- **Read-only by default.** Do not run commands, builds or tests. Do not create, edit, move or delete files in the repo unless the user explicitly asks for that specific change in the current message. Never stage, commit, push or touch Git history: the user handles all Git operations. Reading files is fine.
- **Plans and structures before code.** The user usually asks for approaches, structures and trade-offs rather than finished code. Present options with their consequences and let the user decide. Give code only when asked, and say it has not been compiled.
- **Task breakdown before each system.** Before implementing a system, prepare a structure of tasks and subtasks the user can track (GitHub Projects: epic, sub-issues, checklist items). No hour estimates.
- **Feedback loop.** You cannot open Unity. The user compiles, tests and reports console errors, screenshots or Inspector state.
- **Language.** Talk to the user in Spanish (the user writes in Spanish). Code, identifiers, comments and asset names in English. Thesis text in Catalan.
- **AI use is declared in the thesis.** The user must declare AI-assisted work, so make clear what you proposed.

## Project context

- Three technical pillars, all non-negotiable: (1) cards and combat system, (2) utility-based enemy AI, (3) seed-based procedural map generation.
- Methodology: Scrumban, vertical slice, iterative. Build a minimal playable cycle first, then widen. Decisions are taken just before the task that needs them.
- Current focus: the cards system epic (`TASQUES-sistema-cartes.md`), in iterations A (minimal slice), B (generalize), C (deck). T0 and T1 are done.
- Deadline: 23/12/2026, about 10 h/week. If scope must shrink, cut content, never the three pillars.
- MVP content targets: 1 act (about 15 nodes), 25–35 cards, 5–6 relics, 6–8 normal enemies, 2 elites, 1 boss, 1 playable character.
- Setting (flavor only): eternal vigil of the Last Judgement, Catalan folklore (Comte Arnau, Cant de la Sibil·la).

## Confirmed design decisions

- Turn-based combat, no grid.
- A single energy resource; each card has an integer cost.
- Cards are `ScriptableObject`s (`CardData`). Effects are `ScriptableObject`s too, with base class `CardEffectData`. The effect asset holds only the logic, shared by every card that uses it. The values (the 6 in "6 damage") live on each card. Effects must hold no mutable state.
- "Reusable" means reusable inside this project: shared code, inheritance, patterns. Do not design for export to other projects.
- The player's deck supports adding and removing cards during a run.
- Enemy AI is utility-based (context, action scores, selection), not fixed probability tables. Enemies show their intent. The AI must be readable and fair, not oppressive.
- Map: layered graph, guaranteed connectivity, weighted node types, seed-based.
- Everything is built from scratch; no third-party card framework.

## Cards system decisions (confirmed)

- **Texts:** `CardData` stores a name key (`cardName`) and a description key (`cardDescription`) (handwritten text keys), never literal text. English only for now; the real localization system (Catalan, Spanish) is deferred and optional. English texts live in one central JSON table in Core.
- **Description:** a template with named placeholders (for example "Deal {damage} damage"), filled at runtime from the card's effect entries. Each effect asset publishes its own placeholder name.
- **Card data:** `CardData` has an integer cost (`cardCost`, `[Min(0)]`), an image (`cardImage`, `Sprite`) and a list of effect entries, executed in list order. Serialized fields are private with `[SerializeField]` and use the `card` prefix: `cardName`, `cardDescription`, `cardCost`, `cardImage` (the name of the effect entries field is not decided yet). Each entry holds a reference to a `CardEffectData` asset, an integer amount and a target (fixed minimal fields; revisit when the second effect appears).
- **Targets:** Self, SelectedEnemy, AllEnemies, RandomEnemy (append new enum values at the end). The target is declared on the entry, not on the effect asset. Only SelectedEnemy makes the player pick an enemy: a card requires selection if any entry targets SelectedEnemy. Cards may mix entries.
- **What an effect sees:** interfaces in Core (for example something that can receive damage) and an execution context object (source, resolved targets, entry values). Effects act through direct operations on those interfaces.
- **Playability:** Combat validates it (energy and selection), deducts the energy and runs the card. `CardData` only exposes its cost and whether it requires selection.
- **Execution:** a thin central executor in Combat (formerly `EffectResolver`) receives the card, the source and the selected enemy, resolves the concrete targets (including random ones), builds the context and runs the entries in order. In the cards epic a provisional version lives in the sandbox. Effects run synchronously and raise events; UI and animations react to the events.
- **Dependencies:** Core, then Cards, then Combat. Cards must not depend on Combat. No cycles.

## Do not propose again

- Tactical grid combat, adapting a third-party card framework, Godot, or framing the project as an improvement over Slay the Spire (it is only a reference and an alternative approach).

## Open decisions (do not assume)

- Cards system: deck representation (D5), second effect (D6), whether effects declare which targets they support, naming convention for text keys, exact format and loading of the JSON text table, behavior when a key is missing, and who raises the events (the operation or the executor).
- Whether combat randomness (random target, shuffling) is reproducible with a seed. Belongs to the Combat epic.
- Whether the `Data` suffix extends to other types (`EnemyData`, `RelicData`, ...).
- Naming of constants, public fields and enum members; asset prefixes for non-card types; scene naming.
- Input and UI technology.
- Assembly definitions are deferred; automated tests are deferred until they exist.
- Commit and branch convention, decided by the user.
- Game design: HP recovery between fights, risk/reward mechanics, third character, XP formula, persistent currency and relic catalog, exact variables the utility AI evaluates.

## Repository and Unity notes

- The Unity project is at the repo root, branch `main`. Project content lives under `Assets/_Project/` (tree in `CONVENTIONS.md`).
- Folders and assets are created, moved and renamed from Unity's Project panel so their `.meta` files follow. Never suggest deleting `.meta` files.
- Asset serialization is Force Text; Version Control Mode is Visible Meta Files. `.gitattributes` sends binaries to Git LFS.
- No assembly definitions: namespaces (`AnadaEterna.*`) are the only boundary between systems. Respect the dependencies anyway (for example, Cards must not depend on concrete Combat classes).

## Thesis (memoria) notes

- Written in Catalan, formal and impersonal register.
- Slay the Spire is a comparison reference, never "surpassed" or "improved". The map generator is a reinterpretation adjusted to the project's needs, not a fix for a gap in the reference.
- Do not mention `EffectResolver` or internal class names in the introductory sections.
- Never cite a source without verifying that it exists and says what is claimed.

## Key files

- `CONVENTIONS.md`: code and naming conventions, folder tree.
- `.editorconfig`: formatting and naming rules for VS Code.
- `TASQUES-sistema-cartes.md`: task and subtask breakdown for the cards system.
