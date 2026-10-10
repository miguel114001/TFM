# Registre de tasques — Sistema de cartes (versió 6)

> **Com traspassar-ho a GitHub Projects:** la secció "Èpica" és el cos de la issue èpica. Cada secció `T0…T11` és una sub-issue d'aquesta èpica; les subtasques són les caselles `- [ ]` dins del cos de cada tasca. Sense estimació d'hores. Aquesta versió substitueix la cinquena.

> **Atenció amb el tauler:** la issue #7 va néixer amb el text de la **versió 2** ("T5 — Banc de proves…"). En la numeració vigent aquell contingut és **T6**. Cal comprovar que el títol i les subtasques de les sub-issues coincideixen amb aquest document.

## Canvis respecte de la versió 5
| Versió 5 | Versió 6 |
|---|---|
| T9 i T10 pendents | Fetes. Decisions registrades. |
| T9: marcadors repetits pendents de revisar | Es manté l'avís de T8 i queda com a límit conegut. |
| T10: representació de la baralla pendent (D5) | **D5 = `CardInstance` mínima** (només guarda el seu `CardData`) i una `Deck` que treballa amb instàncies. |
| T10: `Add` i `Remove` | Es diuen `AddCard(CardData)` i `RemoveCard(CardInstance)`. La propietat de `Deck` i de `DeckData` es diu `deckCards`. |
| T11 sense proves concretes | Els criteris de l'èpica es converteixen en proves i s'hi afegeix la llista del codi provisional. |

---

# Èpica: Sistema de cartes

**Objectiu de la memòria que cobreix:** 1.2.1 — dissenyar i implementar el sistema de cartes, basat en `ScriptableObject`, on cada carta defineix els seus propis efectes, incloent-hi la incorporació i l'eliminació de cartes a la baralla del jugador.

**Abast inclòs:** `CardData`, la jerarquia d'efectes, els textos amb claus, la baralla del jugador (afegir i eliminar cartes) i un banc de proves mínim i provisional.

**Abast exclòs (altres èpiques):**
- Mà de cartes, robar i descartar, torns, gestió de l'energia durant el torn i resolució completa del combat → Combat.
- Sistema d'estats (buffs i debuffs) → Combat.
- Efecte d'escut (reserva apart que caduca a l'inici del torn del personatge) → Combat, quan hi hagi torns.
- Efectes que no actuen sobre personatges (robar cartes, guanyar energia) → Combat, quan s'hagi decidit com reben la mà i l'energia.
- Millora de cartes (estat per còpia) → treball futur, no del projecte.
- Sistema de localització definitiu i altres idiomes → ajornat, opcional.
- Avaluació dels enemics → IA. Mapa → generació procedural.
- Producció de contingut en volum (25–35 cartes) i UI definitiva de cartes.

**Com s'organitza l'èpica**
- **Iteració A — tall mínim** (T2–T6): una carta, un efecte, objectius provisionals.
- **Iteració B — generalitzar** (T7–T9): segon efecte, codi comú, reutilització i textos.
- **Iteració C — baralla** (T10).
- **Tancament** (T11).
- Cada decisió de disseny es pren just abans de la tasca que la necessita.

**Ordre previst:** T2 → T3 → T4 → T5 → T6 → T7 → T8 → T9 → T10 → T11.

**Estat:** T0–T10 fetes. Següent: T11.

**Criteri de finalització de l'èpica** (es verifica a T11)
- [ ] Es pot crear una carta des del menú d'Unity i editar-la a l'Inspector.
- [ ] Una carta executa els seus efectes sobre els objectius al banc de proves, en l'ordre de la llista.
- [ ] Dues cartes comparteixen el mateix asset d'efecte amb quantitats diferents.
- [ ] Afegir un tipus d'efecte nou no obliga a modificar cap codi d'efectes o de cartes ja existent.
- [ ] Els textos de les cartes surten de la taula JSON i la descripció es compon a partir dels valors de les entrades.
- [ ] Es poden afegir i eliminar cartes de la baralla del jugador.
- [ ] Cap error ni warning a la consola; convencions complertes.

## Registre de decisions

