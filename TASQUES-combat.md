# Registre de tasques — Combat (versió 6)

> **Com traspassar-ho a GitHub Projects:** la secció "Èpica" és el cos de la issue èpica. Cada secció `C0…C14` és una sub-issue d'aquesta èpica; les subtasques són les caselles `- [ ]` dins del cos de cada tasca. Sense estimació d'hores. S'usa el prefix `C` perquè no col·lisioni amb la numeració `T` de l'èpica de cartes.

## Canvis respecte de la versió 5
| Versió 5 | Versió 6 |
|---|---|
| C4 per implementar | **Feta i provada:** `CombatDeck` amb `DrawCards`, `DiscardCard` i `DiscardHand`; menú `Test Combat Deck` (24 comprovacions OK i 3 avisos esperats). |
| C4: esdeveniments de les piles | **Aplaçats a C11**, perquè només la UI de la mà els necessita i es dissenyen amb ella davant. |
| C4: camps de `PlayerCharacterData` | **Passen a C5**, on hi ha l'inici de torn: cartes que es roben per torn i, si cal, el `DeckData` inicial. C4 no els necessitava. |
| Estat | Actualitzat. |

---

# Èpica: Combat

**Objectiu de la memòria que cobreix:** 1.2.2 — sistema de combat per torns: gestió de la mà, de l'energia per jugar cartes, resolució de les accions i dels efectes derivats, integrat amb el sistema de cartes i amb la IA dels enemics.

**Abast inclòs:**
- Combatents amb vida i mort, i els seus esdeveniments.
- Pila de robar, pila de descart i mà, construïdes a partir de la baralla (`Deck`), amb rebarrejat automàtic.
- Energia, torns i flux del combat, fins a la victòria o la derrota.
- Validació real de jugar una carta (energia, selecció, objectiu viu), que substitueix la del banc de proves.
- Les peces provisionals de cartes (`CardExecutor`, `ProvisionalCharacter`, `CardTestBench`) es converteixen en reals o es retiren.
- Peça d'aleatorietat reproduïble a Core, derivada de la seed de la partida, i el seu ús al barrejat i a l'enemic aleatori.
- Contracte del torn enemic amb una font d'accions provisional.
- UI mínima i funcional amb UGUI i el nou Input System (només ratolí i clics).
- Esdeveniments per mantenir la UI al dia sense que Combat la conegui.
- Escut (iteració C, retallable).

