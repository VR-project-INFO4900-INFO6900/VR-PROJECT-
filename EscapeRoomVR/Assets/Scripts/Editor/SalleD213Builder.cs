using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

// Construit le greybox de la salle D213 (D213A + D213B) avec ProBuilder.
// Menu : Outils > Salle D213 > Construire dans la scène ouverte.
//
// Repère des mesures (voir docs/salle-D213/mesures.md) :
//   (0, 0) = coin mur des portes / mur du fond, côté D213B.
//   X le long du mur des portes, vers le mur du tableau (0 -> 15,00).
//   Z vers le mur des fenêtres (0 -> 8,30). Y vers le haut. 1 unité = 1 m.
// Tous les objets enfants sont placés dans ce repère local ; seul l'objet
// racine est décalé pour que l'origine du monde tombe dans l'allée centrale.
public static class SalleD213Builder
{
    // --- Salle ---
    const float Longueur = 15.00f;
    const float Largeur = 8.30f;
    const float Hauteur = 2.69f;
    const float EpMur = 0.20f;
    const float EpDalle = 0.10f;

    // --- Portes (hauteur 2,07) ---
    const float HautPorte = 2.07f;
    const float PorteA_X0 = 13.72f, PorteA_X1 = 14.63f;   // D213A, sortie (près du tableau)
    const float PorteB_X0 = 7.81f, PorteB_X1 = 8.72f;     // D213B
    const float MurAvance_X0 = 13.09f, MurAvance_Z = 0.30f; // mur avancé autour de la porte A

    // --- Fenêtres : 12 fenêtres de 0,98, trumeaux de 0,26, 0,20 aux extrémités ---
    const int NbFenetres = 12;
    const float LargFenetre = 0.98f, Trumeau = 0.26f, DebutFenetres = 0.20f;
    const float Allege = 0.90f, HautFenetre = 1.59f;

    // --- Mur du tableau : tableau blanc collé à l'écran, bas des deux alignés ---
    const float Tableau_Z0 = 1.55f, Tableau_Z1 = 4.45f, Tableau_Bas = 0.87f, Tableau_Haut = 2.05f;
    const float Ecran_Z0 = 4.50f, Ecran_Z1 = 6.33f, Ecran_Bas = 0.87f, Ecran_Haut = 2.57f;

    // --- Cloison accordéon (repliée contre le mur des portes) ---
    const float CloisonX = 9.99f;

    // --- Rangées de tables : bord côté fond de chaque rangée (X) ---
    static readonly float[] RangeesX = { 0.94f, 2.44f, 3.94f, 5.44f, 6.94f, 10.60f, 12.10f };
    const float ProfTable = 0.76f, HautTable = 0.76f;
    const float Table3_Z0 = 0.00f, Table3_Z1 = 3.05f;      // 3 postes, côté portes
    const float Table4_Z0 = 4.17f, Table4_Z1 = 8.20f;      // 4 postes, côté fenêtres

    // --- Gradins de D213B : 4 marches qui montent vers le fond (estimées d'après les photos) ---
    // La marche k couvre X de 0 jusqu'à BordsMarches[k-1], juste devant les tables de sa rangée.
    const float HautMarche = 0.15f;
    static readonly float[] BordsMarches = { 7.80f, 6.28f, 4.78f, 3.28f };
    const float Gradins_Z1 = Largeur - 0.12f; // les calorifères restent au niveau du sol

    // --- Plafond : luminaires fluorescents et diffuseurs d'air ---
    static readonly float[] LampesX = { 1.5f, 4.0f, 6.5f, 8.6f, 11.5f, 14.0f };
    static readonly float[] LampesZ = { 2.0f, 4.6f, 6.9f };
    static readonly Vector2[] Diffuseurs = { V2(2.7f, 3.4f), V2(5.3f, 5.8f), V2(7.6f, 3.4f), V2(11.0f, 3.4f), V2(13.0f, 6.0f) };
    static readonly Vector2[] Grilles = { V2(3.2f, 7.6f), V2(12.0f, 1.3f) };

    const string DossierMateriaux = "Assets/Materials/Salle_D213";
    const string CheminPrefab = "Assets/Prefabs/Salle_D213.prefab";
    const string CheminMaillages = "Assets/Models/Salle_D213_Maillages.asset";

    static readonly Dictionary<string, Material> s_Materiaux = new Dictionary<string, Material>();

    [MenuItem("Outils/Salle D213/Construire dans la scène ouverte")]
    public static void Construire()
    {
        var existant = GameObject.Find("Salle_D213");
        if (existant != null)
        {
            if (!EditorUtility.DisplayDialog("Salle D213",
                    "Une Salle_D213 existe déjà dans la scène. La remplacer ?\n\n" +
                    "Attention : reconstruire donne de nouveaux identifiants à tous les objets. Ce qui a été " +
                    "ajouté à la salle dans d'autres scènes (zone de téléportation, objets rangés dedans) sera perdu. " +
                    "Pour un petit changement, utiliser plutôt « Mettre à jour le prefab (sans reconstruire) ».",
                    "Remplacer", "Annuler"))
                return;
            Undo.DestroyObjectImmediate(existant);
        }

        PreparerMateriaux();
        MasquerObjetsDuModeleVR();

        var racine = new GameObject("Salle_D213");
        Undo.RegisterCreatedObjectUndo(racine, "Construire Salle D213");
        // L'origine du monde tombe dans l'allée de D213B, entre la porte B et les tables.
        racine.transform.position = new Vector3(-8.30f, 0f, -3.66f);

        ConstruireStructure(Enfant(racine, "Structure"));
        ConstruireFenetres(Enfant(racine, "Fenetres"));
        ConstruirePlafond(Enfant(racine, "Plafond_Equipements"));
        ConstruireMurTableau(Enfant(racine, "Mur_Tableau_Equipements"));
        ConstruireMobilier(Enfant(racine, "Mobilier"));
        ConstruireElectricite(Enfant(racine, "Prises_Cables"));
        ConstruireInteractifs(Enfant(racine, "Interactifs"));
        AppliquerAmeliorations(racine);

        Selection.activeGameObject = racine;
        VueDeDessus();
        Debug.Log("Salle D213 construite : " + racine.GetComponentsInChildren<MeshRenderer>().Length +
                  " objets. Pour le prefab : Outils > Salle D213 > Enregistrer en prefab.");
    }