| Id | Decisió |
|---|---|
| D1 | `CardData` té clau de nom, clau de descripció, cost enter i imatge. No té camp d'objectiu. |
| D1b | La descripció és una plantilla amb marcadors amb nom (p. ex. "Deal {damage} damage") omplerta en execució amb els valors de les entrades. |
| D1c | Claus de text escrites a mà, només en anglès per ara. Taula central en JSON, a Core. El sistema de localització real es deixa per més endavant, si hi ha temps. |
| D2 | Cada entrada d'efecte té referència a `CardEffectData`, quantitat (enter) i objectiu. L'objectiu es declara a l'entrada. Objectius: ell mateix, enemic triat, tots els enemics i enemic aleatori. Només l'enemic triat obliga a seleccionar. Es poden barrejar entrades. |
| D2c | L'asset de l'efecte publica el nom del seu marcador (`PlaceholderName`) i es completa amb la quantitat de l'entrada. |
| D3 | Interfícies dels efectes a Core. Els efectes reben un objecte de context (font, objectius resolts, valors de l'entrada) i actuen amb operacions directes. Combat valida si una carta es pot jugar; la carta només exposa el cost i si requereix selecció. |
| D4 | Executor central fi a Combat (l'antic `EffectResolver`). Els efectes s'executen de manera síncrona i llencen esdeveniments. Les entrades s'executen sempre en l'ordre de la llista. |
| D4b | Els esdeveniments els llença el personatge que rep l'operació. Es programaran quan hi hagi un consumidor. |
| D5 | La baralla treballa amb **instàncies**: `CardInstance` mínima (només guarda el seu `CardData`) i una `Deck` que opera amb instàncies des del principi. Motius: identitat de cada còpia (per poder millorar o treure'n una de concreta en el futur) i que l'estat per còpia s'afegirà quan existeixi la mecànica. La millora de cartes és només línia de treball futur. |
| D6 | El segon efecte és **Heal** (curar). Limitat a vida; cap sistema d'estats. |
| Dependències | Core, després Cards, després Combat. Cards no depèn de Combat. |

**Decisions d'implementació preses durant T2–T10**

| Tema | Decisió |
|---|---|
| Ubicació de `EffectTarget` | `Cards/Scripts/`, namespace `AnadaEterna.Cards`. No és a Core perquè `EffectContext` no l'usa. |
| Contractes a Core | `ICharacter` (`IsAlive`, `TakeDamage`, `Heal`) i `EffectContext` (`readonly struct`: `Source`, `Targets`, `Amount`). |
| Mètode d'execució dels efectes | `ApplyEffect(EffectContext)`. |
| Nom del marcador | Propietat abstracta de només lectura `PlaceholderName`, fixa al codi de cada efecte. |
| Estructura d'entrada | `EffectEntry`: `struct` serialitzable (no pot ser `readonly struct`), camps privats `[SerializeField]` (`effect`, `amount`, `target`) i propietats de només lectura. |
| Quantitat | `[Min(0)]`. |
| `RequiresSelection` | Propietat calculada en consultar-la. No compten les entrades sense efecte ni amb objectiu `None`. |
| Llista d'entrades | `List<EffectEntry>` inicialitzada a la declaració perquè mai sigui `null`. |
| Prefixos d'assets | `Card_` per a cartes, `Effect_` per a efectes, `Deck_` per a baralles. |
| Enumerat `EffectTarget` | `None = 0`, `Self = 1`, `SelectedEnemy = 2`, `AllEnemies = 3`, `RandomEnemy = 4`. Nous valors, sempre al final. No pot ser un enumerat de banderes: `AllEnemies = 3` coincidiria amb `Self | SelectedEnemy`. |
| Executor provisional | `CardExecutor`, classe estàtica a `Combat/Scripts/Provisional/`. Salta amb `LogWarning` les entrades sense efecte, amb objectiu `None` o no resoluble. |
| Aleatorietat provisional | `UnityEngine.Random`. L'aleatorietat reproduïble amb seed és de Combat. |
| Banc de proves | Component i escena `CardTestBench`. Energia provisional (valor inicial 3). La carta es juga amb un `[ContextMenu]` i un camp d'enemic triat. `TryPlayCard` retorna `bool`. |
| Enemics morts (provisional) | `IsAlive` a `ICharacter`. L'executor descarta els enemics morts i nuls; el banc rebutja una carta amb selecció morta i buida `selectedEnemy` quan l'enemic mor. |
| Classe intermèdia d'efectes | `CharacterEffectData`: `ApplyEffect` és `sealed` i fa el recorregut comú; cada efecte implementa `ApplyEffectToTarget(EffectContext, ICharacter)`. `CardEffectData` no es toca, de manera que un efecte que no actuï sobre personatges hereta directament de la base. |
| Validacions de carta | `OnValidate` a `CardData`, només avisa i mai modifica dades. Set avisos: clau de nom buida, clau de descripció buida, clau inexistent a la taula (una per clau, sense duplicar l'avís de buida), llista buida, entrada sense efecte, entrada amb objectiu `None` i marcador repetit. |
| Objectius admesos per efecte | **No s'implementa ara.** Quan aparegui el primer efecte restringit s'afegirà `SupportsTarget(EffectTarget)` a `CardEffectData` (virtual, per defecte `true`) i un avís nou a `OnValidate`. |
| Escut (aplaçat a Combat) | Reserva apart que absorbeix dany abans que la vida, no compta per a `IsAlive`, s'acumula i es posa a 0 a l'inici del següent torn del personatge. |
| Taula de textos | `TextEntryList` (objecte arrel amb la llista `entries` de parells `key`/`text`) llegit amb `JsonUtility`. Fitxer `Core/Resources/Texts_en.json`. |
| Càrrega de la taula | Per `Resources.Load<TextAsset>("Texts_en")` des de la classe estàtica `TextTable`. Es va triar `Resources` perquè una classe estàtica no pot tenir una referència serialitzada i `OnValidate` ha de consultar la taula fora de Play. |
| Cerca de textos | `TextTable.Get`: clau nul·la o buida torna cadena buida amb avís; clau inexistent torna la pròpia clau amb avís. `TextTable.Contains` no escriu res. Errors de càrrega amb `LogError` i taula buida. |
| Convenció de claus | `card.<id>.name` i `card.<id>.description`. |
| Composició de textos | `CardTextFormatter` (Cards): substitueix `{marcador}` per la quantitat de l'entrada. Un marcador sense valor es deixa tal qual i s'avisa. Un efecte amb marcador buit s'avisa i se salta. |
| Límit conegut de textos | Dues entrades amb el mateix marcador usen la quantitat de la primera a tota la descripció; l'avís de marcador repetit de `OnValidate` ho assenyala. |
| Constants | `PascalCase` (`ResourceName`, `PlaceholderPattern`). |
| Còpia de carta | `CardInstance`: classe normal, camp `readonly` i constructor que llança `ArgumentNullException` amb dades nul·les. Sense identificador propi (cal afegir-lo quan hi hagi desat de partida). Sense igualtat personalitzada: dues còpies són instàncies diferents. |
| Baralla en execució | `Deck`: classe normal, mai un `ScriptableObject`. `AddCard(CardData)` crea la instància i la retorna (`null` amb avís si les dades són nul·les). `RemoveCard(CardInstance)` treu aquella còpia exacta i retorna `bool` (nul·la o inexistent: avís i `false`). `CountOf(CardData)` torna 0 amb dades nul·les. Baralla buida: estat vàlid, sense avís. Sense esdeveniments de canvi fins que hi hagi consumidor. |
| Plantilla de baralla | `DeckData` (`ScriptableObject`, prefix `Deck_`): llista de `CardData` on els duplicats es repeteixen. Avisa d'entrades nul·les. `Deck(DeckData)` crea una instància per entrada i salta les nul·les amb avís. Asset provisional `Deck_Starter` (tres `Card_Strike` i dos `Card_Leech`). |
| Banc de proves de la baralla | `CardTestBench` guarda un `DeckData` serialitzat i un `Deck` d'execució, amb mètodes de menú provisionals per construir, afegir, treure i mostrar. |
| Pendent per a Combat | `TryPlayCard`, `CardExecutor` i `CardTextFormatter` encara treballen amb `CardData`. Quan existeixi la mà, passaran a rebre instàncies i el cost i els valors es llegiran de la instància. |

## Definició de feta (comuna a totes les tasques)
- [ ] Compila sense errors ni warnings nous.
- [ ] Compleix `CONVENTIONS.md` i no genera avisos del `.editorconfig`.
- [ ] Carpetes i assets nous amb els seus `.meta`; `git status` sense res de `Library/`, `Temp/`, etc.
- [ ] Les decisions preses queden anotades amb la seva justificació.
- [ ] Canvis revisats i confirmats a Git per l'usuari; tauler actualitzat.

---

## T0 — Preparar el tauler i comprovar l'entorn (FETA)
Tauler creat, entorn comprovat, confirmació de les caselles d'Unity i fitxers de context al repo. Tancada.

## T1 — Decisions de disseny per al tall mínim (FETA)

**Subtasques**
- [x] D1. Camps mínims de `CardData`.
- [x] D1b. Text de descripció.
- [x] D1c. Idioma i localització dels textos.
- [x] D2. Paràmetres de cada entrada d'efecte.
- [x] D3. Context d'execució i qui valida si una carta es pot jugar.
- [x] D4. Execució dels efectes.
- [x] Registrar cada decisió amb la justificació.

**Criteri de finalització:** D1–D4 preses i registrades.

---

## T2 — `CardData` mínim (`ScriptableObject`) (FETA)

**Subtasques**
- [x] Crear `CardData` a `Assets/_Project/Cards/Scripts/` amb el namespace `AnadaEterna.Cards`.
- [x] Camps `[SerializeField] private`: clau del nom, clau de la descripció, cost enter i imatge, exposats amb propietats de només lectura.
- [x] `[CreateAssetMenu]` amb una ruta de menú coherent i nom per defecte amb prefix `Card_`.
- [x] El cost no pot ser negatiu (`[Min(0)]`).
- [x] Crear la primera carta d'exemple (`Card_Strike`).
- [x] Comprovar a l'Inspector que es pot editar i que no hi ha warnings.
- Traslladat i fet a T9: avís de claus buides i de claus inexistents a la taula.

**Criteri de finalització:** es crea una carta des del menú i es pot editar sense errors.

---

## T3 — Contractes a Core i objectius provisionals (FETA)

**Subtasques**
- [x] Decidir on viu l'enumerat d'objectius: `AnadaEterna.Cards`.
- [x] Definir `ICharacter` a `AnadaEterna.Core`.
- [x] Definir `EffectContext`.
- [x] Comprovar la direcció de dependències.
- [x] Crear `ProvisionalCharacter`. Les instàncies (un jugador i dos enemics) es creen a l'escena a T6.
- [x] Comentari de documentació breu (en anglès) als contractes.

**Criteri de finalització:** un efecte pot rebre el que necessita sense conèixer el combat real.

---

## T4 — Classe base dels efectes i primer efecte (dany) (FETA)

**Subtasques**
- [x] Crear `CardEffectData` abstracte.
- [x] Mètode d'execució síncron `ApplyEffect`.
- [x] `PlaceholderName` a cada efecte.
- [x] Efectes sense estat mutable.
- [x] Esdeveniments: els llença el personatge que rep l'operació (D4b).
- [x] `DamageEffectData` i prefix `Effect_`.
- [x] Implementar l'efecte de dany i crear-ne l'asset `Effect_Damage`.
- [x] Documentar en poques línies com es crea un efecte nou.

**Criteri de finalització:** existeix un efecte funcional sobre el contracte de context.

---

## T5 — Entrades d'efecte a la carta (FETA)

**Subtasques**
- [x] `EffectEntry`: referència a `CardEffectData`, quantitat (`[Min(0)]`) i objectiu.
- [x] Llista d'entrades a `CardData`, executades en ordre.
- [x] `RequiresSelection`.
- [x] La carta exposa el cost i si requereix selecció.
- [x] `Card_Strike` amb una entrada de dany a l'enemic triat (quantitat 6, provisional).
- [x] Comprovar l'Inspector per defecte.

**Criteri de finalització:** una carta defineix els seus efectes amb quantitat i objectiu, i sap si requereix selecció.

---

## T6 — Executor provisional i banc de proves (FETA)

**Subtasques**
- [x] Executor `CardExecutor` amb resolució dels quatre objectius.
- [x] Flux de jugar una carta: validar, descomptar el cost i executar.
- [x] Escena `CardTestBench` a `Assets/_Project/Scenes/`.
- [x] Un jugador i dos enemics amb `ProvisionalCharacter`.
- [x] Controls mínims amb `[ContextMenu]`.
- [x] Provar `Card_Strike` i els rebutjos per energia o falta d'enemic.
- [x] Marcar el codi provisional.
- [x] **Revisió de la iteració A:**
  - La regla d'enemics morts està duplicada entre l'executor i el banc; el Combat real la substituirà.
  - No es comprova que `selectedEnemy` pertanyi a `enemies`.
  - `ICharacter` s'ha ampliat amb `IsAlive` per a les proves, no perquè cap efecte el necessiti.
  - `TrySelectEnemy` no té cap crida fins que hi hagi selecció real.
  - Una entrada que mata l'objectiu fa que les següents sobre el mateix objectiu surtin com a avís.
  - Els efectes que no actuïn sobre personatges necessitaran ampliar `EffectContext` o un altre canal.

**Criteri de finalització:** una carta es juga contra un objectiu i produeix l'efecte esperat.

---

## T7 — Segon efecte i codi comú (FETA)

**Subtasques**
- [x] **D6.** Segon efecte: Heal. L'escut s'ajorna a Combat.
- [x] `Heal` a `ICharacter` i a `ProvisionalCharacter`.
- [x] `HealEffectData` i `Effect_Heal`.
- [x] Codi comú extret a `CharacterEffectData`.
- [x] `Card_Leech`: cost 1, dany 5 a l'enemic triat i cura 3 a un mateix (provisional).
- [x] Provar entrades barrejades, tots els enemics i l'enemic aleatori.
- [x] Efectes sense estat mutable.
- [x] Mètode de menú provisional per baixar la vida del jugador.

**Criteri de finalització:** dos efectes funcionals que comparteixen codi comú i funcionen amb tots els objectius.

---

## T8 — Reutilització d'efectes i validacions (FETA)

**Subtasques**
- [x] `Card_Strike` (6) i `Card_Leech` (5) usen el mateix asset `Effect_Damage`.
- [x] Inspector còmode d'editar. Recordatori: en afegir una entrada, Unity duplica l'última.
- [x] Quatre primers avisos d'`OnValidate`.
- [x] Objectius admesos: ajornat fins al primer efecte restringit.
- [x] Provar les dues cartes i cada avís.

**Criteri de finalització:** dues cartes usen el mateix asset d'efecte amb quantitats diferents i l'Editor avisa dels errors habituals.

---

## T9 — Textos amb claus (FETA)

**Subtasques**
- [x] Format de la taula JSON: `TextEntryList` amb la llista `entries`.
- [x] Càrrega per `Resources` (`Texts_en`).
- [x] Taula en anglès a `Core/Resources/Texts_en.json`.
- [x] `TextTable` amb `Get` i `Contains`.
- [x] Convenció de claus: `card.<id>.name` i `card.<id>.description`.
- [x] Avisos d'`OnValidate`: claus buides i inexistents.
- [x] `CardTextFormatter`: substitució de marcadors, marcador desconegut i marcador buit.
- [x] Marcadors repetits: es manté l'avís i queda com a límit conegut.
- [x] Provat amb `Card_Strike` i `Card_Leech`.
- [x] Per afegir un idioma: un JSON per idioma (`Texts_<idioma>`), sense implementar-ho.

**Criteri de finalització:** nom i descripció d'una carta surten de la taula JSON, amb els valors de les entrades dins de la descripció.

---

## T10 — Baralla del jugador (incorporar i eliminar cartes) (FETA)

**Subtasques**
- [x] **D5:** `CardInstance` mínima i `Deck` amb instàncies.
- [x] `CardInstance`.
- [x] `DeckData` amb `OnValidate` i l'asset `Deck_Starter`.
- [x] `Deck` amb constructors, `AddCard`, `RemoveCard`, `CountOf`, `Count` i `deckCards`.
- [x] Casos límit: entrada nul·la, instància inexistent, baralla buida.
- [x] Mètodes de menú provisionals al banc de proves (construir, afegir, treure i mostrar).
- [x] Verificar afegir i eliminar al banc de proves.
- [x] Límits coneguts anotats: sense identificador d'instància; el canvi pendent a Combat.

**Criteri de finalització:** es poden afegir i eliminar cartes i la baralla es comporta bé en els casos límit.

---

## T11 — Verificació, documentació i tancament

**Descripció:** comprovar l'èpica contra els seus criteris. Els problemes que apareguin es registren per a la iteració següent, no es resolen aquí.

**Subtasques**
- [ ] Prova manual de cada criteri de finalització de l'èpica i registre dels resultats.
- [ ] Revisar que afegir `Heal` no va obligar a tocar `CardEffectData`, `CardData` ni `CardExecutor` (només `ICharacter` i `ProvisionalCharacter`, perquè era una operació nova) i anotar el matís per a la memòria.
- [ ] Captures de pantalla i fragments de codi guardats per a la memòria (identificadors en anglès).
- [ ] Revisar el compliment de les convencions i que no hi ha errors ni warnings.
- [ ] Decidir què es fa amb el codi provisional: mètode de menú de dany a `ProvisionalCharacter`, mètodes de menú del banc (`Log Card Text`, construir, afegir, treure i mostrar la baralla) i `TrySelectEnemy`.
- [ ] Anotar problemes i millores detectats per a la següent iteració.
- [ ] **Proves automàtiques ajornades:** recuperar-les quan es decideixi afegir assembly definitions.
- [ ] Actualitzar `TFM-disseny-i-implementacio.md` i `TFM-resum-projecte.md` amb D5, D6 i l'estat de l'èpica.
- [ ] Comprovar que els assets nous es versionen bé (`.meta` inclosos) i que, si s'afegeix el primer binari, apareix a `git lfs ls-files`.
- [ ] Tancar l'èpica i revisar el tauler.

**Depèn de:** T8, T9 i T10.
**Criteri de finalització:** tots els criteris de l'èpica comprovats, registrats i documentats.
