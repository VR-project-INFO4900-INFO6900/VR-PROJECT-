# Crédits

Projet INFO4900 – Escape Room VR, salle D213 (Meta Quest 3).
Équipe : Yassine Elanaoui, Mariama Sere Conde, Mamadou Alimou Sadjo Diallo, Youssef Fanna.

Tout asset externe (modèle 3D, texture, son, police, script) est noté ici. Les éléments créés par l'équipe pour le projet sont aussi listés, pour montrer leur origine. L'usage des outils d'IA est décrit dans [USAGE_IA.md](USAGE_IA.md).

## 1. Modèles 3D et textures

| Asset | Auteur / source | Licence | Lien | Utilisé pour | Ajouté par |
| --- | --- | --- | --- | --- | --- |
| Pack de clés « Keys » (modèles Simple_02 et Simple_03) | Gabies Assets (Unity Asset Store) | Standard Unity Asset Store EULA | Unity Asset Store, éditeur Gabies Assets | Modèle de la clé de l'énigme 1 (`Assets/Prefabs/cle.prefab`, dossier `Assets/Gabies_Assets/Keys/`) | Yassine |
| Modèle USB Stick | Grab3D | CC0 1.0 (domaine public) | https://grab3d.com/models/electronics/usb-stick/ | Clé USB de l'énigme 2 (`Assets/Models/usb-stick.fbx`) | Mariama |
| Salle D213 (maillages) | Créée pour le projet : script `SalleD213Builder.cs` et ProBuilder, à partir de nos mesures | Création originale | — | `Assets/Models/Salle_D213_Maillages.asset`, prefab `Salle_D213` | Mamadou |
| Texture de moquette | Générée par le script de la salle | Création originale | — | Sol de la salle D213 | Mamadou |
| Salle de fin (tapis rouge, trophée, confettis) | Créée pour le projet avec des primitives Unity (`SalleFinBuilder.cs`) | Création originale | — | Prefab `SalleFin` | Youssef |
| Photos et vidéo de la salle D213 | Prises par Mamadou dans le local D213 | Création originale | — | Référence pour les mesures (`docs/salle-D213/`) | Mamadou |

## 2. Sons

| Asset | Auteur / source | Licence | Lien | Utilisé pour | Ajouté par |
| --- | --- | --- | --- | --- | --- |
| Son d'ambiance D213 (néons et ventilation) | Créé pour le projet : généré par un script Python (bourdonnement 120 Hz et bruit filtré) | Création originale | — | `Assets/Audio/D213_Ambiance_Neons_Ventilation.wav`, son 3D en boucle dans la salle | Mamadou |
| Son d'ouverture de la porte de sortie | Créé pour le projet : généré par un script Python (déclic de serrure et grincement de charnière) | Création originale | — | `Assets/Audio/D213_Porte_Ouverture.wav`, son 3D joué par la porte à la victoire (#7) | Mamadou |
| Son d'ouverture du tiroir | Créé pour le projet : généré par un script Python (déclics de serrure, glissement, choc de fin) | Création originale | — | `Assets/Audio/D213_Tiroir_Ouverture.wav`, joué quand la clé ouvre le tiroir | Yassine |
| Clic du bouton Commencer | Créé pour le projet : généré par un script (clic court de 70 ms) | Création originale | — | `Assets/Audio/UI_Clic_Commencer.wav`, bouton de l'écran d'accueil (#5) | Youssef |
| Fanfare de la salle de fin | Créé pour le projet : généré par un script (3,2 s) | Création originale | — | `Assets/Audio/SalleFin_Fanfare.wav`, salle de fin | Youssef |
| Son de réussite du clavier | rayfaiq (Freesound) | CC0 1.0 (domaine public) | https://freesound.org/people/rayfaiq/sounds/810706/ | `Assets/Audio/success-sound.mp3` | Mariama |
| Son d'erreur du clavier | distillerystudio (Freesound) | CC BY 3.0 | https://freesound.org/people/distillerystudio/sounds/327738/ | `Assets/Audio/error-sound.wav` | Mariama |
| Indice sonore de la clé (`Button_14_hover.wav`) | Unity Technologies (VR Template Assets) | Fourni avec Unity | Unity Hub > Nouveau projet > VR | Son répété par la clé cachée (`IndiceSonore.cs`) | Yassine |

## 3. Polices

| Asset | Auteur / source | Licence | Lien | Utilisé pour | Ajouté par |
| --- | --- | --- | --- | --- | --- |
| Liberation Sans (fournie avec TextMesh Pro) | Red Hat / Unity Technologies | SIL Open Font License 1.1 | Fournie avec TextMesh Pro | Textes de l'écran d'accueil, du minuteur, de la plaque, de l'aide binaire au tableau et du temps final | Équipe |

## 4. Modèle de projet et packages Unity

| Asset | Auteur / source | Licence | Lien | Utilisé pour | Ajouté par |
| --- | --- | --- | --- | --- | --- |
| VR Template Assets | Unity Technologies | Fourni avec Unity (modèle de projet VR) | Unity Hub > Nouveau projet > VR | Base du projet (XR Origin, manettes, matériaux, prefabs du modèle VR) | Projet de base |
| XR Interaction Toolkit 3.6.1 | Unity Technologies (`com.unity.xr.interaction.toolkit`) | Unity Companion License | Package Manager | Saisie, sockets, téléportation, retour haptique, simulateur XR | Équipe |
| Universal Render Pipeline 17.6 | Unity Technologies (`com.unity.renderpipelines.universal`) | Unity Companion License | Package Manager | Rendu et matériaux | Équipe |
| ProBuilder 6.1.4 | Unity Technologies (`com.unity.probuilder`) | Unity Companion License | Package Manager | Géométrie de la salle D213 | Mamadou |
| OpenXR, Meta OpenXR, XR Hands, Input System, TextMesh Pro | Unity Technologies | Unity Companion License | Package Manager | Support du Meta Quest 3, entrées et textes | Équipe |

## 5. Code

Les scripts de `Assets/Scripts/` et `Assets/Scripts/Editor/` ont été écrits pour ce projet par l'équipe, avec l'aide d'outils d'IA. Le détail (qui, quel outil, pour quoi, ce qui a été vérifié) est dans [USAGE_IA.md](USAGE_IA.md).