    [MenuItem("Outils/Salle D213/Enregistrer en prefab")]
    public static void EnregistrerPrefab()
    {
        var racine = GameObject.Find("Salle_D213");
        if (racine == null)
        {
            EditorUtility.DisplayDialog("Salle D213", "Aucune Salle_D213 dans la scène. Construis-la d'abord.", "OK");
            return;
        }
        if (PrefabUtility.IsPartOfPrefabInstance(racine))
            PrefabUtility.UnpackPrefabInstance(racine, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        int nbFormes = FigerMaillages(racine);
        PrefabUtility.SaveAsPrefabAssetAndConnect(racine, CheminPrefab, InteractionMode.UserAction);
        Debug.Log("Prefab enregistré : " + CheminPrefab + " (" + nbFormes + " formes dans " + CheminMaillages + ").");
    }

    // ProBuilder garde ses maillages dans la scène : un prefab glissé dans une autre scène
    // ou dans un build arriverait sans formes. On copie donc chaque maillage dans un fichier
    // (une seule copie par taille de boîte) et on retire le composant ProBuilder.
    // Pour modifier la salle, on la reconstruit avec le menu, puis on réenregistre le prefab.
    static int FigerMaillages(GameObject racine)
    {
        AssetDatabase.DeleteAsset(CheminMaillages);
        AssetDatabase.CreateAsset(new Mesh { name = "Salle_D213_Maillages" }, CheminMaillages);

        var parTaille = new Dictionary<string, Mesh>();
        foreach (var pb in racine.GetComponentsInChildren<ProBuilderMesh>(true))
        {
            var filtre = pb.GetComponent<MeshFilter>();
            var collider = pb.GetComponent<MeshCollider>();
            Vector3 t = filtre.sharedMesh.bounds.size;
            string cle = t.x.ToString("F3") + "x" + t.y.ToString("F3") + "x" + t.z.ToString("F3");
            if (!parTaille.TryGetValue(cle, out var maillage))
            {
                maillage = Object.Instantiate(filtre.sharedMesh);
                maillage.name = "Boite_" + cle;
                Unwrapping.GenerateSecondaryUVSet(maillage);
                AssetDatabase.AddObjectToAsset(maillage, CheminMaillages);
                parTaille[cle] = maillage;
            }
            Object.DestroyImmediate(pb);
            filtre.sharedMesh = maillage;
            if (collider != null)
                collider.sharedMesh = maillage;
        }
        AssetDatabase.SaveAssets();
        return parTaille.Count;
    }

    // Objets de démonstration du modèle VR qui encombrent la salle. On les désactive
    // seulement dans les scènes de test (Test_...), sans les supprimer.
    static readonly string[] ObjetsDuModele = { "Environment", "Interactables", "UI", "Teleport Area Setup" };

    [MenuItem("Outils/Salle D213/Masquer les objets du modèle VR")]
    public static void MasquerObjetsDuModeleVR()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (!scene.name.StartsWith("Test_"))
            return;
        foreach (var racine in scene.GetRootGameObjects())
        {
            if (System.Array.IndexOf(ObjetsDuModele, racine.name) < 0 || !racine.activeSelf)
                continue;
            Undo.RecordObject(racine, "Masquer les objets du modèle VR");
            racine.SetActive(false);
            Debug.Log("Désactivé dans " + scene.name + " : " + racine.name);
        }
    }

    [MenuItem("Outils/Salle D213/Afficher ou cacher le plafond")]
    public static void BasculerPlafond()
    {
        var racine = GameObject.Find("Salle_D213");
        if (racine == null) return;
        foreach (var chemin in new[] { "Structure/Plafond", "Structure/Plafond_Abaisse", "Structure/Cloison_Rail_Caisson", "Plafond_Equipements" })
        {
            var t = racine.transform.Find(chemin);
            if (t == null) continue;
            Undo.RecordObject(t.gameObject, "Plafond");
            t.gameObject.SetActive(!t.gameObject.activeSelf);
        }
    }

    [MenuItem("Outils/Salle D213/Vue de dessus")]
    public static void VueDeDessus()
    {
        var racine = GameObject.Find("Salle_D213");
        var vue = SceneView.lastActiveSceneView;
        if (racine == null || vue == null) return;
        Vector3 centre = racine.transform.TransformPoint(new Vector3(Longueur / 2, 0, Largeur / 2));
        vue.LookAt(centre, Quaternion.Euler(90, 0, 0), 9f, true);
    }

    [MenuItem("Outils/Salle D213/Vue depuis la porte de sortie")]
    public static void VueDepuisLaPorte()
    {
        var racine = GameObject.Find("Salle_D213");
        var vue = SceneView.lastActiveSceneView;
        if (racine == null || vue == null) return;
        // Debout dans l'entrée de D213A, à hauteur des yeux, regard vers le fond de la salle.
        Vector3 oeil = racine.transform.TransformPoint(new Vector3(14.2f, 1.6f, 0.9f));
        Quaternion regard = Quaternion.LookRotation(racine.transform.TransformDirection(new Vector3(-1f, -0.15f, 0.55f)));
        vue.LookAt(oeil, regard, 0.01f, false);
    }

