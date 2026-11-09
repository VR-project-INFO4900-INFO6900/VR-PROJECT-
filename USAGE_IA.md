# Usage de l'IA

Une ligne par usage de l'IA dans le projet : l'outil, l'objectif, le prompt (résumé) et comment le résultat a été vérifié.

| Date | Qui | Outil | Objectif | Prompt (résumé) | Vérification |
| --- | --- | --- | --- | --- | --- |
| 2026-10-25 | Mamadou | Claude Code | Installer Unity 6000.6.5f1 et cloner le dépôt | « Installe Unity, l'installation bloque » ; « vérifie si tout est bon » | Logs de Unity Hub lus, projet ouvert sans erreur de compilation |
| 2026-10-26 | Mamadou | Claude (chat claude.ai) | Analyser les mesures, les photos et la vidéo de la salle D213 | « Regarde tout de fond en comble et fais les bons choix pour les mesures incohérentes » | Choix revus avec Claude Code et comparés aux photos ; incohérences et choix notés dans `docs/salle-D213/mesures.md` |
| 2026-10-26 | Mamadou | Claude Code | Générer la salle D213 en ProBuilder (`Assets/Scripts/Editor/SalleD213Builder.cs`) et écrire `mesures.md` | « Construis la salle avec les mesures du document » ; corrections demandées sur captures (écrans, tableau, plafond, gradins, moquette) | Salle regardée dans Unity à chaque version (vue de dessus, depuis la porte) et comparée aux photos ; prefab vérifié dans une autre scène |
| 2026-11-05 | Mamadou | Claude Code | Écrire `Assets/Scripts/GameManager.cs` à partir du squelette de l'annexe du Jalon 3 | « Fais le GameManager du Jalon 3 » | Compilation sans erreur ; test automatique des états (Accueil, Enigme1 à 3, Victoire, énigmes dans le désordre ignorées) ; test en Play dans `Test_Mamadou` |
| 2026-11-09 | Mamadou | Claude Code | Éclairage précalculé de la salle, emplacements des énigmes, aide binaire au tableau, son d'ambiance (Jalon 3, tâches 2 à 5) | « La salle est sombre par endroits, regarde l'éclairage » ; « fais mes tâches du Jalon 3 » | Captures de la salle après précalcul ; prefab mis à jour sans reconstruction pour garder la téléportation et la clé ajoutées par Yassine ; test dans `Test_Mamadou` |
