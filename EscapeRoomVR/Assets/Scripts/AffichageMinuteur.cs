using TMPro;
using UnityEngine;

// Minuteur visible pendant la partie (Jalon 3, Youssef).
// Il lit GameManager.Instance.TempsRestant (c'est le GameManager qui compte le temps)
// et l'affiche en mm:ss sur un petit panneau qui suit le regard EN DOUCEUR :
// il reste en bas du champ de vision et ne bouge que si le joueur tourne beaucoup
// la tête. Un affichage collé à la tête donne mal au cœur en VR, d'où ce suivi « paresseux ».
//
// Couleurs : blanc, puis orange sous 2 minutes, puis rouge sous 1 minute.
// Prefab : Assets/Prefabs/Minuteur.prefab (créé par Outils > Interface joueur).
public class AffichageMinuteur : MonoBehaviour
{
    [Tooltip("Partie visible (le Canvas enfant). Cachée hors des énigmes.")]
    public GameObject panneau;

    public TMP_Text texte;

    [Header("Couleurs")]
    public float seuilOrange = 120f;
    public float seuilRouge = 60f;
    public Color couleurNormale = Color.white;
    public Color couleurOrange = new Color(1f, 0.65f, 0.1f);
    public Color couleurRouge = new Color(1f, 0.25f, 0.2f);

    [Header("Suivi du regard (confort)")]
    [Tooltip("Si décoché, le minuteur reste là où il est posé dans la scène (par exemple au-dessus de la porte).")]
    public bool suivreLeRegard = true;

    [Tooltip("Distance du panneau, en mètres.")]
    public float distance = 1.6f;

    [Tooltip("Angle sous l'horizon, en degrés : le minuteur reste en bas du champ de vision.")]
    public float angleSousLeRegard = 25f;

    [Tooltip("Le panneau ne se déplace que si le regard s'en écarte de plus de cet angle (degrés).")]
    public float angleAvantDeBouger = 30f;

    [Tooltip("Vitesse du déplacement doux.")]
    public float vitesse = 2.5f;

    Vector3 directionCible;
    bool directionConnue;
    int derniereSeconde = -1;

    void Start()
    {
        if (panneau == null) panneau = gameObject;
        foreach (var canvas in GetComponentsInChildren<Canvas>(true))
            if (canvas.worldCamera == null) canvas.worldCamera = Camera.main;
        if (GameManager.Instance == null)
            Debug.LogWarning("AffichageMinuteur : aucun GameManager dans la scène.");
        panneau.SetActive(false);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        bool visible = gm != null && gm.PartieEnCours;
        if (panneau.activeSelf != visible)
        {
            panneau.SetActive(visible);
            if (visible) directionConnue = false; // se replace devant le joueur au démarrage
        }
        if (!visible || texte == null) return;

        // On ne réécrit le texte qu'une fois par seconde (moins de travail pour le casque).
        int secondes = Mathf.CeilToInt(gm.TempsRestant);
        if (secondes == derniereSeconde) return;
        derniereSeconde = secondes;

        texte.text = (secondes / 60).ToString("00") + ":" + (secondes % 60).ToString("00");
        texte.color = gm.TempsRestant <= seuilRouge ? couleurRouge
                    : gm.TempsRestant <= seuilOrange ? couleurOrange
                    : couleurNormale;
    }

    void LateUpdate()
    {
        if (!suivreLeRegard || !panneau.activeSelf) return;
        var cam = Camera.main;
        if (cam == null) return;

        Vector3 regard = cam.transform.forward;
        regard.y = 0f;
        if (regard.sqrMagnitude < 0.001f) return;
        regard.Normalize();

        // Nouvelle direction seulement si le joueur a tourné nettement la tête.
        if (!directionConnue || Vector3.Angle(regard, directionCible) > angleAvantDeBouger)
        {
            directionCible = regard;
            if (!directionConnue)
            {
                directionConnue = true;
                Poser(cam.transform.position, directionCible, 1f);
                return;
            }
        }
        Poser(cam.transform.position, directionCible, 1f - Mathf.Exp(-vitesse * Time.deltaTime));
    }

    void Poser(Vector3 yeux, Vector3 directionHorizontale, float t)
    {
        Vector3 droite = Vector3.Cross(Vector3.up, directionHorizontale);
        Vector3 dir = Quaternion.AngleAxis(angleSousLeRegard, droite) * directionHorizontale;
        Vector3 position = yeux + dir * distance;
        Quaternion rotation = Quaternion.LookRotation(position - yeux, Vector3.up);

        transform.position = Vector3.Lerp(transform.position, position, t);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, t);
    }
}
