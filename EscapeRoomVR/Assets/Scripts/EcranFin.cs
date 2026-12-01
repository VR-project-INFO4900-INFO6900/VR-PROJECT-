using UnityEngine;

// Écrans de fin : victoire ou échec, avec un bouton Recommencer.
// À placer sur un objet vide "EcranFin" dans la scène EscapeRoom_D213.
// Choix de l'équipe : les panneaux restent à un endroit FIXE de la salle,
// et le joueur n'est pas déplacé à la fin de la partie.
public class EcranFin : MonoBehaviour
{
    [Header("Panneaux (Canvas en World Space)")]
    public GameObject panneauVictoire;
    public GameObject panneauEchec;

    [Header("Position (facultatif)")]
    [Tooltip("Pour mettre le panneau d'ÉCHEC exactement au même endroit qu'un autre écran, " +
             "glisser ici son Canvas (par exemple EcranAccueil > Canvas). " +
             "Le panneau de victoire, lui, reste dans le cadre doré de la salle de fin. " +
             "Laisser vide : les panneaux restent là où ils sont placés dans la scène.")]
    public Transform memeEndroitQue;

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

        // Seul le panneau d'échec prend la place de l'écran d'accueil : à la victoire,
        // le joueur est dans la salle de fin, devant le cadre doré du panneau de victoire.
        if (memeEndroitQue != null)
            panneauEchec.transform.SetPositionAndRotation(memeEndroitQue.position, memeEndroitQue.rotation);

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
        panneau.SetActive(true);
        if (son != null) son.Play();
    }

    // À relier au bouton "Recommencer" des deux panneaux (On Click).
    public void BoutonRecommencer()
    {
        GameManager.Instance.Recommencer();
    }
}
