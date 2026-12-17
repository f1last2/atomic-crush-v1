# Règles du jeu

## Parcours d'un niveau

```mermaid
flowchart TD
    M[Menu] -->|Commencer| E[Étape 1 : équilibrer]
    E -->|Équation juste| C[Étape 2 : collecter]
    C -->|Tous les atomes| D[Carte Dans la vraie vie]
    D --> B[Bonus de gemmes]
    B -->|Niveau suivant| E
    B -->|Après le niveau 5| M
    C -->|Temps écoulé| V{Reste-t-il une vie ?}
    V -->|Oui| R[Raté : réessayer]
    V -->|Non| P[Perdu : boutique ou menu]
    R -->|Sans refaire l'équation| C
    P -->|Achat de vies| C
    P -->|Retour, 3 vies rendues| M
```

## Étape 1 : équilibrer

- Chaque molécule a un nombre, de 1 à 9. Les petits chiffres des formules ne changent jamais.
- Les compteurs comparent chaque élément : rouge `4 / 2` s'il y a un écart, vert `4 = 4` si c'est juste.
- La balance penche du côté qui a le plus d'atomes.
- **Indice** montre un élément mal compté et le côté où il en manque.
- Cette étape n'a pas de limite de temps.
- Une équation juste mais trop grande, comme 2 + 4 → 2 + 4, est signalée : il faut les plus petits nombres.

## Étape 2 : collecter

- Il faut construire le produit entre crochets jaunes. Les compteurs indiquent les atomes nécessaires.
- 26 atomes rebondissent dans la salle. Le plus proche d'Aj grossit, et le bouton affiche son symbole.
- Les atomes attrapés tournent autour d'Aj.
- Un atome inutile, ou en trop, coûte **3 secondes** et remet la série à zéro.
- La durée est de **60 secondes**, et de 90 secondes au niveau 5.

## Gemmes

Chaque bon atome rapporte 5 gemmes, multipliées par la série en cours, jusqu'à x5.

| Atomes à la suite | 1er | 2e | 3e | 4e | 5e et suivants |
|---|---|---|---|---|---|
| Gemmes gagnées | 5 | 10 | 15 | 20 | 25 |

À la fin du niveau, un curseur se déplace entre x2 et x5. Il faut toucher **Collecter** au bon moment pour gagner de 10 à 25 gemmes de plus. Les gemmes de la collecte ne sont gagnées que si le niveau est réussi.

## Étoiles

| Étoiles | Condition |
|---|---|
| 3 | Aucune erreur, et plus de 40 % du temps restant |
| 2 | 2 erreurs au maximum |
| 1 | Plus de 2 erreurs |

Les étoiles sont affichées à la fin du niveau, mais ne sont pas enregistrées.

## Vies et boutique

On a 3 vies à chaque lancement du jeu. On en perd une quand le temps est écoulé.

À 0 vie, la boutique s'ouvre si l'on a au moins 30 gemmes. Un achat relance le niveau. Sans assez de gemmes, le retour au menu rend 3 vies : on n'est jamais bloqué.

![Boutique de vies](images/boutique.jpg)

| Vies | Prix en gemmes |
|---|---|
| 2 | 30 |
| 4 | 40 |
| 6 | 50 |
| 8 | 60 |

Aucun achat avec de l'argent réel n'existe dans le jeu.

## Sauvegarde

Les gemmes et le niveau atteint sont conservés sur le téléphone. **Commencer** reprend au niveau en cours.
