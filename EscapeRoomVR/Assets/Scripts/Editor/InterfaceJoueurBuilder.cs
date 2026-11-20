using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

// Construit l'interface du joueur du Jalon 3 (Youssef) :
//   - EcranAccueil.prefab : consignes + bouton Commencer (relié à GameManager.DemarrerPartie)
//   - Minuteur.prefab     : temps restant en mm:ss, suit le regard en douceur
// Menus : Outils > Interface joueur > ...
//
// Lisibilité (casque Quest) : canvas à l'échelle 0,001 (1 unité = 1 mm).
// Texte courant 42 ≈ 4,2 cm de haut à 1,8 m, soit environ 1,3° : lisible sans effort.
// Texte clair sur fond sombre opaque, pas de texte plus petit que 32.
public static class InterfaceJoueurBuilder
{
    const string CheminAccueil = "Assets/Prefabs/EcranAccueil.prefab";
    const string CheminMinuteur = "Assets/Prefabs/Minuteur.prefab";

    static readonly Color Fond = new Color(0.08f, 0.10f, 0.14f, 0.96f);
    static readonly Color Accent = new Color(0.20f, 0.62f, 0.36f);
    static readonly Color TexteClair = new Color(0.95f, 0.95f, 0.95f);

    const string Consignes =
        "Vous êtes enfermé dans la salle D213. Trouvez le code de la porte de sortie avant la fin du temps.\n\n" +
        "•  Vous avez <b>{MINUTES} minutes</b>, le minuteur part dès que vous appuyez sur Commencer.\n" +
        "•  Trois énigmes vous attendent, dans l'ordre : cherchez ce qui s'ouvre, ce qui se branche, puis le code de la porte.\n" +
        "•  Se déplacer : joystick vers l'avant, visez le sol, relâchez pour vous téléporter.\n" +
        "•  Tourner : joystick à gauche ou à droite.\n" +
        "•  Prendre un objet : bouton de prise (sur le côté de la manette).";

    [MenuItem("Outils/Interface joueur/Créer les prefabs (accueil + minuteur)")]
    public static void CreerPrefabs()
    {
        var accueil = ConstruireAccueil();
        PrefabUtility.SaveAsPrefabAsset(accueil, CheminAccueil);
        Object.DestroyImmediate(accueil);

        var minuteur = ConstruireMinuteur();
        PrefabUtility.SaveAsPrefabAsset(minuteur, CheminMinuteur);
        Object.DestroyImmediate(minuteur);

        AssetDatabase.SaveAssets();
        Debug.Log("Interface joueur : prefabs créés dans Assets/Prefabs (EcranAccueil, Minuteur).");
    }

