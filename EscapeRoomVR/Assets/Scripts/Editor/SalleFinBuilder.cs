using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

// Salle de fin (récompense) derrière la porte de sortie D213A, côté couloir.
// Menus : Outils > Salle de fin > ...
//
// Repère : celui de Salle_D213 (voir SalleD213Builder). La salle de fin occupe
// X 12,40 -> 15,20 et Z -3,40 -> -0,20 (le mur des portes ferme le côté Z = -0,20).
// Le prefab a son origine au centre du sol, en (13,80 ; 0 ; -1,80) dans ce repère.
//
// Éclairage : la salle n'est pas précalculée. Murs et liseres légèrement émissifs et une
// lumière temps réel : elle reste lisible même si l'éclairage n'est pas recalculé.
public static class SalleFinBuilder
{
    const string CheminPrefab = "Assets/Prefabs/SalleFin.prefab";
    const string DossierMateriaux = "Assets/Materials/SalleFin";
    const string CheminFanfare = "Assets/Audio/SalleFin_Fanfare.wav";

    static readonly Vector3 Origine = new Vector3(13.80f, 0f, -1.80f); // dans le repère Salle_D213
    const float DemiX = 1.40f, DemiZ = 1.60f, Hauteur = 2.69f, Ep = 0.20f;
    const float PorteX0 = 13.72f - 13.80f, PorteX1 = 14.63f - 13.80f; // porte D213A, en local
    const float PanneauX = 0.20f;                                      // centre du panneau Bravo

    [MenuItem("Outils/Salle de fin/Créer le prefab")]
    public static void CreerPrefab()
    {
        var racine = Construire();
        PrefabUtility.SaveAsPrefabAsset(racine, CheminPrefab);
        Object.DestroyImmediate(racine);
        AssetDatabase.SaveAssets();
        Debug.Log("Salle de fin : prefab enregistré dans " + CheminPrefab + ".");
    }

    [MenuItem("Outils/Salle de fin/Ajouter à la scène ouverte")]
    public static void AjouterALaScene()
    {
        var salle = GameObject.Find("Salle_D213");
        if (salle == null)
        {
            EditorUtility.DisplayDialog("Salle de fin", "Il faut une Salle_D213 dans la scène ouverte.", "OK");
            return;
        }
        CreerPrefab();

        var existante = GameObject.Find("SalleFin");
        if (existante != null) Undo.DestroyObjectImmediate(existante);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CheminPrefab);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Undo.RegisterCreatedObjectUndo(go, "Ajouter la salle de fin");
        go.transform.SetPositionAndRotation(salle.transform.TransformPoint(Origine), salle.transform.rotation);

        // Le panneau de victoire (texte Bravo + bouton Recommencer) va sur le mur du fond.
        var ecranFin = Object.FindFirstObjectByType<EcranFin>();
        if (ecranFin != null && ecranFin.panneauVictoire != null)
        {
            var p = ecranFin.panneauVictoire.transform;
            Undo.RecordObject(p, "Déplacer le panneau de victoire");
            p.SetPositionAndRotation(
                go.transform.TransformPoint(new Vector3(PanneauX, 1.22f, -DemiZ + 0.03f)),
                go.transform.rotation * Quaternion.Euler(0f, 180f, 0f));
        }
        else Debug.LogWarning("Salle de fin : EcranFin ou son Panneau Victoire introuvable, panneau non déplacé.");

