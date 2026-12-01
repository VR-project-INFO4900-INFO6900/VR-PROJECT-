# Escape Room VR – Salle D213

Projet de cours **INFO4900 – Réalité virtuelle**, Université de Moncton (prof. Ghazal Rouhafzay), automne 2026.
Jeu d'évasion en réalité virtuelle pour **Meta Quest 3**, développé avec Unity.

## Équipe

| Membre                      | Rôle principal                            | Contributions principales                                                                                                                           |
| --------------------------- | ----------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------- |
| Yassine Elanaoui            | Gestion de projet et intégration          | Organisation, réunions, intégration dans la scène principale, écrans de fin, détection de la clé et de la clé USB, audio 3D et indice sonore, tests |
| Mariama Sere Conde          | Interactions                              | Tiroir et serrure, clé USB et port, clavier à code, couches d'interaction Cle/USB, vibration des manettes                                           |
| Mamadou Alimou Sadjo Diallo | Environnement 3D, éclairage et sons       | Relevé et modélisation de la salle D213, éclairage précalculé, GameManager, sons, porte de sortie                                                   |
| Youssef Fanna               | Build, tests et interface                 | Configuration Android/OpenXR, écran d'accueil, minuteur, marches téléportables, salle de fin                                                        |
| Khamad Sarr                 | Locomotion (jusqu'à son retrait du cours) | Téléportation et rotation, croquis de l'écran                                                                                                       |

## Objectif

Recréer la vraie salle **D213** du campus et y enfermer le joueur : il a **10 minutes** pour résoudre trois énigmes enchaînées et trouver le code de la porte de sortie.

## Scénario

1. **Accueil** – Le joueur lit les consignes sur l'écran fixé au mur et appuie sur **Commencer**. Le minuteur démarre.
2. **Énigme 1 : la clé** – Une clé est cachée dans la salle ; un petit son 3D aide à la repérer. Elle ouvre le **tiroir**.
3. **Énigme 2 : la clé USB** – Le tiroir contient une clé USB. Branchée dans l'**ordinateur du professeur**, elle affiche **101010** à l'écran.
4. **Énigme 3 : le code** – Avec l'aide binaire du **tableau blanc**, le joueur convertit 101010 en **42** et le tape sur le **clavier** à côté de la porte.
5. **Victoire** – La porte s'ouvre sur une **salle de fin** (trophée, temps final, confettis).
   **Échec** – À 00:00, l'écran « Temps écoulé ! » apparaît. Le bouton **Recommencer** relance la partie dans les deux cas.

Les énigmes doivent être faites **dans l'ordre** : un code tapé trop tôt est refusé.

## Fonctionnalités (critères du cours)

| Critère                | Dans le projet                                                                                                                        |
| ---------------------- | ------------------------------------------------------------------------------------------------------------------------------------- |
| Environnement immersif | Salle D213 à l'échelle réelle, construite d'après des mesures et photos (`docs/salle-D213`)                                           |
| Locomotion             | Téléportation, déplacement continu et rotation par crans ; marches des gradins téléportables                                          |
| Interactions           | Saisir la clé et la clé USB, ouvrir la serrure, brancher la clé USB, appuyer sur les touches du clavier et sur les boutons des écrans |
| Retour utilisateur     | Sons 3D, vibration des manettes, clavier vert/rouge, tiroir et porte animés, écran de l'ordinateur                                    |
| Interface immersive    | Écran d'accueil, minuteur et écrans de fin fixés aux murs de la salle (pas d'interface collée aux yeux)                               |
| Gestion des états      | Accueil → Énigme 1 → 2 → 3 → Victoire ou Échec → Recommencer                                                                          |
| Fonctionnalité avancée | **Audio spatial** (indice sonore de la clé, sons 3D), **retour haptique**, rig compatible avec le **suivi des mains**                 |
| Stabilité et confort   | Éclairage précalculé, soleil en mode Baked, téléportation recommandée pour le confort                                                 |

## Technologies

- **Unity 6000.6.5f1** (Unity 6), Universal Render Pipeline 17.6
- **OpenXR 1.18** avec **Meta OpenXR 2.6.1** (Meta Quest 3), XR Plug-in Management 4.7
- **XR Interaction Toolkit 3.6.1**, XR Hands 1.9, XR Core Utils 2.6
- Input System 1.20, ProBuilder 6.1.4, TextMesh Pro

## Ouvrir le projet

1. Installer **Unity 6000.6.5f1** avec le module **Android Build Support** (OpenJDK, Android SDK & NDK).
2. Cloner le dépôt : `git clone https://github.com/VR-project-INFO4900-INFO6900/VR-PROJECT-.git`
3. Dans Unity Hub : **Add** > choisir le dossier `EscapeRoomVR`.
4. Ouvrir la scène **`Assets/Scenes/EscapeRoom_D213.unity`**.

## Construire et installer sur le Quest 3

1. Activer le **mode développeur** du casque (application Meta Horizon) et le brancher en USB-C ; accepter « Autoriser le débogage USB ».
2. **File > Build Profiles** > **Android** (Switch Platform si besoin).
3. Dans **Scene List**, seule `Scenes/EscapeRoom_D213` doit être cochée (position 0).
4. **Run Device** : choisir le Quest 3, puis **Build And Run**.

