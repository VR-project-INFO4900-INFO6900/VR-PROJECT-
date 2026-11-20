using UnityEngine;

// Écrans de fin : victoire ou échec, avec un bouton Recommencer.
// À placer sur un objet vide "EcransFin" dans la scène EscapeRoom_D213.
// Quand la partie se termine, le bon panneau apparaît devant le joueur,
// où qu'il soit dans la salle (et jamais derrière un mur).
public class EcranFin : MonoBehaviour
{
    [Header("Panneaux (Canvas en World Space)")]
    public GameObject panneauVictoire;
    public GameObject panneauEchec;

    [Header("Sons (facultatif)")]
    public AudioSource sonVictoire;
    public AudioSource sonEchec;

    [Header("Placement devant le joueur")]
    public float distance = 1.8f;
    public float distanceMin = 0.6f;
    public float decalageHauteur = -0.15f;

    void Start()
    {
        panneauVictoire.SetActive(false);
        panneauEchec.SetActive(false);
        GameManager.Instance.EtatChange += MettreAJour;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.EtatChange -= MettreAJour;
    }

    void MettreAJour(EtatJeu etat)
    {
        if (etat == EtatJeu.Victoire) Afficher(panneauVictoire, sonVictoire);
        else if (etat == EtatJeu.Echec) Afficher(panneauEchec, sonEchec);
    }

    void Afficher(GameObject panneau, AudioSource son)
    {
        PlacerDevantJoueur(panneau.transform);
        panneau.SetActive(true);
        if (son != null) son.Play();
    }

    void PlacerDevantJoueur(Transform panneau)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        // Direction du regard, à l'horizontale.
        Vector3 devant = cam.transform.forward;
        devant.y = 0f;
        if (devant.sqrMagnitude < 0.01f) devant = Vector3.forward;
        devant.Normalize();

        // Si un mur ou un meuble est plus proche, on rapproche le panneau.
        float d = distance;
        if (Physics.Raycast(cam.transform.position, devant, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
            d = Mathf.Max(distanceMin, hit.distance - 0.1f);

        panneau.position = cam.transform.position + devant * d + Vector3.up * decalageHauteur;
        panneau.rotation = Quaternion.LookRotation(devant);
    }

    // À relier au bouton "Recommencer" des deux panneaux (On Click).
    public void BoutonRecommencer()
    {
        GameManager.Instance.Recommencer();
    }
}