**Abast exclòs (altres èpiques o treball futur):**
- **Creació, desat i visualització de la seed de la partida** → sistema de partida i generació del mapa. A Combat només n'hi ha una de provisional al banc de proves.
- Avaluació dels enemics (IA d'utilitat) → èpica d'IA. Combat només defineix el contracte.
- Sistema general d'estats (buffs i debuffs) → èpica pròpia, abans de la d'IA.
- Efectes que no actuen sobre personatges (robar cartes, guanyar energia) → quan es decideixi com ampliar `EffectContext`.
- Mapa, recompenses, relíquies, botiga i descans → altres èpiques.
- Estat entre combats (recuperació de vida, decisió oberta nº 1).
- UI definitiva, animacions i contingut en volum.
- Millora de cartes, localització i proves automàtiques → treball futur o ajornat.

**Com s'organitza l'èpica**
- **Iteració A — bucle de combat sense UI** (C2–C8): aleatorietat derivada de la seed de la partida, combatents, piles i mà, energia i torns, jugar una carta amb validació real, torn enemic i fi de combat, provat amb un banc de proves.
- **Iteració B — UI mínima i funcional** (C9–C12): Canvas, Input System, vida i energia, mà i jugar cartes, fi de torn i fi de combat.
- **Iteració C — escut** (C13): primer efecte que usa el gancho d'inici de torn. Si falta temps, es retalla abans que res més.
- **Tancament** (C14).
- Cada decisió de disseny es pren just abans de la tasca que la necessita.

**Ordre previst:** C0 → C1 → C2 → C3 → C4 → C5 → C6 → C7 → C8 → C9 → C10 → C11 → C12 → C13 → C14. C2 només depèn de C1. C13 depèn de C5 i de C8.

**Política de retall:** si cal reduir abast, es retalla primer l'escut (C13) i després el detall de la UI, sense tocar el bucle de combat ni les validacions.

**Estat:** C2 implementada i provada (falten la nota per al sistema de partida i la justificació per a la memòria). C3 tancada llevat de dues notes i d'un comentari de documentació. C4 feta i provada (resta el comentari de documentació de `CombatDeck`). C5 per començar. C0 té fetes les comprovacions d'entorn i pendent el tauler i els documents. C1 té DC1–DC8 decidides i pendent de registrar-les als documents.

**Criteri de finalització de l'èpica**
- [ ] Es juga un combat complet de principi a fi, amb victòria i amb derrota, fent servir el ratolí.
- [ ] La mà, la pila de robar i la de descart funcionen; la de descart es barreja a la de robar quan aquesta s'esgota; el cas de les dues buides no provoca errors.
- [ ] L'energia es restableix cada torn, les cartes la consumeixen i no es pot jugar una carta sense energia suficient.
- [ ] Els enemics mostren la seva intenció abans d'actuar i l'executen al seu torn.
- [ ] El barrejat i l'enemic aleatori són reproduïbles: amb la mateixa seed de partida i les mateixes accions, el combat és el mateix.
- [ ] La UI reacciona a esdeveniments i Combat no depèn de la UI (cap `using` de UI a Combat).
- [ ] Si s'implementa l'escut: absorbeix dany i es posa a 0 a l'inici del torn del personatge.
- [ ] Cap error ni warning a la consola; convencions complertes.

## Registre de decisions

| Id | Decisió |
|---|---|
| DC1 | Entrada amb el **nou Input System** (només ratolí i clics per ara), perquè es vol fer servir la tecnologia actual. `Active Input Handling` ja és `Input System Package (New)`. El mòdul d'entrada de l'`EventSystem` ha de ser `InputSystemUIInputModule`. |
| DC2 | UI amb **UGUI** (`Canvas`, `Button`, `Image`, text). El paquet `Unity UI` ja és instal·lat. La UI és mínima i funcional; la definitiva queda fora d'abast. |
| DC3 | **Esdeveniments** normals de C# (`event Action<…>`) a les classes de Combat. Els llença el personatge que rep l'operació (D4b). Combat no coneix la UI; la UI hi depèn i es dona de baixa a `OnDisable`. Es dissenyen per tasca, no tots alhora. |
| DC4 | L'**escut** entra a Combat (necessita torns). El sistema general de buffs i debuffs queda per a una èpica pròpia abans de la d'IA. |
| DC5 | El **torn enemic** es defineix com un contracte amb una font d'accions provisional fixa; la IA d'utilitat l'implementarà després. |
| DC6 | **La seed és de la partida (run), no del combat.** Es crea quan comença la partida i serveix també per generar el mapa. A Core hi ha una peça que genera fluxos d'aleatorietat derivats d'aquesta seed; el combat rep un flux com a paràmetre, no el crea. Mentre no existeixi el sistema de partida, el banc de proves té una seed provisional. Substitueix `UnityEngine.Random` de `CardExecutor`. |
| DC7 | Les accions dels enemics **reutilitzen `EffectEntry` i `CardEffectData`** i el mateix executor, dins d'un asset propi d'acció d'enemic (nom a decidir a C7) amb la seva clau de text, la llista d'entrades i una **categoria d'intenció** (atac, embruix, defensa). No es reutilitza `CardData`. |
| DC8 | Els personatges del combat a la UI són **elements del `Canvas`**: el clic sobre un enemic es resol com el d'un botó. El mode de render del `Canvas` es decideix a C9. |
| DC9 | **Definició del jugador:** hi haurà diversos personatges jugables (Cavaller Condemnat, Bruixa del Ball i, opcionalment, el monjo), cadascun amb dades pròpies. La definició estàtica de cada personatge és un `ScriptableObject` `PlayerCharacterData` a `Combat/Scripts`, que creix tasca a tasca: vida màxima a C3, cartes que es roben per torn (i la baralla inicial) a C4, energia per torn a C5, nom i sprite a C10. No conté estat de la partida (vida actual entre combats, baralla modificada, XP), que és del sistema de partida. Combat crea el `CombatCharacter` del jugador a partir de la definició. |
| DC10 | **Sufix `Data`** per a tots els `ScriptableObject` de dades (`CardData`, `DeckData`, `PlayerCharacterData`, `EnemyData`…). Tanca la decisió oberta nº 9. `EnemyData` no s'anticipa: es crea a C7, perquè fins llavors cap codi la consumeix i necessita també les accions de l'enemic. |
| DC11 | **Piles i mà (C4):** classe `CombatDeck` a Combat amb tres `List<CardInstance>` (robar, descart i mà); a la pila de robar la carta de dalt és l'última de la llista. Només guarda referències a les `CardInstance` de `Deck`, que queda intacte. El barrejat usa un **flux propi** derivat de la seed de la partida amb el context `"shuffle"` i l'índex del combat, perquè no depengui dels sortejos d'enemic aleatori. **Mà màxima de 10**; si es roba amb la mà plena, la carta va al descart. Quan cal robar i la pila de robar és buida, el descart es barreja i passa a ser la pila de robar; si no hi ha cap carta enlloc, no es roba i no hi ha error. |
| Dependències | Core, després Cards, després Combat, després UI. Cap capa depèn de les que té per sobre. |

**Notes de disseny derivades de DC6 i DC7**
- **Aleatorietat:** perquè el mapa no depengui del que es faci als combats, i perquè un combat concret sigui reproduïble sense dependre dels anteriors, la recomanació és derivar fluxos independents de la seed de la partida segons el context (mapa, cada combat…), en lloc d'un únic flux compartit. S'ha de decidir a C2.
- **Objectius des del punt de vista de l'enemic:** `SelectedEnemy`, `AllEnemies` i `RandomEnemy` estan pensats des del jugador. Per a una acció d'enemic signifiquen "els seus oponents". Funciona si l'executor rep la llista d'oponents de la font; es documenta i es decideix a l'èpica d'IA si es reanomenen (reanomenar els membres de l'enumerat no trenca els assets, perquè es serialitzen com a nombres). Els efectes sobre aliats no existeixen i no calen ara.
- **Categoria d'intenció:** viu a l'acció i no a `CardEffectData`, perquè la base d'efectes només aplica i no descriu què fa un efecte. Ampliar la base seria una decisió de l'èpica d'IA.

**Heretat de l'èpica de cartes**

| Procedeix de | Què s'ha de fer a Combat |
|---|---|
| Abast exclòs de cartes | Mà, robar, descartar, pila de descart, rebarrejar-la a la de robar i el cas de les dues buides. |
| Decisió oberta nº 8 | Aleatorietat reproduïble amb seed (vegeu DC6). |
| D3 | La validació real de jugar una carta (energia i selecció), que avui és a `CardTestBench`. |
| D5 | Les piles es construeixen amb les mateixes `CardInstance` de `Deck`. `TryPlayCard`, `CardExecutor` i `CardTextFormatter` passen a rebre instàncies i el cost i els valors es llegeixen de la instància. |
| D4b | Esdeveniments de canvi (vegeu DC3). |
| Escut aplaçat | Reserva apart que absorbeix dany, s'acumula i es posa a 0 a l'inici del següent torn del personatge. `TakeDamage` l'ha de consumir primer i `ICharacter` necessitarà operacions per donar-lo i treure'l. |
| Revisió de la iteració A de cartes | La regla d'enemics morts duplicada entre executor i banc, que `selectedEnemy` no es comprova contra `enemies` i que l'energia es descompta abans d'executar la carta. |

## Definició de feta (comuna a totes les tasques)
- [ ] Compila sense errors ni warnings nous.
- [ ] Compleix `CONVENTIONS.md` i no genera avisos del `.editorconfig` (comprovar abans que el fitxer es diu `.editorconfig`, amb el punt inicial).
- [ ] Carpetes i assets nous amb els seus `.meta`; `git status` sense res de `Library/`, `Temp/`, etc.
- [ ] Les decisions preses queden anotades amb la seva justificació.
- [ ] Combat no té cap `using` de UI.
- [ ] Canvis revisats i confirmats a Git per l'usuari; tauler actualitzat.

---

## C0 — Preparar el tauler i comprovar l'entorn

**Descripció:** deixar el tauler al dia abans de començar i comprovar l'entorn d'entrada i d'UI.

**Subtasques**
- [x] Comprovar `Active Input Handling`: és `Input System Package (New)`.
- [x] Comprovar que el paquet `Input System` està instal·lat.
- [x] Comprovar que no hi ha cap `EventSystem` a cap escena.
- [x] Comprovar que el paquet `Unity UI` (UGUI) està instal·lat.
- [ ] Crear al tauler la issue èpica "Combat" i les sub-issues `C0…C14`, amb aquest document.
- [ ] Actualitzar `TFM-disseny-i-implementacio.md` i `TFM-resum-projecte.md` amb l'estat de l'èpica de cartes (D5, D6, jerarquia d'efectes, textos, baralla), les decisions DC1–DC8 i la nota sobre robar, descartar i rebarrejar. **Ajornat fins que l'usuari ho indiqui.**

**Criteri de finalització:** tauler preparat i entorn comprovat.

---

## C1 — Decisions de disseny de l'abast i de l'arquitectura (registre)

**Descripció:** deixar registrades les decisions de la secció anterior i fixar el que cal per començar. Les altres decisions es prenen just abans de cada tasca.

**Subtasques**
- [x] DC1. Input System nou.
- [x] DC2. UGUI.
- [x] DC3. Esdeveniments de C#.
- [x] DC4. Abast de l'escut i dels estats.
- [x] DC5. Torn enemic com a contracte.
- [x] DC6. Seed de la partida i fluxos derivats a Core.
- [x] DC7. Accions d'enemic amb la família d'efectes.
- [x] DC8. Personatges com a elements del `Canvas`.
- [ ] Registrar cada decisió amb la seva justificació als documents.
- [ ] Decidir la convenció de noms dels esdeveniments i dels mètodes que els gestionen (per defecte, `PascalCase` per als esdeveniments, d'acord amb `CONVENTIONS.md`).

**Criteri de finalització:** decisions DC1–DC8 registrades.

---

## C2 — Aleatorietat reproduïble derivada de la seed de la partida (Core)

**Descripció:** peça comuna per a qualsevol sorteig reproduïble del joc (barrejat, enemic aleatori i, més endavant, el mapa). La seed pertany a la partida; Combat no la crea, rep un flux d'aleatorietat.

**Subtasques**
- [x] Decidir la forma: una classe de Core que envolta un generador amb seed. No pot dependre de Cards ni de Combat. → `RandomStream` (classe) i `RunSeed` (estructura de només lectura) a `Core`.
- [x] Decidir el generador: generador propi (SplitMix64) en lloc de `System.Random`, perquè una seed no deixi de reproduir una partida entre versions i perquè no hi hagi estat global compartit.
- [x] Decidir com es deriven els fluxos de la seed de la partida: `RunSeed.CreateStream(context, index)`, un flux independent per context (mapa, cada combat…), amb un hash FNV-1a de 64 bits propi i una mescla final. No s'usa `string.GetHashCode()`.
- [x] Decidir el tipus de la seed i com es comunica: `int`, i els fluxos es passen com a paràmetre, sense estat global.
- [x] Operacions mínimes: `Next(minInclusive, maxExclusive)` sense biaix (mostreig amb rebuig) i `Shuffle` (Fisher-Yates).
- [x] Seed provisional: camp serialitzat `runSeedValue` al banc de proves (0 vol dir "generar-ne una") i s'escriu a la consola en iniciar el combat. Marcat com a provisional.
- [x] Substituir `UnityEngine.Random` a `CardExecutor` (enemic aleatori); l'executor rep el flux com a paràmetre (`randomStream`, últim paràmetre).
- [x] Provar que la mateixa seed dona la mateixa seqüència, que contextos, índexs i seeds diferents donen fluxos diferents i que la derivació i el barrejat són estables: menú `Test Random Streams` (10 comprovacions OK) i prova al joc amb enemic aleatori.
- [ ] Anotar què haurà de fer el sistema de partida: crear la seed en començar la partida, desar-la, mostrar-la i permetre'n introduir una. (Tingues en compte que el banc de proves genera seeds de tot el rang d'`int`, també negatives, i que `RunSeed` ho admet.)
- [ ] Comentari de documentació breu (en anglès) a `RandomStream` i `RunSeed`.
- [ ] **Justificar a la memòria la decisió del generador propi.** Punts: `UnityEngine.Random` té un únic estat global i no permet fluxos independents; `System.Random` només garanteix la mateixa sèrie dins d'una mateixa versió de .NET i les fonts consultades no coincideixen del tot; SplitMix64 és un algorisme curt i publicat, comprovat amb vectors de referència i proves de distribució i de permutacions. Límit a declarar: no és criptogràfic i la qualitat estadística només s'ha comprovat amb proves bàsiques. Verificar abans de citar la font de SplitMix64 (Steele, Lea i Flood, 2014, OOPSLA, escrita de memòria) i la documentació de Microsoft sobre `System.Random` (la pàgina no es va poder obrir directament).

**Depèn de:** C1.
**Criteri de finalització:** una seed fixa reprodueix la mateixa seqüència d'enters i el mateix barrejat, i la derivació per context és estable.

---

## C3 — Combatents (vida, mort i esdeveniments)

**Descripció:** els personatges reals del combat, que substitueixen `ProvisionalCharacter`.

**Subtasques**
- [x] Decidir la forma del combatent: classe normal de C# (`CombatCharacter`), per no lligar Combat a la UI.
- [x] Vida actual i màxima, `IsAlive`, `TakeDamage` i `Heal` sobre `ICharacter` (ampliada amb `CurrentHealth` i `MaxHealth`), amb les regles: quantitat 0 ignorada, quantitat negativa amb `Debug.LogWarning`, `Heal` no passa del màxim i un personatge mort no canvia.
- [x] Esdeveniments `HealthChanged` i `Died` (`Action<CombatCharacter>`), llençats pel combatent que rep l'operació (DC3); `Died` just després de `HealthChanged`.
- [x] Decidir si cal una `EnemyData`: s'aplaça a C7 (DC10).
- [x] Provar els esdeveniments i les regles de vida amb una prova mínima: menú `Test Combat Character` (14 comprovacions OK).
- [x] Crear `PlayerCharacterData` (`ScriptableObject` a `Combat/Scripts`, DC9) només amb la vida màxima, sense estat de la partida.
- [ ] Comentari de documentació breu (en anglès) a `PlayerCharacterData`.
- [x] Crear l'asset `Player_Test` (vida 20), i afegir al banc de proves un camp per a la definició i el menú `Test Player Data`, que crea un `CombatCharacter` amb la seva vida màxima i en comprova els valors (OK). La migració completa del jugador del banc a `CombatCharacter` és a C6.
- [ ] Anotar què haurà de fer el sistema de partida: guardar la vida actual entre combats, la recuperació de vida (decisió oberta nº 1) i, aleshores, un constructor de `CombatCharacter` amb vida inicial.
- [ ] Mantenir `ProvisionalCharacter` fins que tot el codi dependent estigui migrat (C6).

**Depèn de:** C1.
**Criteri de finalització:** un combatent rep dany i curació i avisa els qui l'escolten, i el jugador es crea a partir d'una definició de personatge.

---

## C4 — Piles i mà

**Descripció:** pila de robar, pila de descart i mà, construïdes a partir de les `CardInstance` de `Deck`.

**Subtasques**
- [x] Decidir la forma: classe `CombatDeck` de Combat que té les tres piles (DC11).
- [x] Construir la pila de robar a partir de `Deck`, sense copiar les instàncies, i barrejar-la amb el flux d'aleatorietat que rep (C2). La pila no crea cap generador.
- [x] Robar (`DrawCards`): moure cartes de la pila de robar a la mà. Si la pila de robar és buida, es barreja el descart dins d'ella, com a màxim una vegada per crida.
- [x] Cas de les dues piles buides: no es roba, sense error; el valor retornat (menor que el demanat) en deixa constància.
- [x] Descartar una carta (`DiscardCard`) i descartar tota la mà (`DiscardHand`).
- [x] Decidir la mida màxima de la mà (10) i què passa en superar-la (la carta robada va al descart).
- [x] Decidir el flux del barrejat: un flux propi, amb el context `"shuffle"` i l'índex del combat.
- [x] `Deck` queda intacte en acabar el combat: les piles només guarden referències.
- [x] Provar el rebarrejat i els casos límit: menú `Test Combat Deck`.
- [ ] Comentari de documentació breu (en anglès) a `CombatDeck`.
- Aplaçat a C11: esdeveniments de carta robada, descartada i canvi de les piles.
- Aplaçat a C5: camps de `PlayerCharacterData` relacionats amb robar (cartes per torn i `DeckData` inicial).

**Depèn de:** C2.
**Criteri de finalització:** es pot robar i descartar de manera contínua sense perdre cartes ni trencar-se amb piles buides.

---

## C5 — Energia, torns i flux del combat

**Descripció:** el bucle del combat: torn del jugador, fi de torn, torn enemic i repetició.

**Subtasques**
- [ ] Decidir la forma: una classe de Combat que gestiona les fases del torn.
- [ ] Energia: un únic recurs enter, amb màxim i restabliment a l'inici de cada torn del jugador. Decidir els valors per defecte.
- [ ] Inici del torn del jugador: restablir l'energia i robar cartes. Decidir quantes.
- [ ] Afegir a `PlayerCharacterData` l'energia per torn i les cartes que es roben per torn (el banc de proves deixa de tenir l'energia com a camp propi), i decidir si cal el `DeckData` inicial.
- [ ] Fi del torn del jugador: descartar la mà.
- [ ] Esdeveniments: inici i fi de torn, i energia canviada.
- [ ] Gancho d'inici de torn del personatge, que utilitzarà l'escut a C13.
- [ ] Provar el cicle de diversos torns.

**Depèn de:** C3 i C4.
**Criteri de finalització:** el combat avança torn a torn amb l'energia i la mà esperades.

---

## C6 — Jugar una carta (validació real i instàncies)

**Descripció:** el flux de jugar una carta, ja amb les regles de Combat i amb instàncies.

**Subtasques**
- [ ] Validació real: carta a la mà, energia suficient, selecció si cal i objectiu viu.
- [ ] Llegir el cost i els valors de la `CardInstance` en lloc de `CardData`.
- [ ] Adaptar `CardExecutor` i `CardTextFormatter` perquè rebin instàncies.
- [ ] Decidir on viu la regla d'enemics morts, que avui és duplicada entre executor i banc, i comprovar que `selectedEnemy` pertany als enemics.
- [ ] Decidir quan es descompta l'energia: avui es descompta abans d'executar, i si l'executor se salta totes les entrades l'energia ja s'ha gastat.
- [ ] En jugar-la, la carta passa de la mà al descart.
- [ ] Resultat de jugar una carta i causa del rebuig, igual que avui.
- [ ] Provar `Card_Strike` i `Card_Leech` amb el flux nou.

**Depèn de:** C3, C4 i C5.
**Criteri de finalització:** una carta de la mà es juga amb les regles de Combat i acaba al descart.

---

## C7 — Torn enemic: contracte i acció d'enemic

**Descripció:** definir com obté un enemic la seva acció i com l'executa, sense avaluar-la encara. Les accions reutilitzen la família d'efectes (DC7).

**Subtasques**
- [ ] Crear `EnemyData` (aplaçada des de C3, DC10): nom, vida màxima i la seva acció o accions. Decidir on viu (per defecte, `Combat/Scripts`, com `PlayerCharacterData`). El sprite s'hi afegeix a C10.
- [ ] Decidir el nom i la forma de l'asset d'acció d'enemic: clau de text, llista d'`EffectEntry` i categoria d'intenció. No s'hi reutilitza `CardData`.
- [ ] Decidir la categoria d'intenció: valors (atac, embruix, defensa, segons l'ambientació) i que viu a l'acció, no a `CardEffectData`.
- [ ] Executar l'acció amb el mateix executor, passant-li com a "enemics" la llista d'oponents de la font (el jugador). Anotar la semàntica dels objectius des del punt de vista de l'enemic i deixar la decisió de reanomenar-los per a l'èpica d'IA.
- [ ] Definir el contracte: una interfície a Combat que, donat un enemic i el context del combat, retorna l'acció següent.
- [ ] L'acció següent s'exposa abans de fer-se (base de la intenció que el jugador veu).
- [ ] Font provisional: una acció fixa o una seqüència, clarament marcada com a provisional.
- [ ] Al torn enemic, cada enemic viu executa la seva acció contra el jugador, amb les entrades en ordre.
- [ ] Esdeveniment: acció preparada i acció executada.
- [ ] Deixar anotat què haurà de rebre la IA d'utilitat (context disponible) sense implementar-ho.
- [ ] Provar un torn enemic complet amb dos enemics.

**Depèn de:** C5 i C6.
**Criteri de finalització:** cada enemic prepara i executa una acció provisional al seu torn.

---

## C8 — Fi de combat i banc de proves (tancament de la iteració A)

**Descripció:** condicions de victòria i derrota, i un banc de proves per jugar un combat complet sense UI.

**Subtasques**
- [ ] Victòria quan no queden enemics vius i derrota quan mor el jugador.
- [ ] Esdeveniment de fi de combat amb el resultat.
- [ ] Banc de proves de combat provisional (mètodes de menú contextual): iniciar combat amb la seed provisional de la partida, jugar una carta, acabar el torn i mostrar l'estat per consola.
- [ ] Jugar un combat complet fins a la victòria i un altre fins a la derrota.
- [ ] Provar que, amb la mateixa seed i les mateixes accions, el combat és el mateix.
- [ ] Retirar `ProvisionalCharacter`, `CardTestBench` i la seva escena, o deixar-los marcats, quan tot estigui migrat.
- [ ] **Revisió de la iteració A:** anotar què es repeteix i què incomoda abans de fer la UI.

**Depèn de:** C7.
**Criteri de finalització:** es juga un combat complet sense UI i és reproduïble amb la seed.

---

## C9 — Escena d'UI, Canvas i Input System

**Descripció:** base tècnica de la UI i comprovació que els clics arriben.

**Subtasques**
- [ ] Crear l'escena de combat a `Assets/_Project/Scenes/` (nom provisional; encara no hi ha convenció de noms d'escenes).
- [ ] Crear un `Canvas` i un `EventSystem`. Comprovar que el mòdul d'entrada és `InputSystemUIInputModule`; si apareix `StandaloneInputModule`, substituir-lo. Si no coincideix amb el sistema actiu, els botons no responen i no es mostra cap error.
- [ ] Decidir el mode de render del `Canvas` (per defecte, `Screen Space - Overlay`) i configurar el `CanvasScaler` i la resolució de referència.
- [ ] Crear un botó de prova i comprovar que el clic arriba.
- [ ] Decidir l'estructura de la UI: el codi viu a `UI/` i `AnadaEterna.UI`.
- [ ] Decidir com la UI obté el combat (cap sistema de Combat no coneix la UI).