    [MenuItem("Outils/Interface joueur/Ajouter à la scène ouverte")]
    public static void AjouterALaScene()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(CheminAccueil) == null ||
            AssetDatabase.LoadAssetAtPath<GameObject>(CheminMinuteur) == null)
            CreerPrefabs();

        if (Object.FindFirstObjectByType<GameManager>() == null)
        {
            var gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
            Undo.RegisterCreatedObjectUndo(gm, "Ajouter GameManager");
            Debug.Log("Interface joueur : GameManager ajouté (il n'y en avait pas dans la scène).");
        }

        Instancier(CheminAccueil, "EcranAccueil");
        Instancier(CheminMinuteur, "Minuteur");
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    static void Instancier(string chemin, string nom)
    {
        if (GameObject.Find(nom) != null)
        {
            Debug.Log("Interface joueur : « " + nom + " » est déjà dans la scène.");
            return;
        }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(chemin);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        // Position de départ indicative : les scripts le replacent devant le joueur en jeu.
        go.transform.position = new Vector3(0f, 1.5f, 1.8f);
        Undo.RegisterCreatedObjectUndo(go, "Ajouter " + nom);
    }

    // ---------------------------------------------------------------------------------

    static GameObject ConstruireAccueil()
    {
        var racine = new GameObject("EcranAccueil");
        var script = racine.AddComponent<EcranAccueil>();

        var canvas = CreerCanvas("Canvas", racine.transform, new Vector2(1200, 820));
        script.panneau = canvas.gameObject;

        var fond = Rect("Fond", canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        fond.gameObject.AddComponent<Image>().color = Fond;

        var titre = Texte("Titre", fond, "Escape Room — Salle D213", 72, FontStyles.Bold, TextAlignmentOptions.Center);
        Placer(titre.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(60, -150), new Vector2(-60, -40));

        var corps = Texte("Consignes", fond, Consignes, 40, FontStyles.Normal, TextAlignmentOptions.TopLeft);
        corps.lineSpacing = 8;
        corps.paragraphSpacing = 12;
        Placer(corps.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(70, 190), new Vector2(-70, -180));
        script.texteConsignes = corps;

        // Bouton Commencer : grand (cible facile à viser avec le rayon de la manette).
        var bouton = Rect("BoutonCommencer", fond, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-230, 50), new Vector2(230, 160));
        var image = bouton.gameObject.AddComponent<Image>();
        image.color = Accent;
        var btn = bouton.gameObject.AddComponent<Button>();
        btn.targetGraphic = image;
        var couleurs = btn.colors;
        couleurs.highlightedColor = new Color(0.85f, 1f, 0.85f);
        couleurs.pressedColor = new Color(0.7f, 0.7f, 0.7f);
        btn.colors = couleurs;
        UnityEventTools.AddPersistentListener(btn.onClick, script.Commencer);

        var libelle = Texte("Texte", bouton, "Commencer", 56, FontStyles.Bold, TextAlignmentOptions.Center);
        Placer(libelle.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        var son = racine.AddComponent<AudioSource>();
        son.playOnAwake = false;
        son.spatialBlend = 1f;
        script.sonClic = son;

        return racine;
    }

    static GameObject ConstruireMinuteur()
    {
        var racine = new GameObject("Minuteur");
        var script = racine.AddComponent<AffichageMinuteur>();

        var canvas = CreerCanvas("Canvas", racine.transform, new Vector2(300, 120));
        script.panneau = canvas.gameObject;

        var fond = Rect("Fond", canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        fond.gameObject.AddComponent<Image>().color = Fond;

        var texte = Texte("Temps", fond, "10:00", 84, FontStyles.Bold, TextAlignmentOptions.Center);
        Placer(texte.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        script.texte = texte;

        // Le minuteur n'est qu'un affichage : il ne doit pas bloquer le rayon de téléportation.
        foreach (var g in racine.GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = false;

        return racine;
    }

    // --- Outils ---

    static Canvas CreerCanvas(string nom, Transform parent, Vector2 taille)
    {
        var go = new GameObject(nom, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10; // texte net en espace monde
        go.AddComponent<GraphicRaycaster>();              // souris (simulateur)
        go.AddComponent<TrackedDeviceGraphicRaycaster>(); // rayons des manettes et des mains
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = taille;
        rt.localScale = Vector3.one * 0.001f; // 1 unité = 1 mm
        return canvas;
    }

    static RectTransform Rect(string nom, Transform parent, Vector2 ancreMin, Vector2 ancreMax, Vector2 offMin, Vector2 offMax)
    {
        var go = new GameObject(nom, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        Placer(rt, ancreMin, ancreMax, offMin, offMax);
        return rt;
    }

    static void Placer(RectTransform rt, Vector2 ancreMin, Vector2 ancreMax, Vector2 offMin, Vector2 offMax)
    {
        rt.anchorMin = ancreMin;
        rt.anchorMax = ancreMax;
        rt.offsetMin = offMin;
        rt.offsetMax = offMax;
        rt.localScale = Vector3.one;
    }

    static TextMeshProUGUI Texte(string nom, Transform parent, string contenu, float taille, FontStyles style, TextAlignmentOptions alignement)
    {
        var go = new GameObject(nom, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = contenu;
        tmp.fontSize = taille;
        tmp.fontStyle = style;
        tmp.alignment = alignement;
        tmp.color = TexteClair;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }
}
