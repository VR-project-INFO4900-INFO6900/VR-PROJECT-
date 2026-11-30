using Unity.XR.CoreUtils;
using TMPro;
using UnityEngine;

// Salle de fin (récompense) derrière la porte de sortie D213A.
// Pendant la partie, la porte est fermée et le trophée et le temps sont cachés.
// À la victoire : la porte s'ouvre (PorteSortie), le trophée et le temps final apparaissent.
// Quand le joueur entre (sa tête est dans la zone), confettis + fanfare.
// S'il n'est pas entré après « Delai Avant Placement » secondes, il y est placé automatiquement.
//
// Prefab : Assets/Prefabs/SalleFin.prefab, créé et posé par Outils > Salle de fin.
public class SalleFin : MonoBehaviour
{
    public static SalleFin Instance { get; private set; }

    [Tooltip("Objets montrés seulement à la victoire (trophée, temps final).")]
    public GameObject contenuVictoire;

    [Tooltip("Texte du temps final. {TEMPS} est remplacé par le temps mis (mm:ss).")]
    public TMP_Text texteTemps;

    public ParticleSystem[] confettis;
    public AudioSource fanfare;

    [Tooltip("Le trophée tourne sur lui-même.")]
    public Transform trophee;
    public float vitesseTrophee = 40f;

    [Header("Entrée du joueur")]
    [Tooltip("Zone de la salle, dans le repère de cet objet : le joueur est entré quand sa tête y est.")]
    public Bounds zone = new Bounds(new Vector3(0f, 1.3f, 0f), new Vector3(2.8f, 2.6f, 3.2f));

    [Tooltip("Point d'arrivée si le joueur n'entre pas seul. Sa flèche bleue pointe vers le mur du fond.")]
    public Transform pointArrivee;

    [Tooltip("Secondes laissées au joueur pour entrer seul après l'ouverture de la porte (0 : jamais placé).")]
    public float delaiAvantPlacement = 12f;

    string modeleTemps;
    bool victoire, celebre, place;
    float heureVictoire;

    void Awake()
    {
        Instance = this;
        if (contenuVictoire != null) contenuVictoire.SetActive(false);
        if (texteTemps != null) modeleTemps = texteTemps.text;
    }

    void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("SalleFin : aucun GameManager dans la scène, la salle de fin restera vide.");
            return;
        }
        GameManager.Instance.EtatChange += QuandEtatChange;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (GameManager.Instance != null) GameManager.Instance.EtatChange -= QuandEtatChange;
    }

    void QuandEtatChange(EtatJeu etat)
    {
        if (etat != EtatJeu.Victoire || victoire) return;
        victoire = true;
        heureVictoire = Time.time;

        var gm = GameManager.Instance;
        if (texteTemps != null && modeleTemps != null)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(gm.dureePartie - gm.TempsRestant));
            texteTemps.text = modeleTemps.Replace("{TEMPS}", (s / 60).ToString("00") + ":" + (s % 60).ToString("00"));
        }
        if (contenuVictoire != null) contenuVictoire.SetActive(true);
    }

    public bool JoueurDedans
    {
        get
        {
            var cam = Camera.main;
            return cam != null && zone.Contains(transform.InverseTransformPoint(cam.transform.position));
        }
    }

    void Update()
    {
        if (!victoire) return;
        if (trophee != null) trophee.Rotate(0f, vitesseTrophee * Time.deltaTime, 0f, Space.World);
        if (celebre) return;

        if (JoueurDedans) Celebrer();
        else if (!place && delaiAvantPlacement > 0f && pointArrivee != null &&
                 Time.time - heureVictoire > delaiAvantPlacement)
        {
            place = true;
            PlacerJoueur();
        }
    }

    [ContextMenu("Test : Célébrer")]
    public void Celebrer()
    {
        celebre = true;
        foreach (var p in confettis)
            if (p != null) p.Play();
        if (fanfare != null) fanfare.Play();
    }

    // Même méthode que EcranFin et PointDeDepart : la tête arrive au-dessus du point,
    // le regard prend la direction de sa flèche bleue.
    void PlacerJoueur()
    {
        XROrigin origin = FindFirstObjectByType<XROrigin>();
        if (origin == null || origin.Camera == null) return;

        CharacterController cc = origin.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Vector3 regard = origin.Camera.transform.forward;
        regard.y = 0f;
        Vector3 cible = pointArrivee.forward;
        cible.y = 0f;
        if (regard.sqrMagnitude > 0.001f && cible.sqrMagnitude > 0.001f)
            origin.RotateAroundCameraUsingOriginUp(Vector3.SignedAngle(regard, cible, Vector3.up));

        Vector3 tete = origin.Camera.transform.position;
        origin.transform.position += new Vector3(
            pointArrivee.position.x - tete.x,
            pointArrivee.position.y - origin.transform.position.y,
            pointArrivee.position.z - tete.z);

        if (cc != null) cc.enabled = true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.6f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(zone.center, zone.size);
    }
}
