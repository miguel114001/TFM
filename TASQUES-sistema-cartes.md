# Registre de tasques — Sistema de cartes (versió 3)

> **Com traspassar-ho a GitHub Projects:** la secció "Èpica" és el cos de la issue èpica. Cada secció `T0…T11` és una sub-issue d'aquesta èpica; les subtasques són les caselles `- [ ]` dins del cos de cada tasca. Sense estimació d'hores. Aquesta versió substitueix la segona.

## Canvis respecte de la versió 2
| Versió 2 | Versió 3 |
|---|---|
| T0, T1 | Fetes. T1 conté ara el registre de decisions. |
| T2 `CardData` | T2, ajustada: claus de text en lloc de text directe i sense camp d'objectiu. |
| T3 Context i objectiu provisional | T3, ajustada: interfícies a Core, objecte de context i enumerat d'objectius. |
| T4 Classe base i primer efecte | T4, ajustada: cada efecte publica el nom del seu marcador. |
| T5 Banc de proves | **Dividida** en T5 (entrades d'efecte a la carta) i T6 (executor provisional i banc de proves). |
| T6 Segon efecte | T7. |
| T7 Reutilització i validacions | T8. |
| — | **T9 nova:** textos amb claus. |
| T8 Baralla | T10. |
| T9 Verificació | T11. |

La versió 2 tenia un forat: cap tasca afegia la llista d'efectes a `CardData`, i el banc de proves la necessitava. Ara ho cobreix T5.

---

# Èpica: Sistema de cartes

**Objectiu de la memòria que cobreix:** 1.2.1 — dissenyar i implementar el sistema de cartes, basat en `ScriptableObject`, on cada carta defineix els seus propis efectes, incloent-hi la incorporació i l'eliminació de cartes a la baralla del jugador.

**Abast inclòs:** `CardData`, la jerarquia d'efectes, els textos amb claus, la baralla del jugador (afegir i eliminar cartes) i un banc de proves mínim i provisional.

**Abast exclòs (altres èpiques):**
- Mà de cartes, robar i descartar, torns, gestió de l'energia durant el torn i resolució completa del combat → Combat.
- Sistema d'estats (buffs i debuffs) → Combat.
- Sistema de localització definitiu i altres idiomes → ajornat, opcional.
- Avaluació dels enemics → IA. Mapa → generació procedural.
- Producció de contingut en volum (25–35 cartes) i UI definitiva de cartes.

**Com s'organitza l'èpica**
- **Iteració A — tall mínim** (T2–T6): una carta, un efecte, objectius provisionals.
- **Iteració B — generalitzar** (T7–T9): segon efecte, codi comú, reutilització i textos.
- **Iteració C — baralla** (T10).
- **Tancament** (T11).
- Cada decisió de disseny es pren just abans de la tasca que la necessita.

**Ordre previst:** T2 → T3 → T4 → T5 → T6 → T7 → T8 → T9 → T10 → T11. T9 depèn de T4 i T5. T10 només depèn de T2, així que es pot fer en paral·lel.

**Criteri de finalització de l'èpica**
- [ ] Es pot crear una carta des del menú d'Unity i editar-la a l'Inspector.
- [ ] Una carta executa els seus efectes sobre els objectius al banc de proves, en l'ordre de la llista.
- [ ] Dues cartes comparteixen el mateix asset d'efecte amb quantitats diferents.
- [ ] Afegir un tipus d'efecte nou no obliga a modificar cap codi d'efectes o de cartes ja existent.
- [ ] Els textos de les cartes surten de la taula JSON i la descripció es compon a partir dels valors de les entrades.
- [ ] Es poden afegir i eliminar cartes de la baralla del jugador.
- [ ] Cap error ni warning a la consola; convencions complertes.

## Registre de decisions (T1)

| Id | Decisió |
|---|---|
| D1 | `CardData` té clau de nom, clau de descripció i cost enter. No té camp d'objectiu. |
| D1b | La descripció és una plantilla amb marcadors amb nom (p. ex. "Deal {damage} damage") omplerta en execució amb els valors de les entrades. |
| D1c | Claus de text escrites a mà, només en anglès per ara. Taula central en JSON, a Core. El sistema de localització real es deixa per més endavant, si hi ha temps. |
| D2 | Cada entrada d'efecte té referència a `CardEffectData`, quantitat (enter) i objectiu. L'objectiu es declara a l'entrada. Objectius: ell mateix, enemic triat, tots els enemics i enemic aleatori. Només l'enemic triat obliga a seleccionar. Es poden barrejar entrades. Camps fixos mínims, revisables quan aparegui el segon efecte. |
| D2c | L'asset de l'efecte publica el nom del seu marcador i es completa amb la quantitat de l'entrada. |
| D3 | Interfícies dels efectes a Core. Els efectes reben un objecte de context (font, objectius resolts, valors de l'entrada) i actuen amb operacions directes. Combat valida si una carta es pot jugar; la carta només exposa el cost i si requereix selecció. |
| D4 | Executor central fi a Combat (l'antic `EffectResolver`). Els efectes s'executen de manera síncrona i llencen esdeveniments. Les entrades s'executen sempre en l'ordre de la llista. |
| Dependències | Core, després Cards, després Combat. Cards no depèn de Combat. |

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

**Criteri de finalització:** D1–D4 preses i registrades (veure el registre de decisions).

---

## T2 — `CardData` mínim (`ScriptableObject`)

**Descripció:** primera peça de dades. Claus de text i cost, sense efectes encara.

**Subtasques**
- [ ] Crear `CardData` a `Assets/_Project/Cards/Scripts/` amb el namespace `AnadaEterna.Cards`.
- [ ] Camps `[SerializeField] private`: clau del nom, clau de la descripció (text escrit a mà) i cost enter, exposats amb propietats de només lectura.
- [ ] `[CreateAssetMenu]` amb una ruta de menú coherent i nom per defecte amb prefix `Card_`.
- [ ] Validació a l'Editor (`OnValidate`): el cost no pot ser negatiu i les claus no poden estar buides.
- [ ] Crear la primera carta d'exemple a `Cards/Data/` (nom provisional, p. ex. `Card_Strike`).
- [ ] Comprovar a l'Inspector que es pot editar i que no hi ha warnings.

**Depèn de:** T1.
**Criteri de finalització:** es crea una carta des del menú i es pot editar sense errors. L'avís de clau inexistent a la taula arriba a T9.

---

## T3 — Contractes a Core i objectius provisionals

**Descripció:** definir què necessita un efecte per executar-se sense que Cards depengui de Combat, i crear els objectius provisionals per provar-ho.

**Subtasques**
- [ ] Decidir on viu l'enumerat d'objectius (Core o Cards): ell mateix, enemic triat, tots els enemics i enemic aleatori. Nous valors, sempre al final.
- [ ] Definir a `AnadaEterna.Core` la interfície de "rep dany". Les altres operacions s'afegeixen quan un efecte les necessiti.
- [ ] Definir l'objecte de context d'execució: font, objectius ja resolts i valors de l'entrada.
- [ ] Comprovar la direcció de dependències (Core, Cards, Combat) revisant els `using`.
- [ ] Crear un jugador provisional i dos enemics provisionals, només amb vida, que implementen la interfície. Marcar-ho clarament com a provisional.
- [ ] Comentari de documentació breu (en anglès) als contractes.

**Depèn de:** T1.
**Criteri de finalització:** un efecte pot rebre el que necessita sense conèixer el combat real.

---

## T4 — Classe base dels efectes i primer efecte (dany)

**Descripció:** base comuna dels efectes i primer efecte concret. Aquí comença la reutilització de codi.

**Subtasques**
- [ ] Crear `CardEffectData` com a `ScriptableObject` abstracte a `Cards/Scripts/`.
- [ ] Mètode d'execució síncron que rep el context de T3.
- [ ] Cada efecte publica el nom del seu marcador per a la descripció (p. ex. `damage`).
- [ ] **Efectes sense estat mutable:** l'asset és compartit per totes les cartes que l'usen.
- [ ] Decidir qui llença els esdeveniments: l'operació de la interfície o l'executor.
- [ ] Decidir el nom de la classe concreta i el prefix dels assets d'efecte (p. ex. `DamageEffectData`).
- [ ] Implementar l'efecte de dany i crear-ne l'asset (un per efecte, no un per valor).
- [ ] Documentar en poques línies com es crea un efecte nou.

**Depèn de:** T3.
**Criteri de finalització:** existeix un efecte funcional sobre el contracte de context.

---

## T5 — Entrades d'efecte a la carta

**Descripció:** la carta referencia els seus efectes i aporta els valors.

**Subtasques**
- [ ] Definir l'estructura d'entrada: referència a `CardEffectData`, quantitat (enter) i objectiu. Camps fixos mínims.
- [ ] Afegir a `CardData` la llista d'entrades, que s'executen sempre en l'ordre de la llista.
- [ ] Propietat derivada: la carta requereix selecció si alguna entrada té l'objectiu "enemic triat".
- [ ] La carta exposa el cost i si requereix selecció. Combat valida; Cards no depèn de Combat.
- [ ] Assignar a `Card_Strike` una entrada de dany a l'enemic triat.
- [ ] Comprovar l'Inspector per defecte amb la llista d'entrades.

**Depèn de:** T2 i T4.
**Criteri de finalització:** una carta defineix els seus efectes amb quantitat i objectiu, i sap si requereix selecció.

---

## T6 — Executor provisional i banc de proves (tancament de la iteració A)

**Descripció:** executor fi i escena de prova per jugar una carta de punta a punta. **Tot el que es crea aquí és provisional** i serà substituït pel sistema de Combat real.

**Subtasques**
- [ ] Executor fi provisional: rep la carta, la font i l'enemic triat; resol els objectius concrets (incloent-hi tots els enemics i l'aleatori), construeix el context i executa les entrades en ordre, de manera síncrona.
- [ ] Flux de jugar una carta: validar (energia provisional senzilla i selecció), descomptar el cost i executar. La validació real serà de Combat.
- [ ] Crear l'escena a `Assets/_Project/Scenes/` (nom provisional; encara no hi ha convenció).
- [ ] Controls mínims: triar un enemic quan cal, jugar la carta i mostrar el resultat. La solució més simple, sense tecnologia de UI definitiva.
- [ ] Provar `Card_Strike`: aplica el dany a l'enemic triat.
- [ ] Marcar tot el codi provisional.
- [ ] **Revisió de la iteració A:** anotar què es repeteix i què incomoda abans de generalitzar.

**Depèn de:** T3 i T5.
**Criteri de finalització:** una carta es juga contra un objectiu i produeix l'efecte esperat.

---

## T7 — Segon efecte i codi comú

**Descripció:** validar que la base no queda lligada a un sol efecte i extreure el codi comú ara que la repetició és real.

**Subtasques**
- [ ] **D6.** Triar el segon efecte amb l'usuari. Ha de limitar-se al que suporten els objectius provisionals (només vida); no s'introdueix cap sistema d'estats.
- [ ] Implementar el segon efecte i crear-ne l'asset.
- [ ] Extreure a la base o a una classe intermèdia el codi realment compartit. No s'abstreu per avançat.
- [ ] Provar una carta amb entrades barrejades (p. ex. dany a l'enemic triat i un efecte sobre un mateix).
- [ ] Provar tots els enemics i l'enemic aleatori amb els dos enemics provisionals.
- [ ] Comprovar que els efectes continuen sense estat mutable.

**Depèn de:** T6.
**Criteri de finalització:** dos efectes funcionals que comparteixen codi comú i funcionen amb tots els objectius.

---

## T8 — Reutilització d'efectes i validacions

**Descripció:** comprovar que els valors viuen a la carta i que l'Inspector és còmode.

**Subtasques**
- [ ] Crear una segona carta que reutilitzi el mateix asset d'efecte amb una quantitat diferent.
- [ ] Comprovar que l'Inspector mostra bé la llista d'entrades i que és còmode d'editar.
- [ ] Validacions a l'Editor: llista buida, entrada sense efecte i dues entrades del mateix efecte que xoquen en el nom del marcador.
- [ ] Decidir si cada efecte declara els objectius que admet i, si és així, avisar quan una entrada n'usa un que no admet.
- [ ] Provar les dues cartes al banc de proves.

**Depèn de:** T7.
**Criteri de finalització:** dues cartes usen el mateix asset d'efecte amb quantitats diferents i l'Editor avisa dels errors habituals.

---

## T9 — Textos amb claus

**Descripció:** textos només en anglès, amb una taula central i descripcions compostes amb marcadors. No inclou cap altre idioma ni el sistema de localització definitiu.

**Subtasques**
- [ ] Decidir el format exacte de la taula JSON. Per defecte, una llista de parells clau-text, perquè `JsonUtility` no llegeix diccionaris directament.
- [ ] Decidir com es carrega el fitxer (p. ex. una referència a un `TextAsset`).
- [ ] Crear la taula en anglès a `Core`.
- [ ] Codi de cerca que torna el text per a una clau. Per defecte, si falta la clau, torna la clau i avisa per consola.
- [ ] Decidir la convenció de noms de claus (p. ex. `card.strike.name`).
- [ ] Avís a l'Editor si una clau de `CardData` no existeix a la taula (completa T2).
- [ ] Descripció amb marcadors amb nom: substituir `{damage}` per la quantitat de l'entrada, segons el nom que publica l'efecte. Decidir què passa amb un marcador desconegut.
- [ ] Provar amb `Card_Strike` en anglès.
- [ ] Deixar anotat com s'afegiria un idioma (un JSON per idioma), sense implementar-ho.

**Depèn de:** T4 i T5.
**Criteri de finalització:** nom i descripció d'una carta surten de la taula JSON, amb els valors de les entrades dins de la descripció.

---

## T10 — Baralla del jugador (incorporar i eliminar cartes)

**Descripció:** estructura de dades de la baralla del jugador durant la partida. La mà, el robar i el descartar pertanyen a Combat.

**Subtasques**
- [ ] **D5. Decidir la representació de la baralla:** referències a `CardData` o instàncies de carta en execució (per a modificacions temporals o millores), i com es declara el mall inicial.
- [ ] Definir l'estructura de dades segons D5.
- [ ] Operacions: afegir, eliminar, consultar i comptar. Han d'admetre cartes duplicades.
- [ ] Casos límit: eliminar una carta que no hi és, baralla buida. Decidir el comportament de cada cas.
- [ ] Valorar si cal un event de canvi perquè la UI o altres sistemes reaccionin. Només si D5 ho justifica.
- [ ] Carregar el mall inicial segons la declaració decidida a D5.
- [ ] Verificar afegir i eliminar al banc de proves.

**Depèn de:** T2.
**Criteri de finalització:** es poden afegir i eliminar cartes i la baralla es comporta bé en els casos límit.

---

## T11 — Verificació, documentació i tancament

**Descripció:** comprovar l'èpica contra els seus criteris. Els problemes que apareguin es registren per a la iteració següent, no es resolen aquí.

**Subtasques**
- [ ] Prova manual de cada criteri de finalització de l'èpica i registre dels resultats.
- [ ] Captures de pantalla i fragments de codi guardats per a la memòria (identificadors en anglès).
- [ ] Revisar el compliment de les convencions i que no hi ha errors ni warnings.
- [ ] Anotar problemes i millores detectats per a la següent iteració.
- [ ] **Proves automàtiques ajornades:** recuperar-les quan es decideixi afegir assembly definitions.
- [ ] Actualitzar els documents del projecte amb les decisions D5 i D6 i l'estat de l'èpica.
- [ ] Comprovar que els assets nous es versionen bé (`.meta` inclosos) i que, si s'afegeix el primer binari, apareix a `git lfs ls-files`.
- [ ] Tancar l'èpica i revisar el tauler.

**Depèn de:** T8, T9 i T10.
**Criteri de finalització:** tots els criteris de l'èpica comprovats, registrats i documentats.
