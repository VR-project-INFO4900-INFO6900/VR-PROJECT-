# Usage de l'IA

Projet INFO4900 – Escape Room VR, salle D213 (Meta Quest 3).

Ce document regroupe l'usage de l'IA de chaque membre de l'équipe. Les ressources externes (modèles, sons, polices) sont dans [CREDITS.md](CREDITS.md).

**Règle de l'équipe :** tout ce qui a été produit avec l'IA a été relu, testé dans Unity et, pour le jeu final, sur le Meta Quest 3. Chaque membre peut expliquer le travail de sa partie.

## Résumé

| Membre                      | Rôle                                                                                          | Outil(s)                   | Utilisé pour                                                                                                           |
| --------------------------- | --------------------------------------------------------------------------------------------- | -------------------------- | ---------------------------------------------------------------------------------------------------------------------- |
| Yassine Elanaoui            | Gestion de projet et intégration (a aussi repris les tâches de Khamad Sarr après son retrait) | Claude (claude.ai)         | Intégration dans la scène principale, corrections des énigmes, écrans de fin, outils de test, son du tiroir, documents |
| Mariama Sere Conde          | Interactions                                                                                  | ChatGPT (OpenAI)           | Configuration XR, objets et interactions des énigmes, couches d'interaction, retour haptique                           |
| Mamadou Alimou Sadjo Diallo | Environnement et systèmes                                                                     | Claude Code, Claude (chat) | Analyse des mesures, construction de la salle, éclairage, GameManager, sons, revue du projet                           |
| Youssef Fanna               | Interface, salle de fin et build                                                              | Claude                     | Écran d'accueil, minuteur, salle de fin, marches téléportables, sons de l'interface, APK                               |

Quelques commits portent la ligne « Co-Authored-By: Claude », ajoutée automatiquement par l'outil. Ce travail est décrit dans les sections ci-dessous.

---

## Yassine Elanaoui – Gestion de projet et intégration

**Outil :** Claude (claude.ai), avec accès aux fichiers du projet sur mon ordinateur.

### Ce que j'ai fait avec l'IA

L'IA m'a aidé à écrire le code de base des scripts. C'est moi qui ai trouvé les problèmes en testant le jeu, et c'est moi qui ai trouvé les solutions. Parfois, l'IA m'a aidé à appliquer une correction plus rapidement. Pour les documents, j'ai écrit le README, le rapport et les présentations moi-même. ChatGPT a seulement corrigé le rapport et les présentations.