        EditorSceneManager.MarkSceneDirty(go.scene);
        Selection.activeGameObject = go;
        Debug.Log("Salle de fin ajoutée derrière la porte D213A. Tester : Play, puis F1, F2, F3, F4.");
    }

    // ---------------------------------------------------------------------------------

    static GameObject Construire()
    {
        var racine = new GameObject("SalleFin");
        var script = racine.AddComponent<SalleFin>();

        var murs = M("SalleFin_Murs", new Color(0.11f, 0.14f, 0.26f), 0.25f, 0f, 0.2f);
        var sol = M("SalleFin_Sol", new Color(0.16f, 0.16f, 0.19f), 0.2f, 0f, 0.3f);
        var tapis = M("SalleFin_Tapis", new Color(0.56f, 0.09f, 0.13f), 0.35f, 0f, 0.1f);
        var or = M("SalleFin_Or", new Color(1f, 0.76f, 0.25f), 0.35f, 1f, 0.8f);
        var lisere = M("SalleFin_Lisere", new Color(1f, 0.78f, 0.35f), 2.5f, 0f, 0.5f);
        var socle = M("SalleFin_Socle", new Color(0.92f, 0.90f, 0.85f), 0.2f, 0f, 0.6f);

        // --- Structure ---
        var structure = Enfant(racine.transform, "Structure");
        var solGo = Boite(structure, "Sol", V(-DemiX - Ep, -0.10f, -DemiZ - Ep), V(DemiX + Ep, 0f, DemiZ), sol);
        var zone = solGo.AddComponent<TeleportationArea>();
        zone.colliders.Add(solGo.GetComponent<BoxCollider>());
        Boite(structure, "Plafond", V(-DemiX - Ep, Hauteur, -DemiZ - Ep), V(DemiX + Ep, Hauteur + 0.10f, DemiZ), murs);
        Boite(structure, "Mur_Fond", V(-DemiX - Ep, 0f, -DemiZ - Ep), V(DemiX + Ep, Hauteur, -DemiZ), murs);
        Boite(structure, "Mur_Gauche", V(-DemiX - Ep, 0f, -DemiZ), V(-DemiX, Hauteur, DemiZ), murs);
        Boite(structure, "Mur_Droit", V(DemiX, 0f, -DemiZ), V(DemiX + Ep, Hauteur, DemiZ), murs);
        // Tapis rouge de la porte jusqu'au mur du fond (sans collider : on se téléporte sur le sol).
        Boite(structure, "Tapis_Rouge", V(PorteX0, 0f, -DemiZ), V(PorteX1, 0.006f, DemiZ), tapis, collider: false);

        // Liserés dorés lumineux en haut des trois murs.
        var deco = Enfant(racine.transform, "Decoration");
        Boite(deco, "Lisere_Fond", V(-DemiX, 2.50f, -DemiZ), V(DemiX, 2.55f, -DemiZ + 0.02f), lisere, collider: false);
        Boite(deco, "Lisere_Gauche", V(-DemiX, 2.50f, -DemiZ), V(-DemiX + 0.02f, 2.55f, DemiZ), lisere, collider: false);
        Boite(deco, "Lisere_Droit", V(DemiX - 0.02f, 2.50f, -DemiZ), V(DemiX, 2.55f, DemiZ), lisere, collider: false);
        Boite(deco, "Plinthe_Fond", V(-DemiX, 0f, -DemiZ), V(DemiX, 0.08f, -DemiZ + 0.015f), or, collider: false);
        // Cadre doré autour du panneau Bravo (1,98 x 1,35 m), posé juste derrière lui.
        Boite(deco, "Cadre_Panneau", V(PanneauX - 1.04f, 0.50f, -DemiZ), V(PanneauX + 1.04f, 1.94f, -DemiZ + 0.015f), or, collider: false);

        var lumiere = new GameObject("Lumiere_SalleFin").AddComponent<Light>();
        lumiere.transform.SetParent(racine.transform, false);
        lumiere.transform.localPosition = V(0f, 2.3f, 0f);
        lumiere.type = LightType.Point;
        lumiere.color = new Color(1f, 0.88f, 0.70f);
        lumiere.intensity = 1.6f;
        lumiere.range = 5f;
        lumiere.shadows = LightShadows.None;
        lumiere.lightmapBakeType = LightmapBakeType.Realtime;

        // --- Contenu montré à la victoire ---
        var contenu = Enfant(racine.transform, "Contenu_Victoire");
        script.contenuVictoire = contenu.gameObject;

        var texte = new GameObject("Texte_Temps").AddComponent<TextMeshPro>();
        texte.transform.SetParent(contenu, false);
        texte.transform.localPosition = V(PanneauX, 2.13f, -DemiZ + 0.03f);
        texte.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        texte.rectTransform.sizeDelta = new Vector2(2.0f, 0.28f);
        texte.text = "Votre temps : <b>{TEMPS}</b>";
        texte.enableAutoSizing = true;
        texte.fontSizeMin = 0.1f;
        texte.fontSizeMax = 3f;
        texte.alignment = TextAlignmentOptions.Center;
        texte.color = new Color(1f, 0.82f, 0.35f);
        texte.textWrappingMode = TextWrappingModes.NoWrap;
        script.texteTemps = texte;

        // Trophée sur un socle, dans le coin gauche (il ne cache pas le panneau depuis la porte).
        Boite(contenu, "Socle", V(-1.30f, 0f, -1.30f), V(-0.90f, 0.95f, -0.90f), socle);
        var trophee = Enfant(contenu, "Trophee");
        trophee.localPosition = V(-1.10f, 0.95f, -1.10f);
        Primitive(trophee, PrimitiveType.Cylinder, "Base", V(0f, 0.03f, 0f), V(0.20f, 0.03f, 0.20f), or);
        Primitive(trophee, PrimitiveType.Cylinder, "Pied", V(0f, 0.13f, 0f), V(0.05f, 0.08f, 0.05f), or);
        Primitive(trophee, PrimitiveType.Sphere, "Coupe", V(0f, 0.30f, 0f), V(0.24f, 0.22f, 0.24f), or);
        Primitive(trophee, PrimitiveType.Cylinder, "Bord", V(0f, 0.38f, 0f), V(0.25f, 0.012f, 0.25f), or);
        Primitive(trophee, PrimitiveType.Sphere, "Anse_G", V(-0.14f, 0.32f, 0f), V(0.07f, 0.10f, 0.03f), or);
        Primitive(trophee, PrimitiveType.Sphere, "Anse_D", V(0.14f, 0.32f, 0f), V(0.07f, 0.10f, 0.03f), or);
        Primitive(trophee, PrimitiveType.Cube, "Etoile", V(0f, 0.47f, 0f), V(0.07f, 0.07f, 0.015f), or).transform.localRotation = Quaternion.Euler(0, 0, 45);
        script.trophee = trophee;

        // Confettis : une pluie depuis le plafond et un canon de chaque côté du tapis.
        var mConfetti = MateriauConfettis();
        script.confettis = new[]
        {
            Confettis(contenu, "Confettis_Plafond", V(0f, 2.62f, 0f), false, mConfetti),
            Confettis(contenu, "Canon_Gauche", V(PorteX0 - 0.35f, 0.05f, -0.9f), true, mConfetti),
            Confettis(contenu, "Canon_Droit", V(PorteX1 + 0.35f, 0.05f, -0.9f), true, mConfetti),
        };

        var fanfare = contenu.gameObject.AddComponent<AudioSource>();
        fanfare.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(CheminFanfare);
        fanfare.playOnAwake = false;
        fanfare.volume = 0.8f;
        fanfare.spatialBlend = 0.5f;
        fanfare.dopplerLevel = 0f;
        script.fanfare = fanfare;

        // Point d'arrivée (placement automatique) : un pas après la porte, face au panneau.
        var arrivee = Enfant(racine.transform, "Point_Arrivee");
        arrivee.localPosition = V((PorteX0 + PorteX1) / 2f, 0f, 0.6f);
        arrivee.localRotation = Quaternion.Euler(0f, 180f, 0f);
        script.pointArrivee = arrivee;

        script.zone = new Bounds(V(0f, 1.3f, 0f), V(DemiX * 2f, 2.6f, DemiZ * 2f));
        return racine;
    }

    static ParticleSystem Confettis(Transform parent, string nom, Vector3 position, bool canon, Material materiau)
    {
        var go = new GameObject(nom);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = canon ? 1f : 5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(canon ? 3f : 4f, canon ? 4.5f : 6f);
        main.startSpeed = canon ? new ParticleSystem.MinMaxCurve(3.2f, 4.6f) : new ParticleSystem.MinMaxCurve(0f, 0.15f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.05f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.gravityModifier = canon ? 0.30f : 0.05f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = canon ? 200 : 500;
        var couleurs = new Gradient();
        couleurs.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.95f, 0.25f, 0.30f), 0f), new GradientColorKey(new Color(1f, 0.80f, 0.20f), 0.25f),
                new GradientColorKey(new Color(0.25f, 0.75f, 0.40f), 0.5f), new GradientColorKey(new Color(0.25f, 0.55f, 1f), 0.75f),
                new GradientColorKey(new Color(0.85f, 0.35f, 0.90f), 1f),
            },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        main.startColor = new ParticleSystem.MinMaxGradient(couleurs) { mode = ParticleSystemGradientMode.RandomColor };

        var emission = ps.emission;
        emission.rateOverTime = canon ? 0f : 35f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)(canon ? 140 : 220)) });

        var forme = ps.shape;
        if (canon)
        {
            forme.shapeType = ParticleSystemShapeType.Cone;
            forme.angle = 18f;
            forme.radius = 0.04f;
            forme.rotation = new Vector3(-90f, 0f, 0f); // vers le haut
        }
        else
        {
            forme.shapeType = ParticleSystemShapeType.Box;
            forme.scale = new Vector3(DemiX * 2f - 0.2f, 0.02f, DemiZ * 2f - 0.2f);
            forme.randomDirectionAmount = 1f;
        }

        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-6f, 6f);

        var bruit = ps.noise;
        bruit.enabled = true;
        bruit.strength = canon ? 0.4f : 0.25f;
        bruit.frequency = 0.6f;

        var taille = ps.sizeOverLifetime;
        taille.enabled = true;
        taille.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 1f), new Keyframe(0.85f, 1f), new Keyframe(1f, 0f)));

        var rendu = go.GetComponent<ParticleSystemRenderer>();
        rendu.sharedMaterial = materiau;
        rendu.renderMode = ParticleSystemRenderMode.Billboard;
        rendu.shadowCastingMode = ShadowCastingMode.Off;
        rendu.receiveShadows = false;
        return ps;
    }

    // --- Matériaux (URP), enregistrés dans Assets/Materials/SalleFin ---

    static Material M(string nom, Color couleur, float emission, float metal, float lisse)
    {
        var mat = Charger(nom, "Universal Render Pipeline/Lit");
        mat.SetColor("_BaseColor", couleur);
        mat.SetFloat("_Metallic", metal);
        mat.SetFloat("_Smoothness", lisse);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", couleur * emission);
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material MateriauConfettis()
    {
        var mat = Charger("SalleFin_Confettis", "Universal Render Pipeline/Particles/Unlit");
        mat.SetColor("_BaseColor", Color.white);
        mat.SetFloat("_Cull", 0f); // visible des deux côtés
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material Charger(string nom, string shader)
    {
        if (!AssetDatabase.IsValidFolder(DossierMateriaux))
            AssetDatabase.CreateFolder("Assets/Materials", "SalleFin");
        string chemin = DossierMateriaux + "/" + nom + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(chemin);
        if (mat == null)
        {
            mat = new Material(Shader.Find(shader)) { name = nom };
            AssetDatabase.CreateAsset(mat, chemin);
        }
        return mat;
    }

    // --- Outils ---

    static GameObject Boite(Transform parent, string nom, Vector3 min, Vector3 max, Material mat, bool collider = true)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nom;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = (min + max) * 0.5f;
        go.transform.localScale = max - min;
        if (!collider) Object.DestroyImmediate(go.GetComponent<BoxCollider>());
        Regler(go, mat);
        GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        return go;
    }

    static GameObject Primitive(Transform parent, PrimitiveType type, string nom, Vector3 position, Vector3 echelle, Material mat)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = nom;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = echelle;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        Regler(go, mat);
        return go;
    }

    static void Regler(GameObject go, Material mat)
    {
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.lightProbeUsage = LightProbeUsage.Off; // pas de sondes ici : lumière ambiante + émission
        r.receiveGI = ReceiveGI.LightProbes;
    }

    static Transform Enfant(Transform parent, string nom)
    {
        var go = new GameObject(nom);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
}
