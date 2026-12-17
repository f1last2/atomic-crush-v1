# Architecture

## Vue d'ensemble

```mermaid
flowchart LR
    P[Scène Preload<br/>AppController] --> M[Scène MainMenu<br/>LoadSceneOnClick]
    M --> L[Scène LevelX<br/>LevelController]
    L --> F[LevelFlow]
    R[(Reactions)] --> F
    F --> B[BalanceBoard<br/>étape 1]
    F --> A[Atom<br/>étape 2]
    F --> C[FollowCamera]
    F --> U[UIManager<br/>panneaux de fin]
    U --> L
```

Chaque scène de niveau contient le décor, Aj et les panneaux de fin. Le reste (équation, atomes, interface) est créé par le code au lancement, à partir des données de `Reactions.cs`.

## Dossiers

```
Assets/
├── Scripts/
│   ├── Chemistry/     Cœur du jeu : réactions, équilibrage, collecte
│   ├── Core/          Sauvegarde, panneaux
│   ├── Level/         Niveau, déplacement d'Aj
│   ├── MainMenu/      Boutons du menu
│   ├── UI/            Panneaux : bonus, échec, boutique
│   └── Editor/        Menu « Atomic Crush » de Unity
├── Scenes/            Preload, MainMenu et Levels/
├── Resources/AtomicCrush/   Sons et visages du professeur chargés par le code
├── Models, Animation, Textures   Personnage Aj
└── Audio, Sprites, Fonts, Materials, Prefabs
```

`Joystick Pack`, `LeanTween`, `FatMachines` et `TextMesh Pro` sont des ressources externes : voir [CREDITS.md](../CREDITS.md).

## Ordre des scènes

| Index | Scène | Niveau affiché |
|---|---|---|
| 0 | `Preload` | |
| 1 | `MainMenu` | |
| 2 | `Level1` | 1, calcaire |
| 3 | `Level5` | 2, soufre |
| 4 | `Level4` | 3, sel |
| 5 | `Level2` | 4, gaz |
| 6 | `Level3` | 5, rouille |

**Attention :** le nom d'une scène ne correspond pas à son numéro de niveau. L'ordre va du plus simple au plus difficile, et il est défini par `Reactions.SceneOrder`.

## Scripts

### `Chemistry/` : cœur du jeu

| Fichier | Rôle |
|---|---|
| `Reactions.cs` | Données : éléments, formules, équations, textes. Calcule aussi si une équation est équilibrée. |
| `LevelFlow.cs` | Chef d'orchestre du niveau : étapes, chrono, collecte, série, assemblage, résultat |
| `BalanceBoard.cs` | Étape 1 : cartes, stick, balance, compteurs, indice |
| `Atom.cs` | Un atome : rebonds, symbole face à la caméra, orbite autour d'Aj, assemblage |
| `FollowCamera.cs` | Caméra qui suit Aj sans tourner avec lui |
| `Ui.cs` | Fonctions communes pour créer l'interface : couleurs, boutons, textes |

### Autres scripts

| Fichier | Rôle |
|---|---|
| `Core/AppController.cs` | Vies, gemmes et niveau en cours. Reste présent dans toutes les scènes. |
| `Core/UIManager.cs` | Accès aux 4 panneaux de fin |
| `Core/ShowHidable.cs` | Base des panneaux : afficher et cacher avec animation |
| `Core/SimpleCoroutine.cs` | Attentes utilisées par `ShowHidable` |
| `Level/LevelController.cs` | Entrée du niveau, perte de vie, niveau suivant |
| `Level/ThirdPersonUserControl.cs` | Lit le stick et le clavier |
| `Level/ThirdPersonCharacter.cs` | Déplace et anime Aj |
| `UI/CollectCoinsPanel.cs` | Bonus de gemmes |
| `UI/RevivalPannel.cs` | Panneau « Raté ! » |
| `UI/GameOverPannel.cs` | Panneau « Perdu » |
| `UI/ShopPannel.cs` | Boutique de vies |
| `UI/SpawnBlockAnimation.cs` | Apparition animée d'un élément d'interface |
| `MainMenu/*.cs` | Commencer, quitter, navigation au clavier |
| `Editor/AtomicCrushTools.cs` | Vérification, essai et export APK |

### Scripts gardés mais inutilisés

`LifeRegeneratorManager`, `JoystickPlayerController`, `Rotator` et `TestCode.cs` viennent des versions précédentes et ne servent plus. `TimerEvents` est vide : il reste parce que les scènes y font encore référence.

## Déroulement d'un niveau

1. `LevelController.Start()` cache l'ancienne interface et lance `LevelFlow.Begin()` avec la réaction de la scène.
2. `LevelFlow` place Aj et la caméra, puis crée l'interface.
3. `BalanceBoard` envoie l'événement `Solved` quand l'équation est juste.
4. `StartCollecting()` calcule les atomes nécessaires et crée les 26 atomes.
5. À chaque image, `FindTarget()` cherche l'atome le plus proche, à moins de 2,9 m.
6. `Collect()` accepte ou refuse l'atome visé.
7. Quand tout est trouvé, `Celebrate()` assemble le produit, puis `ShowResult()` affiche la carte.
8. Si le temps est écoulé, `TimeOut()` appelle `LevelController.LoseLife()`.

Après un échec, la scène est rechargée. La variable statique `s_SolvedScene` retient que l'équation est déjà résolue : on passe directement à la collecte.

## Vérifier l'équilibre

Pour chaque élément, `Reaction.Count()` additionne *nombre devant la formule × atomes dans la formule*, à gauche puis à droite. L'équation est équilibrée si les deux totaux sont égaux pour tous les éléments. `IsSimplest()` vérifie ensuite que ce sont les plus petits nombres.

## Sauvegarde

`AppController` utilise `PlayerPrefs` :

| Clé | Contenu | Au lancement |
|---|---|---|
| `GEMS` | Gemmes | Conservées |
| `ACTUAL_LEVEL` | Niveau en cours | Conservé |
| `LIFES` | Vies | Remises à 3 |
| `BEST_SCORE` | Meilleur score | Prévu, mais pas utilisé |

## Choix techniques

- **Données séparées du code** : une réaction se décrit en quelques lignes dans `Reactions.cs`, et les mêmes scripts servent aux 5 niveaux.
- **Interface créée par le code** : les 5 scènes ont la même interface, sans la copier 5 fois.
- **Prise de l'atome dès que le doigt touche l'écran** : attendre que le doigt se relève faisait rater des atomes en mouvement.
- **Caméra stable** : pousser le stick vers le haut avance toujours vers le fond de la salle.
