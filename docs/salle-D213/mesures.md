# Salle D213 — mesures retenues

Relevé fait le 26 octobre 2026 par Mamadou Alimou Diallo (app Mesures de l'iPhone, photos et vidéo). Ces valeurs sont celles utilisées par le script `Assets/Scripts/Editor/SalleD213Builder.cs` (menu **Outils > Salle D213**). Les valeurs marquées ≈ sont estimées d'après les photos.

On modélise **toute la salle D213** en une seule grande salle : **D213A** côté tableau et bureau du professeur, **D213B** de l'autre côté, séparées par une cloison accordéon repliée.

## Repère

- (0, 0) = coin entre le mur des portes et le mur du fond, côté D213B.
- **X** le long du mur des portes, vers le mur du tableau (0 → 15,00).
- **Z** vers le mur des fenêtres (0 → 8,30). **Y** vers le haut. 1 unité Unity = 1 m.
- Dans Unity, les enfants de `Salle_D213` sont placés dans ce repère. L'objet racine est décalé de (-8,30 ; 0 ; -3,66) pour que l'origine du monde tombe dans l'allée de D213B.

## Salle

| Mesure | Valeur (m) |
| --- | --- |
| Longueur (X) | 15,00 |
| Largeur (Z) | 8,30 |
| Hauteur sous plafond | 2,69 (2,83 mesuré de loin, non retenu) |
| Bande de plafond abaissée le long du mur des portes | 2,45 de haut, ≈0,60 de large |

## Mur des portes (Z = 0)

| Élément | X début → fin (m) | Hauteur (m) | Remarque |
| --- | --- | --- | --- |
| Porte D213B | ≈7,81 → 8,72 | 2,07 | Poignée ronde, extincteur côté tableau |
| Cloison accordéon (repliée) | axe ≈9,99 | 2,45 | Mauve rosé ; rail au plafond sous un caisson |
| Mur avancé de ≈0,30 m | 13,09 → 15,00 | 2,69 | Entoure la porte D213A |
| Porte D213A (sortie du jeu) | 13,72 → 14,63 | 2,07 | 0,37 m du mur du tableau ; poignée à levier ; avis jaune, thermostat, interrupteur, poubelle de 0,81 m |

Les deux portes sont à 5,00 m l'une de l'autre, bord à bord. Elles ouvrent vers le couloir.

## Mur des fenêtres (Z = 8,30)

**12 fenêtres** de 0,98 × 1,59 m, allège à ≈0,90 m, trumeaux de ≈0,26 m, ≈0,20 m aux deux bouts. Début de la fenêtre n (n = 1 à 12) : X = 0,20 + (n − 1) × 1,24.

Stores vénitiens bordeaux (relevés sur les 2 fenêtres du fond), rebord en bois brun, calorifère blanc de ≈0,45 m sous chaque fenêtre.

## Mur du tableau (X = 15,00)

| Élément | Z début → fin (m) | Bas → haut (m) | Remarque |
| --- | --- | --- | --- |
| Tableau blanc | ≈1,55 → 4,45 (2,90 de long) | ≈0,87 → 2,05 (1,18 de haut) | Collé à l’écran, bas aligné sur celui de l’écran (photo) ; plaque « Nourriture et breuvages sont interdits » au-dessus, côté écran ; distributeur noir côté portes |
| Écran de projection (déroulé) | ≈4,50 → 6,33 | ≈0,87 → 2,57 | Boîtier au plafond ; peut afficher consignes et minuteur |
| Armoire serveur | ≈7,50 → 8,10 (X 14,10 → 14,90) | 0 → 1,90 | Sombre, perforée, avec un tabouret haut |

## Mobilier

| Objet | X (m) | Z (m) | Hauteur (m) | Remarque |
| --- | --- | --- | --- | --- |
| Bureau du professeur | ≈13,10 → 13,86 | ≈6,60 → 7,88 | 0,83 | 1,28 × ≈0,76 ; niche UC 0,29 × 0,50 ; pas de tiroir |
| Ordinateur du professeur | ≈13,30 → 13,50 | ≈7,00 → 7,55 | sur le bureau | Écran Dell, boîtier HP |
| Table de 3 postes (×7) | rangée | 0,00 → 3,05 | 0,76 | Côté portes |
| Table de 4 postes (×7) | rangée | 4,17 → 8,20 | 0,76 | Côté fenêtres (4,03 m) |

**7 rangées** de 0,76 m de profondeur, élèves face au tableau. Bord côté fond de chaque rangée : X = 0,94 · 2,44 · 3,94 · 5,44 · 6,94 (D213B) et 10,60 · 12,10 (D213A). Allée centrale de ≈1,12 m avec une goulotte de sol de 0,06 m (Z ≈3,63).

**Gradins (estimés d'après les photos, non mesurés).** D213A et la zone de la porte de D213B sont à plat. Les 5 rangées de D213B sont sur 4 marches d'≈0,15 m qui montent vers le mur du fond, avec un nez de marche en bois clair. Bord de chaque marche : X = 7,80 (1re marche, rangée 6,94) · 6,28 (rangée 5,44) · 4,78 (rangée 3,94) · 3,28 (rangées 2,44 et 0,94). Le fond est donc ≈0,60 m plus haut que le devant. Les marches s'arrêtent à ≈0,12 m du mur des fenêtres, là où sont les calorifères.

Couleurs : murs beige crème, moquette brun-gris mouchetée, tables en chêne clair à pieds crème, chaises bordeaux, portes en bois clair, plafond en dalles blanches (≈0,60 × 1,20) avec luminaires fluorescents. Deux projecteurs au plafond, un par partie.

## Choix faits sur les mesures incohérentes

| Point | Conflit | Choix |
| --- | --- | --- |
| Nombre de fenêtres | 12 comptées, mais 12 × 0,98 + 11 × 0,42 = 16,38 m > 15,00 m | **12 fenêtres de 0,98 m** (compte vérifié sur les photos, largeur mesurée) ; trumeaux ramenés à ≈0,26 m. Le 0,42 a sans doute été pris sur un pilier plus large |
| Hauteur sous plafond | 2,69 contre 2,83 | 2,69 m |
| Tableau blanc | Bas à 0,65 m et ≈2,44 m de long, mais sur la photo son bas est aligné sur celui de l’écran | Bas à ≈0,87 m, 2,90 m de long, collé à l’écran |
| Hauteur des portes | 2,07 contre 1,55 (lecture incomplète) | 2,07 m pour les deux portes |
| Équipements des portes | Le relevé HTML avait inversé les deux portes | Corrigé d'après les photos (voir tableau du mur des portes) |
| Position de la cloison | Non mesurée | ≈9,99 m : entre les deux portes, après l'extincteur, sur un trumeau |
| Nombre de rangées | 6 (relevé) contre 7 (photos) | 7 ; avec 6, une rangée gênerait la porte D213B ou la cloison |

## À vérifier sur place

Distance mur du tableau → cloison, nombre de rangées, largeur exacte des portes et des trumeaux, hauteur des tables des étudiants.

## Fichiers

- `releve-salle-D213.html` : relevé dessiné (plan, élévations, tableau des cotes).
- `photos/` : 48 photos de la salle.
- `captures-mesures/` : 21 captures de l'app Mesures.
- `visite-salle.mp4` : vidéo de 54 s de toute la salle (Git LFS).
