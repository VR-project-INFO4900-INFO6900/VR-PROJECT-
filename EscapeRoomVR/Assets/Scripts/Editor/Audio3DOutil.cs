using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// #6 Audio 3D : outils pour les sons de la scène ouverte.
// Menu Outils > Audio.
public static class Audio3DOutil
{
    // Passe en 3D toutes les Audio Source encore en 2D.
    // Celles déjà en 3D (par exemple l'ambiance de la salle) ne sont pas touchées.
    [MenuItem("Outils/Audio/Passer les sons des objets en 3D")]
    static void PasserEn3D()
    {
        var sources = Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
        var liste = new StringBuilder();
        int n = 0;
        foreach (var s in sources)
        {
            if (s.spatialBlend >= 1f) continue;
            Undo.RecordObject(s, "Passer les sons en 3D");
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Logarithmic;
            s.minDistance = 0.5f;
            s.maxDistance = 12f;
            s.dopplerLevel = 0f;
            PrefabUtility.RecordPrefabInstancePropertyModifications(s);
            EditorSceneManager.MarkSceneDirty(s.gameObject.scene);
            liste.AppendLine("  - " + Chemin(s.transform) + Clip(s));
            n++;
        }
        Debug.Log($"Audio 3D : {n} Audio Source passée(s) en 3D (Ctrl + Z pour annuler).\n{liste}");
    }

    // Écrit dans la Console la liste des sons, en 2D ou en 3D.
    [MenuItem("Outils/Audio/Lister les sons de la scène")]
    static void Lister()
    {
        var sources = Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
        var liste = new StringBuilder();
        int n3D = 0;
        foreach (var s in sources)
        {
            bool en3D = s.spatialBlend >= 1f;
            if (en3D) n3D++;
            liste.AppendLine($"  - [{(en3D ? "3D" : "2D")}] {Chemin(s.transform)}{Clip(s)}");
        }
        Debug.Log($"Sons de la scène : {sources.Length} Audio Source, dont {n3D} en 3D.\n{liste}");
    }

    static string Clip(AudioSource s) => s.clip != null ? " (" + s.clip.name + ")" : " (aucun son)";

    static string Chemin(Transform t) => t.parent == null ? t.name : Chemin(t.parent) + "/" + t.name;
}
