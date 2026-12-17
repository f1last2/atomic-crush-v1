# Atomic Crush

Jeu mobile éducatif en 3D, réalisé avec Unity, pour apprendre à **équilibrer des équations chimiques**. On aide Aj, un lycéen envoyé dans la dimension des atomes par son professeur de chimie.

| 1. Équilibrer l'équation | 2. Collecter les atomes |
|:---:|:---:|
| ![Les nombres se choisissent avec le stick](docs/images/equilibrage.jpg) | ![Aj cherche les atomes manquants](docs/images/collecte.jpg) |
| **3. Découvrir à quoi sert la réaction** | **Menu principal** |
| ![Carte « Dans la vraie vie »](docs/images/decouverte.jpg) | ![Menu du jeu](docs/images/menu.jpg) |

*Captures faites dans le simulateur de téléphone de Unity.*

## Le principe

Une réaction chimique ne crée et ne détruit aucun atome : il en faut autant à gauche qu'à droite de la flèche. Chaque niveau fait pratiquer cette règle :

1. **Équilibrer** : on choisit le nombre de chaque molécule. Une balance penche tant que l'équation est fausse.
2. **Collecter** : on attrape les atomes du produit manquant avant la fin du temps.
3. **Comprendre** : les atomes s'assemblent, puis une carte explique la réaction dans la vie courante.

## Fonctionnalités

- 5 niveaux, de la chaux à la rouille, du plus simple au plus difficile
- Compteur par élément et bouton **Indice** pendant l'équilibrage
- Professeur qui conseille et explique chaque erreur
- Séries, étoiles, gemmes et boutique de vies
- Symbole écrit sur chaque atome, pour ne pas dépendre des couleurs
- Outils dans Unity pour vérifier les équations et exporter l'APK

## Commandes

| Action | Téléphone | Clavier (essais dans Unity) |
|---|---|---|
| Choisir une molécule | Stick gauche / droite | Flèches gauche / droite |
| Changer son nombre | Stick haut / bas, ou boutons **+** et **-** | Flèches haut / bas |
| Déplacer Aj | Stick | Flèches |
| Prendre un atome | Bouton **Prendre** | Espace |

Le clavier ne répond pas dans la fenêtre **Simulator** : il faut passer en fenêtre **Game**.

## Installer et lancer

### Sur Android

Il faut **Android 6 ou plus** et un processeur ARM 64 bits.

1. Récupérer `AtomicCrush.apk`, ou le créer depuis Unity avec **Atomic Crush > Exporter l'APK Android**.
2. Copier le fichier sur le téléphone, puis l'ouvrir pour l'installer.

### Dans Unity

1. Installer **Unity 6000.0.32f1** avec le module **Android Build Support**.
2. Cloner le dépôt, puis l'ajouter dans Unity Hub avec **Add**.
3. Ouvrir `Assets/Scenes/Preload.unity` et appuyer sur **Play**.

Il faut toujours partir de la scène `Preload` : c'est elle qui charge les vies, les gemmes et le niveau.

## Technologies

| Outil | Utilisation |
|---|---|
| Unity 6000.0.32f1 | Moteur de jeu, rendu Built-in |
| C# | Jeu et outils |
| TextMesh Pro, Unity UI | Textes et interface |
| Joystick Pack | Stick tactile |
| LeanTween | Animations des panneaux |

## Documentation

| Document | Contenu |
|---|---|
| [Règles du jeu](docs/REGLES-DU-JEU.md) | Parcours, points, étoiles, vies, boutique |
| [Chimie](docs/CHIMIE.md) | Les 5 réactions, les solutions et les choix pédagogiques |
| [Architecture](docs/ARCHITECTURE.md) | Scènes, scripts et enchaînement du code |
| [Guide du développeur](docs/GUIDE-DEVELOPPEUR.md) | Tester, ajouter un niveau, exporter, dépanner |
| [Journal des versions](CHANGELOG.md) | Ce qui change dans la V1 |
| [Crédits](CREDITS.md) | Projet d'origine, ressources et licences |

## Limites de la V1

- Testée dans le simulateur de Unity, pas encore sur un vrai téléphone.
- L'APK demande l'accès à l'identifiant publicitaire et aux achats Google Play, à cause de modules Unity que le jeu n'utilise pas.
- Les textes de chimie n'ont pas encore été relus par un enseignant.

## Idées pour la suite

- **Carnet de découvertes** : une carte à collectionner par réaction réussie
- **Réaction mystère** : deviner le produit avant de jouer
- **Défi chrono** : un maximum d'équations en 2 minutes

## Crédits

Atomic Crush est basé sur [Chemicon](https://github.com/bagiasn/chemicon), un jeu de Nikos (bagiasn). Le détail est dans [CREDITS.md](CREDITS.md).
