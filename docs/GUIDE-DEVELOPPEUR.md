# Guide du développeur

## Menu « Atomic Crush » dans Unity

| Commande | Rôle |
|---|---|
| **Vérifier les équations et l'ordre des niveaux** | Contrôle chaque équation et règle l'ordre des scènes |
| **Essai : étape suivante** | Pendant le jeu : passe l'équilibrage, puis attrape un atome utile à chaque clic |
| **Exporter l'APK Android** | Crée `Builds/AtomicCrush.apk` |

Les résultats de la vérification et de l'export sont écrits dans `Logs/atomic-crush.txt`.

## Tester

1. Ouvrir `Assets/Scenes/Preload.unity`, puis appuyer sur **Play**.
2. Avec la fenêtre **Simulator**, jouer à la souris comme avec un doigt. Avec la fenêtre **Game**, utiliser les flèches et Espace.
3. Pour aller vite, cliquer sur **Atomic Crush > Essai : étape suivante**.

Pour repartir de zéro, effacer la sauvegarde avec **Edit > Clear All PlayerPrefs**.

### À vérifier avant une nouvelle version

- [ ] **Vérifier les équations** affiche `OK` pour chaque niveau
- [ ] Les 5 niveaux se terminent, puis le jeu revient au menu
- [ ] Un mauvais atome est refusé et enlève 3 secondes
- [ ] Temps écoulé : le panneau « Raté ! » s'affiche, et **Réessayer** passe directement à la collecte
- [ ] À 0 vie : un achat dans la boutique relance le niveau
- [ ] L'APK s'installe et se joue sur un vrai téléphone

Dans la V1, tout a été vérifié dans le simulateur, sauf le dernier point.

## Modifier une réaction

Tout se trouve dans `Assets/Scripts/Chemistry/Reactions.cs`. Exemple avec le gaz de cuisine :

```csharp
["Level2"] = new Reaction
{
    Title = "La flamme du gaz de cuisine",
    Lesson = "Astuce : équilibre d'abord le carbone...",   // conseil du professeur
    Fact = "Le gaz de ville est surtout du méthane...",     // carte de fin
    Time = 60,                                              // secondes de collecte
    Effect = new Color(0.4f, 0.65f, 1f),                    // couleur des particules
    Terms = new[]
    {
        //       réponse, départ, produit ?, à construire ?, élément, nombre, ...
        new Term(1, 1, false, false, Element.C, 1, Element.H, 4),   // CH4
        new Term(2, 1, false, false, Element.O, 2),                 // O2
        new Term(1, 1, true,  true,  Element.C, 1, Element.O, 2),   // CO2
        new Term(2, 1, true,  false, Element.H, 2, Element.O, 1),   // H2O
    },
},
```

Règles à respecter :

- Écrire les réactifs d'abord, puis les produits.
- Une seule formule est « à construire ».
- Les nombres de départ ne doivent pas être déjà équilibrés.
- Les réponses sont les plus petits nombres possibles, de 1 à 9.
- Un petit chiffre dans un texte s'écrit `<sub>2</sub>`.

## Ajouter un niveau

1. Dans Unity, dupliquer `Assets/Scenes/Levels/Level1.unity` et nommer la copie `Level6`.
2. Dans `Reactions.cs`, ajouter une entrée `["Level6"]` au dictionnaire `s_ByScene`.
3. Ajouter `"Level6"` à sa place dans `SceneOrder`.
4. Lancer **Atomic Crush > Vérifier les équations et l'ordre des niveaux**.

Pour un nouvel élément, ajouter une ligne dans la classe `Element` et le mettre dans la liste `All`.

## Régler la difficulté

| Valeur | Fichier | V1 |
|---|---|---|
| Durée de la collecte | `Reactions.cs`, `Time` | 60 s ou 90 s |
| Nombre d'atomes dans la salle | `LevelFlow.cs`, `AtomCount` | 26 |
| Distance pour attraper | `LevelFlow.cs`, `ReachDistance` | 2,9 m |
| Pénalité d'erreur | `LevelFlow.cs`, `WrongAtomPenalty` | 3 s |
| Gemmes par atome, série maximale | `LevelFlow.cs`, `GemsPerAtom`, `MaxCombo` | 5, x5 |
| Vitesse des atomes | `Atom.cs`, `MaxSpeed` | 7 m/s |
| Vitesse d'Aj | `ThirdPersonCharacter.cs`, `m_RunSpeed` | 7 m/s |

## Exporter l'APK

1. Dans **File > Build Profiles**, choisir **Android**, puis **Switch Platform**.
2. Lancer **Atomic Crush > Exporter l'APK Android**. Le premier export dure environ 10 minutes.
3. Attendre `Succeeded` dans `Logs/atomic-crush.txt`.

L'identifiant de l'application est `com.atomiccrush.jeu`. Le numéro interne augmente à chaque export, pour que le téléphone accepte la mise à jour.

L'APK n'est pas enregistré dans Git. Pour le partager, l'ajouter à une **Release** GitHub.

## Problèmes fréquents

| Problème | Solution |
|---|---|
| Unity demande d'enregistrer la scène pendant l'export | **Save** si l'on a modifié la scène, sinon **Don't Save** |
| Le clavier ne répond pas | Passer de la fenêtre **Simulator** à la fenêtre **Game** |
| Le jeu reprend à un autre niveau que le premier | C'est la sauvegarde : **Edit > Clear All PlayerPrefs** |
| Avertissements `FindObjectOfType is obsolete` | Sans effet sur le jeu : ancienne fonction de Unity |
| Le téléphone refuse l'installation | Autoriser les sources inconnues, ou désinstaller l'ancienne version |