APK et vidéo de démonstration (1 min 35, filmée dans le Meta Quest 3) : [Release v1.0](https://github.com/VR-project-INFO4900-INFO6900/VR-PROJECT-/releases/tag/v1.0).
Installation manuelle : `adb install -r EscapeRoomVR.apk`, puis dans le casque : Bibliothèque > Sources inconnues.

## Jouer

| Action                              | Commande                                                                |
| ----------------------------------- | ----------------------------------------------------------------------- |
| Se téléporter                       | Joystick droit vers l'avant, viser le sol, relâcher                     |
| Se déplacer                         | Joystick gauche                                                         |
| Tourner                             | Joystick droit à gauche ou à droite                                     |
| Attraper un objet                   | Bouton de préhension (sur le côté de la manette)                        |
| Appuyer sur un bouton ou une touche | Toucher avec le doigt ou viser avec le rayon et appuyer sur la gâchette |

### Tester sans casque (dans Unity)

Le **XR Device Simulator** démarre avec **Play**. L'objet `RaccourcisTest` (éditeur seulement) permet de faire le parcours au clavier :
**F1** Commencer · **F2** clé dans la serrure · **F3** clé USB dans le port · **F4** taper 42.
Le composant **GameManager** a aussi un menu **⋮ > Test** (démarrer, résoudre l'énigme, plus que 5 secondes, recommencer).

## Architecture

Un **GameManager** unique gère l'état du jeu, le minuteur et le code de la porte. Les énigmes l'informent avec `GameManager.Instance.TerminerEnigme(n)` ; les écrans, la porte et les sons écoutent son événement `EtatChange`. Aucun script ne dépend directement d'un autre : chaque partie peut être testée seule.

```mermaid
flowchart LR
    A["Accueil"] -->|"Commencer"| E1["Énigme 1<br/>clé → tiroir"]
    E1 -->|"TerminerEnigme(1)"| E2["Énigme 2<br/>clé USB → ordinateur"]
    E2 -->|"TerminerEnigme(2)"| E3["Énigme 3<br/>code 42 → clavier"]
    E3 -->|"TerminerEnigme(3)"| V["Victoire<br/>porte + salle de fin"]
    E1 & E2 & E3 -->|"10 min écoulées"| X["Échec"]
    V -->|"Recommencer"| A
    X -->|"Recommencer"| A
```

| Script (`Assets/Scripts`)                        | Rôle                                                                          |
| ------------------------------------------------ | ----------------------------------------------------------------------------- |
| `GameManager`                                    | États du jeu, minuteur de 10 min, code de la porte, Recommencer               |
| `EcranAccueil`, `AffichageMinuteur`, `EcranFin`  | Consignes et bouton Commencer, minuteur au mur, écrans de victoire et d'échec |
| `SerrureTiroir`, `DetecteurCle`, `CleDansTiroir` | Énigme 1 : la clé ouvre le tiroir, qui glisse avec son son                    |
| `PortUSB`, `DetecteurUSB`                        | Énigme 2 : la clé USB affiche le code en binaire                              |
| `ClavierCode`                                    | Énigme 3 : saisie et validation du code                                       |
| `PorteSortie`, `SalleFin`                        | Victoire : ouverture de la porte, salle de fin                                |
| `IndiceSonore`                                   | Son 3D qui aide à trouver la clé                                              |
| `PointDeDepart`                                  | Replace le joueur au départ (aussi après Recommencer)                         |
| `RaccourcisTest`                                 | Touches F1 à F4 pour tester dans l'éditeur                                    |

Outils d'éditeur (menu **Outils**, dossier `Assets/Scripts/Editor`) : construction de la salle D213, interface joueur, salle de fin, passage des sons en 3D, réglage des interactions et de la vibration.

### Dossiers

```
EscapeRoomVR/Assets/
├── Scenes/      EscapeRoom_D213 (scène principale) + scènes de test de chaque membre
├── Prefabs/     Salle_D213, Tiroir, cle, CleUSB, PortUSB, ClavierCode, EcranAccueil, Minuteur, SalleFin
├── Scripts/     scripts du jeu (+ Editor/ : outils)
├── Audio/       sons du projet
└── Materials/, Models/
docs/            relevé de la salle D213 (mesures, photos), croquis, notes de confort
```

## Choix techniques

- **Salle fidèle à la réalité** : construite par script (ProBuilder) à partir de mesures prises dans la vraie salle.
- **Machine à états + événements** : un seul GameManager, les autres scripts réagissent à ses changements d'état. Recommencer recharge simplement la scène.
- **Ordre des énigmes imposé** pour garder un parcours clair.
- **Couches d'interaction Cle et USB** : chaque prise (serrure, port USB) n'accepte que le bon objet.
- **Interface dans le monde** : écrans fixés aux murs plutôt qu'une interface 2D devant les yeux.
- **Confort** : téléportation et rotation par crans ; textes à hauteur des yeux.
- **Performance sur Quest** : éclairage précalculé, soleil en mode Baked.
- **Sons créés pour le projet** par script Python (ambiance, porte, tiroir) : pas de problème de licence.

## Limitations connues

- Avec **Quest Link** (jeu lancé depuis le PC), la hauteur du sol peut être mal calibrée ; l'APK installé sur le casque n'a pas ce problème.
- Un seul casque, partagé avec un autre groupe : les tests sur casque ont été moins fréquents que les tests dans l'éditeur.