    static void ConstruireStructure(GameObject p)
    {
        Boite(p, "Sol", V(-EpMur, -EpDalle, -EpMur), V(Longueur + EpMur, 0, Largeur + EpMur), "Sol");
        Boite(p, "Plafond", V(-EpMur, Hauteur, -EpMur), V(Longueur + EpMur, Hauteur + EpDalle, Largeur + EpMur), "Plafond");
        // Gradins : chaque marche est posée sur la précédente, avec un nez de marche en bois.
        for (int k = 1; k <= BordsMarches.Length; k++)
        {
            float bord = BordsMarches[k - 1];
            Boite(p, "Gradin_" + k, V(0, (k - 1) * HautMarche, 0), V(bord, k * HautMarche, Gradins_Z1), "Sol");
            Boite(p, "Nez_Marche_" + k, V(bord - 0.05f, k * HautMarche, 0), V(bord, k * HautMarche + 0.012f, Gradins_Z1), "Bois_Nez", collider: false);
        }
        // Bande de plafond abaissée (2,45 m) le long du mur des portes.
        Boite(p, "Plafond_Abaisse", V(0, 2.45f, 0), V(Longueur, Hauteur, 0.60f), "Plafond");

        Boite(p, "Mur_Fond", V(-EpMur, 0, -EpMur), V(0, Hauteur, Largeur + EpMur), "Mur");
        Boite(p, "Mur_Tableau", V(Longueur, 0, -EpMur), V(Longueur + EpMur, Hauteur, Largeur + EpMur), "Mur");

        // Mur des portes (Z = 0), coupé par la porte B et par le mur avancé de la porte A.
        Boite(p, "Mur_Portes_1", V(0, 0, -EpMur), V(PorteB_X0, Hauteur, 0), "Mur");
        Boite(p, "Mur_Portes_Linteau_B", V(PorteB_X0, HautPorte, -EpMur), V(PorteB_X1, Hauteur, 0), "Mur");
        Boite(p, "Mur_Portes_2", V(PorteB_X1, 0, -EpMur), V(MurAvance_X0, Hauteur, 0), "Mur");
        Boite(p, "Mur_Avance_1", V(MurAvance_X0, 0, -EpMur), V(PorteA_X0, Hauteur, MurAvance_Z), "Mur");
        Boite(p, "Mur_Avance_Linteau_A", V(PorteA_X0, HautPorte, -EpMur), V(PorteA_X1, Hauteur, MurAvance_Z), "Mur");
        Boite(p, "Mur_Avance_2", V(PorteA_X1, 0, -EpMur), V(Longueur, Hauteur, MurAvance_Z), "Mur");

        // Mur des fenêtres (Z = 8,30) : allège, bandeau haut et trumeaux.
        float hautVitre = Allege + HautFenetre;
        Boite(p, "Mur_Fenetres_Allege", V(0, 0, Largeur), V(Longueur, Allege, Largeur + EpMur), "Mur");
        Boite(p, "Mur_Fenetres_Haut", V(0, hautVitre, Largeur), V(Longueur, Hauteur, Largeur + EpMur), "Mur");
        float x = 0f;
        for (int i = 0; i <= NbFenetres; i++)
        {
            float fin = i < NbFenetres ? DebutFenetre(i) : Longueur;
            Boite(p, "Trumeau_" + i, V(x, Allege, Largeur), V(fin, hautVitre, Largeur + EpMur), "Mur");
            x = fin + LargFenetre;
        }

        // Plinthes brunes le long des murs.
        Boite(p, "Plinthe_Fond", V(0, 0, 0), V(0.01f, 0.10f, Largeur), "Bois_Fonce", collider: false);
        Boite(p, "Plinthe_Tableau", V(Longueur - 0.01f, 0, MurAvance_Z), V(Longueur, 0.10f, Largeur), "Bois_Fonce", collider: false);
        Boite(p, "Plinthe_Fenetres", V(0, 0, Largeur - 0.01f), V(Longueur, 0.10f, Largeur), "Bois_Fonce", collider: false);

        // Cloison accordéon repliée contre le mur des portes (côté D213B) + caisson du rail au plafond.
        Boite(p, "Cloison_Repliee", V(CloisonX - 0.40f, 0, 0), V(CloisonX, 2.45f, 0.60f), "Cloison");
        Boite(p, "Cloison_Rail_Caisson", V(CloisonX - 0.15f, 2.55f, 0.60f), V(CloisonX + 0.15f, Hauteur, Largeur), "Plafond");
    }

    static void ConstruireFenetres(GameObject p)
    {
        float hautVitre = Allege + HautFenetre;
        for (int i = 0; i < NbFenetres; i++)
        {
            float x0 = DebutFenetre(i), x1 = x0 + LargFenetre;
            var f = Enfant(p, "Fenetre_" + (i + 1));
            Boite(f, "Vitre", V(x0, Allege, Largeur + 0.10f), V(x1, hautVitre, Largeur + 0.12f), "Vitre");
            // Les 2 fenêtres du fond ont les stores relevés ; les autres sont baissés.
            if (i < 2)
                Boite(f, "Store_Releve", V(x0, hautVitre - 0.15f, Largeur + 0.06f), V(x1, hautVitre, Largeur + 0.09f), "Store", collider: false);
            else
                Boite(f, "Store", V(x0, Allege + 0.05f, Largeur + 0.06f), V(x1, hautVitre, Largeur + 0.08f), "Store", collider: false);
            Boite(f, "Rebord", V(x0 - 0.02f, Allege - 0.03f, Largeur - 0.08f), V(x1 + 0.02f, Allege, Largeur), "Bois_Fonce");
            Boite(f, "Calorifere", V(x0, 0.10f, Largeur - 0.10f), V(x1, 0.55f, Largeur), "Calorifere");
        }
    }

    static void ConstruirePlafond(GameObject p)
    {
        float y = Hauteur - 0.01f;
        foreach (float x in LampesX)
            foreach (float z in LampesZ)
                Boite(p, "Luminaire", V(x - 0.60f, y, z - 0.15f), V(x + 0.60f, Hauteur, z + 0.15f), "Lampe", collider: false);
        foreach (var d in Diffuseurs)
        {
            Boite(p, "Diffuseur_Air", V(d.x - 0.30f, y, d.y - 0.30f), V(d.x + 0.30f, Hauteur, d.y + 0.30f), "Grille", collider: false);
            Boite(p, "Diffuseur_Centre", V(d.x - 0.18f, y - 0.01f, d.y - 0.18f), V(d.x + 0.18f, y, d.y + 0.18f), "Sombre", collider: false);
        }
        foreach (var g in Grilles)
            Boite(p, "Grille_Reprise", V(g.x - 0.60f, y, g.y - 0.08f), V(g.x + 0.60f, Hauteur, g.y + 0.08f), "Sombre", collider: false);

        Boite(p, "Projecteur_D213A", V(12.32f, 2.40f, 5.25f), V(12.68f, 2.55f, 5.55f), "Sombre", collider: false);
        Boite(p, "Projecteur_D213A_Support", V(12.48f, 2.55f, 5.38f), V(12.52f, Hauteur, 5.42f), "Sombre", collider: false);
        Boite(p, "Projecteur_D213B", V(6.82f, 2.40f, 5.25f), V(7.18f, 2.55f, 5.55f), "Sombre", collider: false);
        Boite(p, "Projecteur_D213B_Support", V(6.98f, 2.55f, 5.38f), V(7.02f, Hauteur, 5.42f), "Sombre", collider: false);
    }

