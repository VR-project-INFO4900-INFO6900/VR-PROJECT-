using System.Collections;
using UnityEngine;

// #7 : la porte de sortie (D213A) s'ouvre quand la partie est gagnée.
// Elle tourne sur sa charnière vers le couloir et joue un son 3D (déclic puis grincement).
// Déjà placé sur Salle_D213 > Interactifs > Porte_D213A_Sortie par le menu
// Outils > Salle D213 > Mettre à jour le prefab : rien à glisser dans les cases.
public class PorteSortie : MonoBehaviour
{
    [Tooltip("Angle d'ouverture en degrés. Négatif : la porte s'ouvre vers le couloir.")]
    public float angleOuverture = -95f;

    [Tooltip("Durée de l'ouverture, en secondes.")]
    public float duree = 2f;

    [Tooltip("Charnière du côté +X de la porte (vers le tableau). Décocher pour l'autre côté.")]
    public bool charniereCoteTableau = true;

    [Tooltip("Son d'ouverture (Audio Source 3D sur la porte). Laisser vide : trouvé tout seul.")]
    public AudioSource son;

    bool ouverte;

    void Awake()
    {
        if (son == null) son = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("PorteSortie : aucun GameManager dans la scène, la porte ne s'ouvrira pas à la victoire.");
            return;
        }
        GameManager.Instance.EtatChange += QuandEtatChange;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.EtatChange -= QuandEtatChange;
    }

    void QuandEtatChange(EtatJeu etat)
    {
        if (etat == EtatJeu.Victoire) Ouvrir();
    }

    [ContextMenu("Test : Ouvrir la porte")]
    public void Ouvrir()
    {
        if (ouverte) return;
        ouverte = true;
        if (son != null) son.Play();
        StartCoroutine(Pivoter());
    }

    IEnumerator Pivoter()
    {
        // La charnière est sur le bord vertical de la porte, calculé à partir de son maillage.
        Bounds b = GetComponent<MeshFilter>().sharedMesh.bounds;
        float cote = charniereCoteTableau ? 1f : -1f;
        Vector3 charniere = transform.TransformPoint(b.center + new Vector3(cote * b.extents.x, 0f, 0f));
        Vector3 axe = transform.up;
        Vector3 position0 = transform.position;
        Quaternion rotation0 = transform.rotation;
        float angle = charniereCoteTableau ? angleOuverture : -angleOuverture;

        for (float t = 0f; t < duree; t += Time.deltaTime)
        {
            Appliquer(Mathf.SmoothStep(0f, 1f, t / duree) * angle, charniere, axe, position0, rotation0);
            yield return null;
        }
        Appliquer(angle, charniere, axe, position0, rotation0);
    }

    void Appliquer(float angle, Vector3 charniere, Vector3 axe, Vector3 position0, Quaternion rotation0)
    {
        Quaternion q = Quaternion.AngleAxis(angle, axe);
        transform.SetPositionAndRotation(charniere + q * (position0 - charniere), q * rotation0);
    }
}
