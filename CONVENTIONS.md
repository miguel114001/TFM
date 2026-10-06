# Code conventions — L'Anada Eterna

Decisions confirmed during project setup. Enforced where possible by `.editorconfig`.

## Language
- Code, identifiers, comments and asset names: **English**.
- Thesis documentation (memoria): Catalan.

## Project structure
All project content lives under `Assets/_Project/`. `Assets/Settings/` (URP) stays as created by Unity. `SampleScene` lives in `Assets/_Project/Scenes/`.

```
Assets/_Project/
├── Core/
├── Cards/            Scripts/, Data/, Prefabs/
├── Combat/           Scripts/, Data/, Prefabs/
├── EnemyAI/          Scripts/, Data/
├── MapGeneration/    Scripts/, Data/
├── UI/
├── Art/              Sprites/, Fonts/, Materials/, Shaders/, VFX/
├── Audio/            Music/, SFX/
└── Scenes/
```

Code and data are organized by feature; art and audio by type. Create, move and rename folders and assets only from Unity's Project panel, so `.meta` files follow.

## Namespaces
Root namespace: `AnadaEterna`, with one sub-namespace per system. The `_Project` folder name is not part of the namespace.

`AnadaEterna.Core`, `AnadaEterna.Cards`, `AnadaEterna.Combat`, `AnadaEterna.EnemyAI`, `AnadaEterna.MapGeneration`, `AnadaEterna.UI`

Unity's Root namespace setting is `AnadaEterna`. A new script may come out with only the root namespace; adjust it to the system's namespace.

No assembly definitions for now (single default assembly). Namespaces are the only boundary between systems until that changes.

## Dependencies between systems
Allowed direction: `Core` is used by `Cards`, and `Combat` uses `Cards` and `Core`. `Cards` must not depend on `Combat`. No cycles. Without assembly definitions this is a rule, checked by reviewing `using` directives and namespaces.

## Naming
- Classes, structs, enums, methods, properties, events: `PascalCase`.
- Interfaces: `IPascalCase` (e.g. `ICardEffect`).
- Private fields: `camelCase`, no underscore prefix. Use `this.` to distinguish a field from a parameter with the same name.
- Local variables and parameters: `camelCase`.
- One class per file; file name equals class name.
- Fields exposed in the Inspector: `[SerializeField] private`, not `public`.
- `ScriptableObject` classes use the suffix `Data` (e.g. `CardData`). The base class of card effects is `CardEffectData`.
- Asset names use a type prefix: `Card_Strike`.

## Formatting
- Standard C# style: opening brace on its own line.
- 4-space indentation, UTF-8, final newline.

## Unity and Git
- Asset Serialization: Force Text. Version Control Mode: Visible Meta Files. Commit every `.meta` file.
- `.gitattributes` sends binaries (images, audio, fonts, models, PDF...) to Git LFS. After adding the first binary, check that it appears in `git lfs ls-files`.
- `ScriptableObject` assets are shared: never store per-run or per-combat state in them.
- Enums are serialized as numbers: only append new values at the end, never insert in the middle.

## Testing
- Verification is manual for now. Automated tests are deferred because the code under test would need its own assembly definition.

## Not decided yet
- `Data` suffix for other data types (`EnemyData`, `RelicData`...).
- Naming of constants, public fields and enum members.
- Asset prefixes for types other than cards.
- Scene naming.
- Input and UI technology.
- Naming convention for text keys.