    static void ConstruireMurTableau(GameObject p)
    {
        Boite(p, "Tableau_Blanc", V(Longueur - 0.02f, Tableau_Bas, Tableau_Z0), V(Longueur, Tableau_Haut, Tableau_Z1), "Tableau");
        Boite(p, "Tableau_Cadre_Bas", V(Longueur - 0.06f, Tableau_Bas - 0.03f, Tableau_Z0), V(Longueur, Tableau_Bas, Tableau_Z1), "Chrome");
        Boite(p, "Tableau_Cadre_Haut", V(Longueur - 0.03f, Tableau_Haut, Tableau_Z0), V(Longueur, Tableau_Haut + 0.03f, Tableau_Z1), "Chrome");

        // Plaque « Nourriture et breuvages sont interdits » au-dessus du tableau, côté écran.
        var plaque = Boite(p, "Plaque_Interdit", V(Longueur - 0.015f, 2.12f, 3.55f), V(Longueur, 2.26f, 4.35f), "Plaque", collider: false);
        Texte(plaque.transform, "NOURRITURE ET BREUVAGES\nSONT INTERDITS", 0.75f, 0.12f);

        Boite(p, "Ecran_Projection", V(Longueur - 0.12f, Ecran_Bas, Ecran_Z0), V(Longueur - 0.10f, Ecran_Haut, Ecran_Z1), "Ecran");
        Boite(p, "Ecran_Barre_Bas", V(Longueur - 0.13f, Ecran_Bas - 0.03f, Ecran_Z0), V(Longueur - 0.09f, Ecran_Bas, Ecran_Z1), "Sombre", collider: false);
        Boite(p, "Ecran_Boitier", V(Longueur - 0.18f, Ecran_Haut, Ecran_Z0 - 0.05f), V(Longueur - 0.06f, Hauteur, Ecran_Z1 + 0.05f), "Plafond", collider: false);

        Boite(p, "Distributeur", V(Longueur - 0.12f, 1.05f, 1.20f), V(Longueur, 1.35f, 1.42f), "Sombre");
        Boite(p, "Affiche_Heures", V(Longueur - 0.005f, 1.45f, 1.05f), V(Longueur, 1.75f, 1.30f), "Papier", collider: false);
    }

    static void ConstruireMobilier(GameObject p)
    {
        var prof = Enfant(p, "Bureau_Prof");
        Table(prof, 13.10f, 13.86f, 6.60f, 7.88f, 0.83f);
        Boite(prof, "Niche_UC", V(13.12f, 0.02f, 7.30f), V(13.84f, 0.52f, 7.59f), "Pied");
        // Le professeur est assis côté tableau et regarde les élèves.
        Ecran(prof, 13.22f, 0.83f, 7.10f, false);
        Boite(prof, "Clavier", V(13.50f, 0.83f, 6.88f), V(13.65f, 0.85f, 7.32f), "Sombre", collider: false);
        Boite(prof, "Haut_Parleur_1", V(13.18f, 0.83f, 6.70f), V(13.26f, 0.98f, 6.78f), "Sombre", collider: false);
        Boite(prof, "Haut_Parleur_2", V(13.18f, 0.83f, 7.42f), V(13.26f, 0.98f, 7.50f), "Sombre", collider: false);
        Boite(prof, "Cable_Prof", V(13.14f, 0, 7.20f), V(13.16f, 0.83f, 7.22f), "Sombre", collider: false);

        Boite(p, "Armoire_Serveur", V(14.10f, 0, 7.50f), V(14.90f, 1.90f, 8.10f), "Sombre");
        Boite(p, "Tabouret_Assise", V(13.80f, 0.70f, 7.95f), V(14.05f, 0.73f, 8.20f), "Bois_Fonce");
        Boite(p, "Tabouret_Pied", V(13.91f, 0, 8.06f), V(13.94f, 0.70f, 8.09f), "Chrome", collider: false);
        Boite(p, "Poubelle_D213A", V(13.25f, 0, MurAvance_Z), V(13.62f, 0.81f, MurAvance_Z + 0.28f), "Gris_Clair");

        var tables = Enfant(p, "Tables_Etudiants");
        for (int r = 0; r < RangeesX.Length; r++)
        {
            float x0 = RangeesX[r], x1 = x0 + ProfTable;
            var rangee = Enfant(tables, "Rangee_" + (r + 1) + (x0 > CloisonX ? "_D213A" : "_D213B"));
            // Toute la rangée (tables, chaises, postes) est posée sur sa marche.
            rangee.transform.localPosition = new Vector3(0, Niveau(x0), 0);
            Table(Enfant(rangee, "Table_3_postes"), x0, x1, Table3_Z0, Table3_Z1, HautTable);
            Table(Enfant(rangee, "Table_4_postes"), x0, x1, Table4_Z0, Table4_Z1, HautTable);
            Postes(Enfant(rangee, "Postes"), x0, x1, Table3_Z0, Table3_Z1, 3, "P");
            Postes(Enfant(rangee, "Postes"), x0, x1, Table4_Z0, Table4_Z1, 4, "F");
        }
    }

    // Un poste par place : chaise côté fond, écran, clavier, souris et UC sur la table, câble vers le sol.
    static void Postes(GameObject p, float x0, float x1, float z0, float z1, int postes, string cote)
    {
        float pas = (z1 - z0) / postes;
        for (int i = 0; i < postes; i++)
        {
            float z = z0 + pas * (i + 0.5f);
            var poste = Enfant(p, "Poste_" + cote + (i + 1));
            Chaise(poste, x0 - 0.40f, z);
            Ecran(poste, x1 - 0.14f, HautTable, z, true);
            Boite(poste, "Clavier", V(x0 + 0.15f, HautTable, z - 0.22f), V(x0 + 0.30f, HautTable + 0.02f, z + 0.22f), "Sombre", collider: false);
            Boite(poste, "Souris", V(x0 + 0.18f, HautTable, z + 0.28f), V(x0 + 0.28f, HautTable + 0.03f, z + 0.34f), "Sombre", collider: false);
            Boite(poste, "UC", V(x1 - 0.36f, HautTable, z + 0.30f), V(x1 - 0.06f, HautTable + 0.34f, z + 0.46f), "Sombre");
            Boite(poste, "Cable", V(x1 - 0.06f, 0, z + 0.05f), V(x1 - 0.04f, HautTable, z + 0.07f), "Sombre", collider: false);
        }
    }

    // Moniteur sur pied. versMoinsX = l'écran regarde vers le fond (vers l'élève assis côté fond).
    static void Ecran(GameObject p, float x, float yTable, float z, bool versMoinsX)
    {
        float dos = versMoinsX ? 0.02f : -0.02f;
        Boite(p, "Ecran_Pied", V(x - 0.09f, yTable, z - 0.10f), V(x + 0.09f, yTable + 0.01f, z + 0.10f), "Sombre", collider: false);
        Boite(p, "Ecran_Cou", V(x + dos - 0.015f, yTable + 0.01f, z - 0.03f), V(x + dos + 0.015f, yTable + 0.14f, z + 0.03f), "Sombre", collider: false);
        Boite(p, "Ecran", V(x - 0.015f, yTable + 0.12f, z - 0.26f), V(x + 0.015f, yTable + 0.45f, z + 0.26f), "Moniteur");
    }