**Depèn de:** C0 i C8.
**Criteri de finalització:** un clic del ratolí activa un botó a l'escena de combat.

---

## C10 — UI de combatents i energia

**Descripció:** mostrar la vida, l'energia i la intenció de cada enemic.

**Subtasques**
- [ ] Afegir el nom (clau de text) i el sprite a `PlayerCharacterData` i a `EnemyData`.
- [ ] Mostrar el jugador i els enemics com a elements del `Canvas` (DC8) amb la seva vida (text o barra).
- [ ] Mostrar l'energia.
- [ ] Mostrar la intenció de cada enemic (text provisional, a partir de la categoria d'intenció de l'acció).
- [ ] La UI s'actualitza escoltant els esdeveniments; Combat no la coneix. Donar-se de baixa a `OnDisable`.
- [ ] Provar que la UI canvia en rebre dany, curar-se i morir.

**Depèn de:** C9.
**Criteri de finalització:** la UI reflecteix la vida, l'energia i les intencions sense consultar l'estat cada frame.

---

## C11 — UI de la mà i jugar cartes

**Descripció:** mostrar la mà i jugar cartes amb el ratolí.

**Subtasques**
- [ ] Dissenyar els esdeveniments de `CombatDeck` (carta robada, descartada i canvi de les piles), només els que necessiti la UI, i llençar-los des de `CombatDeck` (aplaçat des de C4).
- [ ] Prefab mínim de carta que mostri el nom i la descripció (de `CardTextFormatter`), el cost i la imatge.
- [ ] Mostrar la mà i actualitzar-la en robar, jugar i descartar.
- [ ] Clic en una carta: si no requereix selecció, es juga; si en requereix, es demana triar un enemic.
- [ ] Clic en un enemic per seleccionar-lo.
- [ ] Mostrar el rebuig d'una jugada (sense energia, sense selecció) de manera visible.
- [ ] Decidir com es mostren les piles (nombres de robar i descart).
- [ ] Provar jugar cartes amb el ratolí.

