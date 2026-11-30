using System;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// #9 et #11 (travail de Mariama dans Test_Mariama), appliqué à la scène ouverte.
// Menu : Outils > Interactions > Appliquer les réglages de Mariama (#9 et #11).
//  - #11 : les mains et manettes peuvent attraper les couches Default, USB et Cle
//          (la clé est sur Cle, la clé USB sur USB ; chaque prise n'accepte que sa clé).
//  - #9  : la manette vibre brièvement quand elle sélectionne quelque chose
//          (touche du clavier, clé, clé USB), comme dans la scène de Mariama.
public static class InteractionsOutil
{
    // Scripts du XR Interaction Toolkit, retrouvés par leur identifiant (comme dans Test_Mariama).
    const string GuidSimpleHapticFeedback = "dd0b9921bce4eeb49bd05815b1135ac2";
    const string GuidHapticImpulsePlayer = "b734f2bd29eeddd4d85afb0c266228c3";

    [MenuItem("Outils/Interactions/Appliquer les réglages de Mariama (#9 et #11)")]
    static void Appliquer()
    {
        int defaut = InteractionLayerMask.GetMask("Default");
        int usb = InteractionLayerMask.GetMask("USB");
        int cle = InteractionLayerMask.GetMask("Cle");
        int teleport = InteractionLayerMask.GetMask("Teleport");
        if (usb == 0 || cle == 0)
        {
            Debug.LogError("Interactions : les couches USB et Cle n'existent pas. Fais un Pull pour récupérer le travail de Mariama.");
            return;
        }

        Type typeVibration = Classe(GuidSimpleHapticFeedback);
        Type typeLecteur = Classe(GuidHapticImpulsePlayer);

        var liste = new StringBuilder();
        int nMains = 0, nVibrations = 0, sansManette = 0;

        foreach (var main in UnityEngine.Object.FindObjectsByType<XRBaseInteractor>(FindObjectsInactive.Include))
        {
            if (main is XRSocketInteractor) continue;                         // les prises (serrure, port USB) : non
            if (teleport != 0 && main.interactionLayers.value == teleport) continue; // le rayon de téléportation : non

            // Le regard (Gaze) et la téléportation en escalade (Climb) ne sont pas des mains :
            // on annule ce qu'une version précédente de l'outil leur avait ajouté.
            string chemin = Chemin(main.transform);
            if (chemin.Contains("Gaze") || chemin.Contains("Climb"))
            {
                var soMain = new SerializedObject(main);
                var couches = soMain.FindProperty("m_InteractionLayers");
                if (couches != null && couches.prefabOverride)
                    PrefabUtility.RevertPropertyOverride(couches, InteractionMode.UserAction);
                if (typeVibration != null)
                {
                    var v = main.GetComponent(typeVibration);
                    if (v != null && PrefabUtility.IsAddedComponentOverride(v)) Undo.DestroyObjectImmediate(v);
                }
                liste.AppendLine("  - " + chemin + " : ignoré (pas une main), remis comme avant");
                EditorSceneManager.MarkSceneDirty(main.gameObject.scene);
                continue;
            }

            Undo.RecordObject(main, "Couches d'interaction");
            main.interactionLayers = main.interactionLayers.value | defaut | usb | cle;
            PrefabUtility.RecordPrefabInstancePropertyModifications(main);
            nMains++;
            string ligne = "  - " + Chemin(main.transform) + " : Default + USB + Cle";

            if (typeVibration != null)
            {
                var vibration = main.GetComponent(typeVibration);
                bool nouvelle = vibration == null;
                if (nouvelle) vibration = Undo.AddComponent(main.gameObject, typeVibration);
                var so = new SerializedObject(vibration);
                Undo.RecordObject(vibration, "Vibration");
                Regler(so, "m_InteractorSourceObject", main);
                var lecteur = typeLecteur != null ? TrouverLecteur(main, typeLecteur) : null;
                Regler(so, "m_HapticImpulsePlayer", lecteur);
                var p = so.FindProperty("m_PlaySelectEntered"); if (p != null) p.boolValue = true;
                p = so.FindProperty("m_SelectEnteredData.m_Amplitude"); if (p != null) p.floatValue = 0.5f;
                p = so.FindProperty("m_SelectEnteredData.m_Duration"); if (p != null) p.floatValue = 0.1f;
                so.ApplyModifiedProperties();
                PrefabUtility.RecordPrefabInstancePropertyModifications(vibration);
                if (nouvelle) nVibrations++;
                ligne += " + vibration -> " + (lecteur != null ? Chemin(lecteur.transform) : "AUCUNE MANETTE TROUVÉE");
                if (lecteur == null) sansManette++;
            }
            liste.AppendLine(ligne);
            EditorSceneManager.MarkSceneDirty(main.gameObject.scene);
        }

        Debug.Log($"Interactions : {nMains} main(s)/manette(s) réglée(s), {nVibrations} vibration(s) ajoutée(s). Ctrl + S pour enregistrer.\n{liste}");
        if (sansManette > 0) Debug.LogWarning($"Interactions : {sansManette} vibration(s) sans manette reliée : elles ne vibreront pas.");
        if (typeVibration == null) Debug.LogWarning("Interactions : script Simple Haptic Feedback introuvable, vibration non ajoutée.");
    }

    static Type Classe(string guid)
    {
        var script = AssetDatabase.LoadAssetAtPath<MonoScript>(AssetDatabase.GUIDToAssetPath(guid));
        return script != null ? script.GetClass() : null;
    }

    static void Regler(SerializedObject so, string nom, UnityEngine.Object valeur)
    {
        var p = so.FindProperty(nom);
        if (p != null && valeur != null) p.objectReferenceValue = valeur;
    }

    // La manette (Haptic Impulse Player) qui va avec cette main.
    static Component TrouverLecteur(Component main, Type typeLecteur)
    {
        var direct = main.GetComponentInParent(typeLecteur, true);
        if (direct != null) return direct;

        string cote = Cote(Chemin(main.transform));
        Component meilleur = null;
        int meilleurScore = int.MinValue;
        foreach (var o in Resources.FindObjectsOfTypeAll(typeLecteur))
        {
            var c = o as Component;
            if (c == null || !c.gameObject.scene.IsValid() || c.gameObject.scene != main.gameObject.scene) continue;
            int score = ProfondeurAncetreCommun(main.transform, c.transform);
            if (cote != null && Cote(Chemin(c.transform)) == cote) score += 1000;
            if (score > meilleurScore) { meilleurScore = score; meilleur = c; }
        }
        return meilleur;
    }

    static string Cote(string chemin)
    {
        if (chemin.Contains("Left")) return "Left";
        if (chemin.Contains("Right")) return "Right";
        return null;
    }

    static int ProfondeurAncetreCommun(Transform a, Transform b)
    {
        var ancetres = new System.Collections.Generic.HashSet<Transform>();
        for (var t = a; t != null; t = t.parent) ancetres.Add(t);
        for (var t = b; t != null; t = t.parent)
            if (ancetres.Contains(t)) { int d = 0; for (var u = t; u.parent != null; u = u.parent) d++; return d; }
        return -1;
    }

    static string Chemin(Transform t) => t.parent == null ? t.name : Chemin(t.parent) + "/" + t.name;
}
