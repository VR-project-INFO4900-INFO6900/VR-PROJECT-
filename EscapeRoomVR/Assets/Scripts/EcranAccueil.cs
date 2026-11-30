using TMPro;
using UnityEngine;

// Écran d'accueil (Jalon 3, Youssef) : consignes + bouton Commencer.
// #10 (interface immersive) : par défaut l'écran reste là où il est posé dans la scène,
// fixé au mur (sur le tableau blanc, visible depuis la porte). Cocher « Suivre Le Joueur »
// pour revenir à l'ancien comportement (écran placé devant les yeux au lancement). Le bouton appelle
// GameManager.Instance.DemarrerPartie(), puis l'écran se cache dès que la partie démarre
// (il réapparaît seulement si l'état revient à Accueil, par exemple après Recommencer).
//
// Prefab : Assets/Prefabs/EcranAccueil.prefab (créé par Outils > Interface joueur).
public class EcranAccueil : MonoBehaviour
{
    [Tooltip("Partie visible à cacher pendant la partie (le Canvas enfant).")]
    public GameObject panneau;

    [Tooltip("Texte des consignes. {MINUTES} est remplacé par la durée de la partie du GameManager.")]
    public TMP_Text texteConsignes;

    [Tooltip("Son joué au clic sur Commencer (facultatif).")]
    public AudioSource sonClic;

    [Header("Placement (confort)")]
    [Tooltip("Décoché (#10) : l'écran reste fixé au mur, là où il est posé dans la scène. " +
             "Coché : il se place devant les yeux du joueur au lancement.")]
    public bool suivreLeJoueur = false;

    [Tooltip("Distance devant les yeux du joueur, en mètres. 1,5 à 2 m reste confortable à lire.")]
    public float distance = 1.8f;

    [Tooltip("Hauteur par rapport aux yeux, en mètres. Un peu sous les yeux fatigue moins le cou.")]
    public float decalageHauteur = -0.15f;

    [Tooltip("Pendant combien de secondes l'écran se recale devant le joueur au lancement " +
             "(le casque donne la position de la tête après quelques images).")]
    public float dureeRecalage = 1f;

    string consignesModele;

    void Start()
    {
        if (panneau == null) panneau = gameObject;

        // Les canvas en espace monde ont besoin d'une caméra pour la souris (simulateur XR).
        foreach (var canvas in GetComponentsInChildren<Canvas>(true))
            if (canvas.worldCamera == null) canvas.worldCamera = Camera.main;

        var gm = GameManager.Instance;
        if (gm == null)
        {
            Debug.LogWarning("EcranAccueil : aucun GameManager dans la scène, le bouton Commencer ne fera rien.");
            return;
        }

        if (texteConsignes != null)
        {
            consignesModele = texteConsignes.text;
            int minutes = Mathf.RoundToInt(gm.dureePartie / 60f);
            texteConsignes.text = consignesModele.Replace("{MINUTES}", minutes.ToString());
        }

        gm.EtatChange += SurEtatChange;
        panneau.SetActive(gm.Etat == EtatJeu.Accueil);
        if (suivreLeJoueur) PlacerDevantLeJoueur();
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.EtatChange -= SurEtatChange;
    }

    void LateUpdate()
    {
        if (suivreLeJoueur && Time.timeSinceLevelLoad < dureeRecalage)
            PlacerDevantLeJoueur();
    }

    // Appelé par le bouton Commencer (OnClick).
    public void Commencer()
    {
        if (sonClic != null) sonClic.Play();
        if (GameManager.Instance != null)
            GameManager.Instance.DemarrerPartie();
        else
            Debug.LogWarning("EcranAccueil : pas de GameManager, impossible de démarrer.");
    }

    // Peut aussi être appelé par un bouton « Recentrer » si besoin.
    public void PlacerDevantLeJoueur()
    {
        var cam = Camera.main;
        if (cam == null) return;

        // On garde seulement la direction horizontale du regard : l'écran reste droit.
        Vector3 avant = cam.transform.forward;
        avant.y = 0f;
        if (avant.sqrMagnitude < 0.001f) avant = Vector3.forward;
        avant.Normalize();

        transform.position = cam.transform.position + avant * distance + Vector3.up * decalageHauteur;
        transform.rotation = Quaternion.LookRotation(avant, Vector3.up);
    }

    void SurEtatChange(EtatJeu etat)
    {
        bool accueil = etat == EtatJeu.Accueil;
        panneau.SetActive(accueil);
        if (accueil && suivreLeJoueur) PlacerDevantLeJoueur();
    }

    [ContextMenu("Test : Commencer")]
    void TestCommencer() => Commencer();
}