    static void Chaise(GameObject p, float x, float z)
    {
        var chaise = Enfant(p, "Chaise");
        Boite(chaise, "Assise", V(x - 0.21f, 0.43f, z - 0.21f), V(x + 0.21f, 0.47f, z + 0.21f), "Chaise");
        Boite(chaise, "Dossier", V(x - 0.23f, 0.50f, z - 0.20f), V(x - 0.20f, 0.85f, z + 0.20f), "Chaise");
        Boite(chaise, "Pieds_1", V(x - 0.18f, 0, z - 0.18f), V(x + 0.18f, 0.43f, z - 0.16f), "Chrome", collider: false);
        Boite(chaise, "Pieds_2", V(x - 0.18f, 0, z + 0.16f), V(x + 0.18f, 0.43f, z + 0.18f), "Chrome", collider: false);
    }

    static void ConstruireElectricite(GameObject p)
    {
        // Goulotte de sol au milieu de l'allée (un tronçon par marche), avec des boîtes de prises.
        var coupures = new List<float> { 0.20f, 8.87f };
        coupures.AddRange(BordsMarches);
        coupures.Sort();
        for (int i = 0; i + 1 < coupures.Count; i++)
        {
            float x0 = coupures[i], x1 = coupures[i + 1], y = Niveau(x0);
            Boite(p, "Goulotte_Sol", V(x0, y, 3.63f), V(x1 - 0.06f, y + 0.02f, 3.69f), "Gris_Clair", collider: false);
        }
        for (float x = 0.60f; x < 8.6f; x += 1.50f)
            Boite(p, "Boite_Prises", V(x, Niveau(x), 3.58f), V(x + 0.12f, Niveau(x) + 0.05f, 3.74f), "Gris_Clair", collider: false);
        // Prises murales.
        foreach (float z in new[] { 1.5f, 4.0f, 6.5f })
            Boite(p, "Prise_Fond", V(0, Niveau(0) + 0.30f, z), V(0.02f, Niveau(0) + 0.42f, z + 0.07f), "Prise", collider: false);
        foreach (float x in new[] { 2.0f, 5.0f, 11.0f })
            Boite(p, "Prise_Portes", V(x, 0.30f, 0), V(x + 0.07f, 0.42f, 0.02f), "Prise", collider: false);
        // Thermostat et interrupteur à côté de la porte de sortie (côté fond).
        Boite(p, "Thermostat", V(13.40f, 1.45f, MurAvance_Z), V(13.50f, 1.57f, MurAvance_Z + 0.03f), "Prise", collider: false);
        Boite(p, "Interrupteur", V(13.42f, 1.10f, MurAvance_Z), V(13.48f, 1.20f, MurAvance_Z + 0.02f), "Prise", collider: false);
        Boite(p, "Avis_Jaune", V(13.25f, 1.65f, MurAvance_Z), V(13.55f, 1.85f, MurAvance_Z + 0.005f), "Avis", collider: false);
    }

    static void ConstruireInteractifs(GameObject p)
    {
        // Le tiroir et le pavé numérique sont les prefabs de Mariama, posés dans la scène
        // principale (#3 : plus de blocs bleus provisoires ici).
        Boite(p, "Porte_D213A_Sortie", V(PorteA_X0, 0, MurAvance_Z - 0.04f), V(PorteA_X1, HautPorte, MurAvance_Z), "Porte", false);
        Boite(p, "Porte_D213B", V(PorteB_X0, 0, -0.04f), V(PorteB_X1, HautPorte, 0), "Porte", false);
        // UC du professeur couchée sur le bureau : c'est elle qui reçoit la clé USB.
        Boite(p, "UC_Prof", V(13.40f, 0.83f, 7.36f), V(13.75f, 0.93f, 7.69f), "Sombre", false);
    }

    // ---------------------------------------------------------------------------------
    // Jalon 3 : éclairage précalculé, emplacements des énigmes, aide au tableau, son.
    // Tout ce qui suit modifie la salle SANS la reconstruire : les objets existants gardent
    // leurs identifiants, donc les ajouts faits dans la scène principale restent en place.
    // ---------------------------------------------------------------------------------

    const string CheminSon = "Assets/Audio/D213_Ambiance_Neons_Ventilation.wav";
    const string CheminSonPorte = "Assets/Audio/D213_Porte_Ouverture.wav";
    const string CheminReglagesEclairage = "Assets/Scenes/Eclairage_D213.lighting";
    const string SceneTest = "Assets/Scenes/Test_Mamadou.unity";

    [MenuItem("Outils/Salle D213/Mettre à jour le prefab (sans reconstruire)")]
    public static void MettreAJourPrefab()
    {
        PreparerMateriaux();
        AjouterUV2AuxMaillages();
        var racine = PrefabUtility.LoadPrefabContents(CheminPrefab);
        AppliquerAmeliorations(racine);
        PrefabUtility.SaveAsPrefabAsset(racine, CheminPrefab);
        PrefabUtility.UnloadPrefabContents(racine);
        Debug.Log("Prefab Salle_D213 mis à jour sans reconstruction.");
    }

