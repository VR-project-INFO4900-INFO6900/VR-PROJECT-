using Unity.XR.CoreUtils;
using UnityEngine;

// Écrans de fin : victoire ou échec, avec un bouton Recommencer.
// À placer sur un objet vide "EcranFin" dans la scène EscapeRoom_D213.
// Les panneaux sont posés à un endroit fixe et dégagé de la salle.
// À la fin de la partie, le joueur est placé sur "Point De Fin", face aux panneaux :
// le panneau ne traverse donc jamais un bureau ou un mur.
public class EcranFin : MonoBehaviour
{
    [Header("Panneaux (Canvas en World Space)")]
    public GameObject panneauVictoire;
    public GameObject panneauEchec;

    [Header("Fin de partie")]
    [Tooltip("Objet vide posé au sol dans un endroit dégagé. Sa flèche bleue doit pointer vers les panneaux.")]
    public Transform pointDeFin;

    [Header("Sons (facultatif)")]
    public AudioSource sonVictoire;
    public AudioSource sonEchec;

    void Start()
    {
        if (panneauVictoire == null || panneauEchec == null)
        {
            Debug.LogError("EcranFin : remplis les cases Panneau Victoire et Panneau Echec dans l'Inspector.");
            return;
        }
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
        // Victoire avec une salle de fin : le joueur y entre lui-même par la porte ouverte
        // (SalleFin le place automatiquement s'il tarde). Sinon : placé sur le point de fin.
        bool salleDeFin = panneau == panneauVictoire && SalleFin.Instance != null;
        if (pointDeFin != null && !salleDeFin) PlacerJoueur();
        panneau.SetActive(true);
        if (son != null) son.Play();
    }

    // Déplace le joueur sur le point de fin et le tourne vers les panneaux.
    void PlacerJoueur()
    {
        XROrigin origin = FindFirstObjectByType<XROrigin>();
        if (origin == null || origin.Camera == null) return;

        CharacterController cc = origin.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Tourner : le regard prend la direction de la flèche bleue du point.
        Vector3 regard = origin.Camera.transform.forward;
        regard.y = 0f;
        Vector3 cible = pointDeFin.forward;
        cible.y = 0f;
        if (regard.sqrMagnitude > 0.001f && cible.sqrMagnitude > 0.001f)
            origin.RotateAroundCameraUsingOriginUp(Vector3.SignedAngle(regard, cible, Vector3.up));

        // Déplacer : la tête arrive au-dessus du point (la taille réelle du joueur est gardée).
        Vector3 tete = origin.Camera.transform.position;
        origin.transform.position += new Vector3(
            pointDeFin.position.x - tete.x,
            pointDeFin.position.y - origin.transform.position.y,
            pointDeFin.position.z - tete.z);

        if (cc != null) cc.enabled = true;
    }

    // À relier au bouton "Recommencer" des deux panneaux (On Click).
    public void BoutonRecommencer()
    {
        GameManager.Instance.Recommencer();
    }
}