**Depèn de:** C10.
**Criteri de finalització:** es juga una carta amb el ratolí, amb selecció d'enemic quan cal.

---

## C12 — Fi de torn, fi de combat i flux complet (tancament de la iteració B)

**Descripció:** completar el combat jugable amb la UI mínima.

**Subtasques**
- [ ] Botó de fi de torn.
- [ ] Missatge de victòria i de derrota, i una forma de reiniciar el combat.
- [ ] Jugar un combat complet amb el ratolí, amb victòria i amb derrota.
- [ ] Comprovar el comportament amb la mà buida, amb la pila de robar buida i amb el jugador sense energia.
- [ ] Comprovar que no queden errors ni warnings a la consola.
- [ ] **Revisió de la iteració B:** anotar què incomoda de la UI.

**Depèn de:** C11.
**Criteri de finalització:** es juga un combat complet amb el ratolí.

---

## C13 — Escut (iteració C, retallable)

**Descripció:** primer efecte que usa el gancho d'inici de torn. Descripció acordada: reserva apart que absorbeix dany abans que la vida, no compta per a `IsAlive`, s'acumula i es posa a 0 a l'inici del següent torn del personatge.

**Subtasques**
- [ ] Decidir les operacions noves a `ICharacter` (per exemple, donar escut i treure'l) i si el valor actual s'exposa.
- [ ] `TakeDamage` consumeix primer l'escut i passa el sobrant a la vida.
- [ ] Efecte d'escut i el seu asset.
- [ ] Posar l'escut a 0 a l'inici del torn del personatge, amb el gancho de C5.
- [ ] Decidir si el dany absorbit s'informa i com es mostra a la UI.
- [ ] Una carta d'escut per provar-lo.
- [ ] Provar que s'acumula, que absorbeix dany i que caduca.

**Depèn de:** C5 i C8.
**Criteri de finalització:** una carta dona escut que absorbeix dany i desapareix a l'inici del torn.

---

## C14 — Verificació, documentació i tancament

**Descripció:** comprovar l'èpica contra els seus criteris. Els problemes que apareguin es registren per a la iteració següent, no es resolen aquí.

**Subtasques**
- [ ] Prova manual de cada criteri de finalització i registre dels resultats.
- [ ] Comprovar que Combat no té cap `using` de UI.
- [ ] Captures de pantalla i fragments de codi per a la memòria (identificadors en anglès).
- [ ] Revisar les convencions i que no hi ha errors ni warnings.
- [ ] Anotar problemes i millores per a la iteració següent.
- [ ] Actualitzar els documents del projecte amb l'estat i les decisions.
- [ ] Comprovar els assets nous i els `.meta`, i `git lfs ls-files` si s'afegeix el primer binari.
- [ ] Tancar l'èpica i revisar el tauler.

**Depèn de:** C12 i, si s'ha fet, C13.
**Criteri de finalització:** tots els criteris de l'èpica comprovats, registrats i documentats.