    // Peut être appliqué plusieurs fois : chaque élément est créé s'il manque, sinon réglé.
    static void AppliquerAmeliorations(GameObject racine)
    {
        var t = racine.transform;

        // Emplacements des objets des énigmes (objets vides). Leur axe bleu (Z) indique
        // le côté d'où le joueur utilise l'objet.
        var emplacements = Trouver(Trouver(t, "Interactifs"), "Emplacements");
        Placer(emplacements, "EmplacementTiroir", new Vector3(13.30f, 0f, 6.30f), 90f);    // caisson, devant tourné vers le prof
        Placer(emplacements, "EmplacementUSB", new Vector3(13.75f, 0.88f, 7.52f), 90f);    // face avant de l'UC du prof
        Placer(emplacements, "EmplacementPave", new Vector3(13.62f, 1.24f, MurAvance_Z), 0f); // à côté de la porte de sortie

        // Aide de l'énigme 3 écrite au feutre sur le tableau blanc.
        var tableau = t.Find("Mur_Tableau_Equipements/Tableau_Blanc");
        if (tableau != null)
            Texte(tableau, "128   64   32   16   8   4   2   1", 2.5f, 0.32f,
                new Vector3(0, 0.28f, 0), new Color(0.12f, 0.23f, 0.54f), "Aide_Binaire");

        // #3 : les blocs bleus provisoires faisaient doublon avec le tiroir et le clavier de
        // Mariama. On les supprime, et l'UC du prof (où se branche la clé USB) passe en noir.
        var interactifs = Trouver(t, "Interactifs");
        foreach (var nom in new[] { "Caisson_Tiroir", "Pave_Numerique" })
        {
            var bloc = interactifs.Find(nom);
            if (bloc != null) Object.DestroyImmediate(bloc.gameObject);
        }
        var uc = interactifs.Find("UC_Prof");
        if (uc != null) uc.GetComponent<MeshRenderer>().sharedMaterial = s_Materiaux["Sombre"];

        ReglerPorteSortie(interactifs.Find("Porte_D213A_Sortie"));
        ReglerMarchesTeleportables(Trouver(t, "Structure"));

        ReglerEclairage(Trouver(t, "Eclairage"));
        ReglerSondes(Trouver(t, "Sondes_Lumiere"));
        ReglerSons(Trouver(t, "Sons"));

        foreach (var r in racine.GetComponentsInChildren<MeshRenderer>(true))
            ReglerGI(r);
    }

    // Une lumière précalculée (Baked) par luminaire : elle ne coûte rien sur le casque et
    // fonctionne même si les lumières secondaires sont désactivées dans les réglages URP.
    static void ReglerEclairage(Transform p)
    {
        // Les lumières déjà présentes sont réutilisées (dans l'ordre) au lieu d'être recréées :
        // elles gardent leurs identifiants, donc les réglages faits dans la scène principale restent.
        int n = 0;
        foreach (float x in LampesX)
            foreach (float z in LampesZ)
            {
                var go = n < p.childCount ? p.GetChild(n).gameObject : new GameObject();
                n++;
                go.name = "Lumiere_Luminaire";
                go.transform.SetParent(p, false);
                go.transform.localPosition = new Vector3(x, Hauteur - 0.55f, z);
                var l = Composant<Light>(go);
                l.type = LightType.Point;
                l.range = 6f;
                l.intensity = 0.9f;
                l.color = new Color(1f, 0.97f, 0.92f);
                l.shadows = LightShadows.Soft;
                l.lightmapBakeType = LightmapBakeType.Baked;
            }
        for (int i = p.childCount - 1; i >= n; i--)
            Object.DestroyImmediate(p.GetChild(i).gameObject);
    }

    // Sondes de lumière : elles éclairent les petits objets et les objets qui bougent
    // (clé, mains) avec la lumière précalculée.
    static void ReglerSondes(Transform p)
    {
        var groupe = Composant<LightProbeGroup>(p.gameObject);
        var positions = new List<Vector3>();
        for (float x = 0.5f; x < Longueur; x += 1.4f)
            for (float z = 0.5f; z < Largeur; z += 1.45f)
                foreach (float y in new[] { 0.4f, 1.2f, 2.2f })
                    positions.Add(new Vector3(x, Niveau(x) + y, z));
        groupe.probePositions = positions.ToArray();
    }

    // #4 : on peut se téléporter sur les gradins. Chaque marche et chaque nez de marche reçoit
    // un Box Collider (à la taille du cube) et une Teleportation Area. Le Mesh Collider des
    // marches est retiré : le Box Collider a la même forme et coûte moins cher sur le casque.
    static void ReglerMarchesTeleportables(Transform structure)
    {
        int n = 0;
        for (int k = 1; k <= BordsMarches.Length; k++)
            foreach (var nom in new[] { "Gradin_" + k, "Nez_Marche_" + k })
            {
                var marche = structure.Find(nom);
                if (marche == null) { Debug.LogWarning(nom + " introuvable dans Salle_D213 > Structure."); continue; }
                var go = marche.gameObject;
                var maillage = go.GetComponent<MeshCollider>();
                if (maillage != null) Object.DestroyImmediate(maillage);
                var boite = Composant<BoxCollider>(go);
                var mesh = go.GetComponent<MeshFilter>().sharedMesh;
                boite.center = mesh.bounds.center;
                boite.size = mesh.bounds.size;
                var zone = Composant<TeleportationArea>(go);
                zone.colliders.Clear();
                zone.colliders.Add(boite);
                n++;
            }
        Debug.Log("#4 : " + n + " marches téléportables (Box Collider + Teleportation Area).");
    }

    // #7 : la porte de sortie s'ouvre à la victoire (script PorteSortie) avec un son 3D.
    static void ReglerPorteSortie(Transform porte)
    {
        if (porte == null) { Debug.LogWarning("Porte_D213A_Sortie introuvable dans le prefab."); return; }
        var go = porte.gameObject;
        var a = Composant<AudioSource>(go);
        a.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(CheminSonPorte);
        a.playOnAwake = false;
        a.loop = false;
        a.volume = 0.9f;
        a.spatialBlend = 1f;
        a.rolloffMode = AudioRolloffMode.Logarithmic;
        a.minDistance = 1f;
        a.maxDistance = 20f;
        a.dopplerLevel = 0f;
        Composant<PorteSortie>(go).son = a;
    }