| Quoi                                                                                                                                                                                          | Aide de l'IA                                           | Ce que j'ai fait moi-même                                                                                                                                                                                                                                                                                          |
| --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Énigme 1 : la clé ouvre le tiroir (`DetecteurCle.cs`, `SerrureTiroir.cs`, `CleDansTiroir.cs`)                                                                                                 | Code de base des scripts                               | J'ai trouvé que le tiroir ne s'ouvrait pas avec la clé. J'ai testé dans le casque, corrigé le sens d'ouverture du tiroir (distance -0,3) et vérifié que la clé USB reste dans le tiroir.                                                                                                                           |
| Énigme 2 : la clé USB dans le port (`DetecteurUSB.cs`)                                                                                                                                        | Code de base du script                                 | J'ai trouvé que l'écran n'affichait pas 101010 quand on mettait la clé USB dans le port. J'ai vérifié que l'écran affiche 101010 seulement à l'énigme 2.                                                                                                                                                           |
| Clavier refusé avant l'énigme 3 (`ClavierCode.cs`, issue #2)                                                                                                                                  | Aide pour corriger le code plus rapidement             | J'ai trouvé le problème : on pouvait ouvrir la porte avec 42 avant la fin des énigmes 1 et 2. J'ai testé que ce n'est plus possible.                                                                                                                                                                               |
| Écrans de fin et point de départ (`EcranFin.cs`, `PointDeDepart.cs`)                                                                                                                          | Code de base des scripts                               | J'ai trouvé que les panneaux de victoire et d'échec s'affichaient avant la fin du jeu, et qu'on réapparaissait hors de la classe après Recommencer. L'équipe a choisi la solution : écrans fixes au même endroit, pas de téléportation, départ à côté de la porte. J'ai testé la victoire, l'échec et Recommencer. |
| Indice sonore de la clé (`IndiceSonore.cs`) et son réaliste du tiroir (script Python)                                                                                                         | Code de base du script et du programme qui crée le son | J'ai remarqué que le son du tiroir n'était pas réaliste. J'ai écouté les sons dans Unity et dans le casque, puis ajouté le son à CREDITS.md.                                                                                                                                                                       |
| Outils dans Unity : raccourcis de test F1 à F4 (`RaccourcisTest.cs`), sons en 3D (`Audio3DOutil.cs`), réglages de Mariama dans la scène principale (`InteractionsOutil.cs`, issues #9 et #11) | Code de base des outils                                | J'ai décidé de passer les sons en 3D et de mettre les réglages de Mariama dans la scène principale. J'ai vérifié les 8 sources sonores en 3D et la vibration des deux manettes.                                                                                                                                    |
| Rapport de test et présentations                                                                                                                                                              | ChatGPT a corrigé mes textes                           | J'ai écrit le rapport et les présentations, fait les tests et les captures, puis relu chaque correction (par exemple, retirer des photos et des sections).                                                                                                                                                         |
| Montage de la vidéo de démo et messages d'organisation                                                                                                                                        | Aide pour le montage et l'écriture                     | J'ai relu et modifié avant d'utiliser.                                                                                                                                                                                                                                                                             |

### Ce que j'ai fait sans l'IA

- L'intégration des parties de chacun dans la scène principale `EscapeRoom_D213` et la résolution des conflits Git : j'ai choisi la version à garder pour chaque conflit et testé le parcours complet après chaque fusion.
- Le README, que j'ai écrit au complet.
- Les tests sur le Meta Quest 3 et dans Unity : j'ai trouvé les problèmes et les solutions.
- Les décisions de l'équipe (écrans fixes, départ à côté de la porte) et l'organisation des réunions.
- Le suivi des issues GitHub, les commits, la version finale et la Release.

---

## Mariama Sere Conde – Interactions

**Outil :** ChatGPT (OpenAI).

### Ce que j'ai fait avec l'IA

- Configurer Unity, le XR Interaction Toolkit et le XR Device Simulator.
- Créer les objets Tiroir, EcranOrdinateur, ClavierCode et PortUSB.
- Mettre en place les interactions du tiroir, de la clé, du port USB et du clavier à code.
- Configurer les Interaction Layers (Cle et USB) ainsi que le retour haptique.
- Comprendre et résoudre les problèmes rencontrés pendant le développement.

### Vérifications personnelles

J'ai réalisé manuellement les configurations et les modifications dans Unity. J'ai ensuite testé les interactions dans ma scène de test : l'ouverture du tiroir, l'insertion de la clé USB, la saisie du code et la progression entre les énigmes.

---

## Mamadou Alimou Sadjo Diallo – Environnement et systèmes

**Outils :** Claude Code (assistant de programmation dans le terminal) et Claude (chat sur claude.ai).

### Ce que j'ai fait avec l'IA

| Quoi (outil)                                                        | Pourquoi l'IA était nécessaire                                                                           | Demandes importantes                                                                                                  | Ce que j'ai vérifié ou modifié moi-même                                                                                                                 |
| ------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Analyse des mesures de D213 (Claude, chat)                          | Mes relevés avaient des incohérences entre les murs, les fenêtres et les gradins.                        | « Analyse mes mesures, mes photos et ma vidéo de la salle et choisis les bonnes valeurs quand elles se contredisent » | J'ai pris toutes les mesures, photos et vidéos moi-même. J'ai comparé chaque choix aux photos et gardé les décisions dans `docs/salle-D213/mesures.md`. |
| Script qui construit la salle (`SalleD213Builder.cs`, Claude Code)  | La salle compte des centaines de pièces : les placer à la main aurait pris des jours.                    | « Construis la salle avec les mesures du document »                                                                   | J'ai vérifié la salle dans Unity à chaque version et demandé les corrections (moniteurs, chaises, tableau, plaque, lampes, moquette, pentes).           |
| Prefab de la salle utilisable dans les autres scènes (Claude Code)  | Les maillages ProBuilder n'étaient pas enregistrés dans le prefab.                                       | « La prefab ne marche pas dans une autre scène, vérifie »                                                             | J'ai testé le prefab dans une autre scène.                                                                                                              |
| Éclairage précalculé (baked) (Claude Code)                          | Le Quest 3 gère mal plusieurs lumières en temps réel ; réglages inconnus (UV2, Light Probes, lightmaps). | « La salle est sombre par endroits, regarde l'éclairage »                                                             | J'ai regardé les captures après chaque précalcul et testé dans `Test_Mamadou`.                                                                          |
| Mise à jour du prefab sans casser la scène principale (Claude Code) | Reconstruire la salle effaçait les ajouts de Yassine (téléportation, clé, lampes).                       | « Mets à jour la salle sans casser ce que Yassine a fait »                                                            | J'ai vérifié que la téléportation et la clé fonctionnaient encore dans `EscapeRoom_D213`.                                                               |
| GameManager (`GameManager.cs`, Claude Code)                         | Code écrit à partir du squelette de l'annexe du Jalon 3.                                                 | « Fais le GameManager du Jalon 3 »                                                                                    | Je l'ai testé en Play : Accueil, énigmes 1 à 3, Victoire, et Échec quand le temps est écoulé.                                                           |
| Sons d'ambiance et de porte (Claude Code)                           | Pas de son libre de droits qui ressemblait à la salle. Un script Python génère les sons.                 | « Ajoute un son d'ambiance de la salle » ; son de porte pour #7                                                       | Je les ai écoutés dans Unity et ajoutés à CREDITS.md.                                                                                                   |
| Revue critique du projet, issues #2 à #13 (Claude Code)             | Trouver les bogues et les points manquants avant la remise.                                              | « Cherche des bogues et des améliorations, critique bien le projet »                                                  | J'ai relu chaque issue avant de la publier et vérifié qu'elle n'existait pas déjà.                                                                      |
| Corrections #3 et #7 (`PorteSortie.cs`, Claude Code)                | La porte devait tourner autour de sa charnière, alors que son pivot était au centre.                     | « Fais mes corrections #3 et #7 »                                                                                     | J'ai testé que la porte s'ouvre à la victoire, du bon côté.                                                                                             |

### Ce que j'ai fait sans l'IA

- Les mesures, photos et vidéo de la salle D213.
- Tous les choix visuels de la salle et la validation de chaque version.
- Les tests en Play (GameManager, porte, prefab).
- L'organisation de mon travail (dossiers, scène `Test_Mamadou`, commits) et la coordination avec l'équipe.

---

## Youssef Fanna – Interface, salle de fin et build

**Outil :** Claude (Anthropic), en assistance directe sur le projet Unity, lors de deux séances (20 et 30 novembre 2026).

### Ce que j'ai fait avec l'IA

- **Interface joueur (20 nov.) :** écran d'accueil avec les consignes et le bouton Commencer (`EcranAccueil.cs`), minuteur (`AffichageMinuteur.cs`) et outil pour générer leurs prefabs (`InterfaceJoueurBuilder.cs`). Premier APK de test.
- **Issue #4 (marches téléportables) :** modification de `SalleD213Builder.cs` et du prefab `Salle_D213` pour remplacer les Mesh Colliders par des Box Colliders et ajouter des Teleportation Areas sur les 8 éléments d'escalier.
- **Issue #5 (son du bouton) :** génération par script d'un clic court (`UI_Clic_Commencer.wav`, 70 ms) relié à l'écran d'accueil.
- **Issue #10 (interface fixée au mur) :** écran d'accueil et minuteur fixés dans le décor (tableau blanc à droite de la porte, écran de projection) et orientation du point de départ ajustée (+25°).
- **Salle de fin :** salle de victoire derrière la porte (`SalleFin.cs`, `SalleFinBuilder.cs`, prefab `SalleFin`) avec tapis rouge, trophée, confettis, temps final et fanfare générée par script (`SalleFin_Fanfare.wav`).

### Demandes importantes

- « Il faut faire les tâches de Youssef » → build Android/OpenXR et création de l'interface joueur.
- « Tu vois de quoi on parle quand on parle de l'écran d'accueil ? » → identification des tickets #4, #5 et #10 et lecture de l'architecture existante (`GameManager`, `Salle_D213`).
- « Je veux une petite salle de fin récompense, parce que la porte s'ouvre sur le vide » → prefab séparé `SalleFin` pour éviter les conflits avec `Salle_D213`.

### Vérifications et modifications faites par moi

- Relecture des scripts (`EcranAccueil.cs`, `AffichageMinuteur.cs`, `SalleFin.cs`, `EcranFin.cs`) pour vérifier leur cohérence avec l'architecture du projet.
- Correction des chemins dans les scripts d'éditeur (`Assets/Prefabs/`, `Assets/Audio/`, `Assets/Materials/SalleFin/`) et réassignation des références manquantes dans l'inspecteur (AudioSource, TextMeshPro, composants du XR Interaction Toolkit).
- Tests du déroulement complet dans Unity avec les touches F1 à F4 : écran d'accueil, minuteur, ouverture de la porte et salle de fin.