    // Son d'ambiance 3D (néons + ventilation), une source par partie de la salle.
    static void ReglerSons(Transform p)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(CheminSon);
        foreach (var (nom, x) in new[] { ("Ambiance_D213B", 4.5f), ("Ambiance_D213A", 12.5f) })
        {
            var go = Trouver(p, nom).gameObject;
            go.transform.localPosition = new Vector3(x, Hauteur - 0.30f, Largeur / 2);
            var a = Composant<AudioSource>(go);
            a.clip = clip;
            a.loop = true;
            a.playOnAwake = true;
            a.volume = 0.3f;
            a.spatialBlend = 1f;
            a.rolloffMode = AudioRolloffMode.Linear;
            a.minDistance = 3f;
            a.maxDistance = 15f;
        }
    }

    // Grandes surfaces : éclairage précalculé dans les lightmaps.
    // Petits objets (écrans, claviers, chaises...) : éclairés par les sondes, plus léger.
    static void ReglerGI(MeshRenderer r)
    {
        if (r.GetComponent<TextMeshPro>() != null) return;
        var filtre = r.GetComponent<MeshFilter>();
        if (filtre == null || filtre.sharedMesh == null) return;
        Vector3 taille = Vector3.Scale(filtre.sharedMesh.bounds.size, r.transform.lossyScale);
        bool grand = Mathf.Max(taille.x, taille.y, taille.z) >= 0.6f;
        bool statique = GameObjectUtility.GetStaticEditorFlags(r.gameObject) != 0;
        if (!statique) return; // objets interactifs : on n'y touche pas
        var flags = StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic |
                    StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic;
        if (grand) flags |= StaticEditorFlags.ContributeGI;
        GameObjectUtility.SetStaticEditorFlags(r.gameObject, flags);
        r.receiveGI = grand ? ReceiveGI.Lightmaps : ReceiveGI.LightProbes;
    }

    // Deuxième jeu d'UV (UV2) : sans lui, Unity ne sait pas où ranger l'éclairage précalculé.
    static void AjouterUV2AuxMaillages()
    {
        int n = 0;
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(CheminMaillages))
        {
            if (o is Mesh m && m.vertexCount > 0 && (m.uv2 == null || m.uv2.Length == 0))
            {
                Unwrapping.GenerateSecondaryUVSet(m);
                EditorUtility.SetDirty(m);
                n++;
            }
        }
        AssetDatabase.SaveAssets();
        if (n > 0) Debug.Log("UV2 ajoutées à " + n + " maillages.");
    }

    // Réglages du précalcul : rapides, et une seule lightmap de 1024 pour toute la salle.
    static LightingSettings ReglagesEclairage()
    {
        var reglages = AssetDatabase.LoadAssetAtPath<LightingSettings>(CheminReglagesEclairage);
        if (reglages == null)
        {
            reglages = new LightingSettings { name = "Eclairage_D213" };
            AssetDatabase.CreateAsset(reglages, CheminReglagesEclairage);
        }
        reglages.bakedGI = true;
        reglages.realtimeGI = false;
        reglages.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU;
        reglages.lightmapResolution = 12f;
        reglages.lightmapPadding = 2;
        reglages.lightmapMaxSize = 1024;
        reglages.directSampleCount = 32;
        reglages.indirectSampleCount = 256;
        reglages.environmentSampleCount = 128;
        reglages.maxBounces = 2;
        reglages.ao = true;
        reglages.aoMaxDistance = 0.5f;
        reglages.mixedBakeMode = MixedLightingMode.IndirectOnly;
        EditorUtility.SetDirty(reglages);
        AssetDatabase.SaveAssets();
        return reglages;
    }

    [MenuItem("Outils/Salle D213/Précalculer l'éclairage de la scène ouverte")]
    public static void PrecalculerEclairage()
    {
        UnityEditor.Lightmapping.lightingSettings = ReglagesEclairage();
        UnityEditor.Lightmapping.Bake();
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("Éclairage précalculé et scène sauvegardée.");
    }

    // Mode automatique (Unity fermé) : met à jour le prefab, précalcule l'éclairage de
    // Test_Mamadou et enregistre des captures dans le dossier passé après -captures.
    public static void Automatique()
    {
        MettreAJourPrefab();
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene(SceneTest);
        PrecalculerEclairage();

        string dossier = null;
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == "-captures") dossier = args[i + 1];
        if (dossier == null) return;

        var racine = GameObject.Find("Salle_D213").transform;
        Capturer(racine, dossier + "/1_porte_sortie.png", new Vector3(14.2f, 1.6f, 0.9f), new Vector3(-1f, -0.12f, 0.55f));
        Capturer(racine, dossier + "/2_fond_vers_tableau.png", new Vector3(0.6f, 2.2f, 1.0f), new Vector3(1f, -0.2f, 0.45f));
        Capturer(racine, dossier + "/3_tableau.png", new Vector3(11.8f, 1.5f, 3.7f), new Vector3(1f, -0.02f, 0f));
        Capturer(racine, dossier + "/4_allee_vers_fond.png", new Vector3(11.0f, 1.6f, 3.66f), new Vector3(-1f, -0.12f, 0f));
    }

    static void Capturer(Transform racine, string chemin, Vector3 oeil, Vector3 direction)
    {
        var go = new GameObject("Camera_Capture");
        var cam = go.AddComponent<Camera>();
        cam.fieldOfView = 75f;
        cam.nearClipPlane = 0.05f;
        go.transform.position = racine.TransformPoint(oeil);
        go.transform.rotation = Quaternion.LookRotation(racine.TransformDirection(direction));
        var rt = new RenderTexture(1280, 720, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(chemin, tex.EncodeToPNG());
        RenderTexture.active = null;
        cam.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(go);
    }

    // Récupère le composant, ou l'ajoute s'il manque (le ?? de C# ne marche pas avec les composants Unity).
    static T Composant<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    static Transform Trouver(Transform parent, string nom)
    {
        var t = parent.Find(nom);
        if (t != null) return t;
        var go = new GameObject(nom);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    static void Placer(Transform parent, string nom, Vector3 position, float rotationY)
    {
        var t = Trouver(parent, nom);
        t.localPosition = position;
        t.localRotation = Quaternion.Euler(0, rotationY, 0);
    }

    // Table : plateau de 4 cm et deux pieds pleins aux extrémités.
    static void Table(GameObject p, float x0, float x1, float z0, float z1, float h)
    {
        Boite(p, "Plateau", V(x0, h - 0.04f, z0), V(x1, h, z1), "Bois");
        Boite(p, "Pied_1", V(x0 + 0.05f, 0, z0 + 0.03f), V(x1 - 0.05f, h - 0.04f, z0 + 0.08f), "Pied");
        Boite(p, "Pied_2", V(x0 + 0.05f, 0, z1 - 0.08f), V(x1 - 0.05f, h - 0.04f, z1 - 0.03f), "Pied");
    }

    static float DebutFenetre(int i) => DebutFenetres + i * (LargFenetre + Trumeau);

    // Hauteur du sol (gradins compris) à la position X.
    static float Niveau(float x)
    {
        int marches = 0;
        foreach (float bord in BordsMarches)
            if (x < bord) marches++;
        return marches * HautMarche;
    }

    // Crée un cube ProBuilder entre deux coins, dans le repère local du parent.
    // Les petits objets n'ont pas de collider, pour alléger la scène.
    static GameObject Boite(GameObject parent, string nom, Vector3 min, Vector3 max, string materiau,
        bool estStatique = true, bool collider = true)
    {
        Vector3 taille = max - min;
        ProBuilderMesh pb = ShapeGenerator.GenerateCube(PivotLocation.Center, taille);
        pb.SetMaterial(pb.faces, s_Materiaux[materiau]);
        pb.ToMesh();
        pb.Refresh();

        var go = pb.gameObject;
        go.name = nom;
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = (min + max) * 0.5f;
        if (collider)
            go.AddComponent<MeshCollider>().sharedMesh = go.GetComponent<MeshFilter>().sharedMesh;
        if (!collider || materiau == "Lampe")
            go.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        if (estStatique)
            GameObjectUtility.SetStaticEditorFlags(go,
                StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic |
                StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic |
                StaticEditorFlags.ReflectionProbeStatic);
        return go;
    }

    // Texte TextMeshPro posé sur la face d'un objet du mur du tableau (lisible depuis la salle).
    // Si le texte existe déjà (même nom), il est seulement mis à jour.
    static void Texte(Transform support, string contenu, float largeur, float hauteur,
        Vector3 decalage = default, Color? couleur = null, string nom = "Texte")
    {
        var t = support.Find(nom);
        var go = t != null ? t.gameObject : new GameObject(nom);
        go.transform.SetParent(support, false);
        go.transform.localPosition = new Vector3(-0.012f, 0, 0) + decalage;
        go.transform.localRotation = Quaternion.Euler(0, 90, 0);
        var tmp = Composant<TextMeshPro>(go);
        tmp.text = contenu;
        tmp.rectTransform.sizeDelta = new Vector2(largeur, hauteur);
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 0.1f;
        tmp.fontSizeMax = 1f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = couleur ?? new Color(0.95f, 0.92f, 0.85f);
        GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
    }

    static GameObject Enfant(GameObject parent, string nom)
    {
        var go = new GameObject(nom);
        go.transform.SetParent(parent.transform, false);
        return go;
    }

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
    static Vector2 V2(float x, float z) => new Vector2(x, z);

    // Génère une fois la texture de moquette brun-gris mouchetée (256 x 256, raccordable).
    static Texture2D TextureMoquette()
    {
        string chemin = DossierMateriaux + "/D213_Moquette.png";
        var existante = AssetDatabase.LoadAssetAtPath<Texture2D>(chemin);
        if (existante != null)
            return existante;

        const int taille = 256;
        var fond = new Color32(0x6B, 0x5D, 0x52, 255);
        var taches = new[]
        {
            new Color32(0x4A, 0x3F, 0x38, 255), new Color32(0x8C, 0x7F, 0x73, 255),
            new Color32(0x5E, 0x50, 0x47, 255), new Color32(0x7A, 0x4E, 0x44, 255),
        };
        var pixels = new Color32[taille * taille];
        var hasard = new System.Random(213);
        for (int i = 0; i < pixels.Length; i++)
        {
            // Léger bruit sur le fond, puis des petites taches de 2 x 2 pixels.
            int d = hasard.Next(-6, 7);
            pixels[i] = new Color32((byte)(fond.r + d), (byte)(fond.g + d), (byte)(fond.b + d), 255);
        }
        for (int n = 0; n < 5000; n++)
        {
            int x = hasard.Next(taille), y = hasard.Next(taille);
            var c = taches[hasard.Next(taches.Length)];
            for (int dy = 0; dy < 2; dy++)
                for (int dx = 0; dx < 2; dx++)
                    pixels[((y + dy) % taille) * taille + (x + dx) % taille] = c;
        }

        var tex = new Texture2D(taille, taille, TextureFormat.RGBA32, false);
        tex.SetPixels32(pixels);
        tex.Apply();
        System.IO.File.WriteAllBytes(chemin, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(chemin);
        var importeur = (TextureImporter)AssetImporter.GetAtPath(chemin);
        importeur.wrapMode = TextureWrapMode.Repeat;
        importeur.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(chemin);
    }

    // Matériaux URP Lit aux couleurs relevées sur les photos (recréés à chaque construction).
    static void PreparerMateriaux()
    {
        var couleurs = new Dictionary<string, string>
        {
            { "Mur", "#E6DCC3" }, { "Sol", "#6B5D52" }, { "Plafond", "#F2F1EC" },
            { "Bois", "#C9A066" }, { "Bois_Fonce", "#7A5233" }, { "Pied", "#E4DCC6" },
            { "Porte", "#C88F3E" }, { "Store", "#6E1F2A" }, { "Vitre", "#26323C" },
            { "Calorifere", "#F4F4F2" }, { "Tableau", "#FAFAFA" }, { "Ecran", "#EDEDED" },
            { "Sombre", "#2B2B30" }, { "Cloison", "#B8959A" }, { "Interactif", "#2E9BFF" },
            { "Chaise", "#7A2232" }, { "Chrome", "#7E8185" }, { "Moniteur", "#151518" },
            { "Lampe", "#FFFFFF" }, { "Grille", "#D9D9D6" }, { "Gris_Clair", "#A9AAA8" },
            { "Prise", "#F0EEE8" }, { "Plaque", "#5A3A26" }, { "Papier", "#FBFBF7" }, { "Avis", "#F2D23C" },
            { "Bois_Nez", "#C4A276" },
        };

        if (!AssetDatabase.IsValidFolder(DossierMateriaux))
            AssetDatabase.CreateFolder("Assets/Materials", "Salle_D213");

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        s_Materiaux.Clear();
        foreach (var c in couleurs)
        {
            string chemin = DossierMateriaux + "/D213_" + c.Key + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(chemin);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, chemin);
            }
            ColorUtility.TryParseHtmlString(c.Value, out var couleur);
            mat.SetColor("_BaseColor", couleur);
            mat.SetFloat("_Smoothness", c.Key == "Tableau" || c.Key == "Vitre" || c.Key == "Moniteur" ? 0.8f : 0.15f);
            if (c.Key == "Sol")
            {
                // Moquette mouchetée : la texture porte la couleur, une tuile couvre 2 m.
                mat.SetColor("_BaseColor", Color.white);
                mat.SetTexture("_BaseMap", TextureMoquette());
                mat.SetTextureScale("_BaseMap", new Vector2(0.5f, 0.5f));
            }
            if (c.Key == "Lampe")
            {
                // Luminaires : matériau émissif, pris en compte par le précalcul de l'éclairage.
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.white * 1.5f);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            }
            EditorUtility.SetDirty(mat);
            s_Materiaux[c.Key] = mat;
        }
        AssetDatabase.SaveAssets();
    }
}
