using UnityEngine;

// Ouvre le tiroir quand la clé touche la serrure (énigme 1).
// À placer sur l'objet "Serrure" (Tiroir > TiroirMobile > FacadeTiroir > Serrure).
// La Serrure doit avoir un collider avec "Is Trigger" coché, sur le MÊME objet que ce script.
// Utilise le script SerrureTiroir de Mariama pour ouvrir le tiroir.
public class DetecteurCle : MonoBehaviour
{
    [Tooltip("La clé qui ouvre le tiroir : l'objet \"cle\" de la HIERARCHY (pas le prefab du dossier Assets).")]
    public GameObject cle;

    [Tooltip("Le script SerrureTiroir. Laisser vide : il est trouvé tout seul.")]
    public SerrureTiroir serrure;

    void Awake()
    {
        if (serrure == null) serrure = GetComponentInParent<SerrureTiroir>();
        if (serrure == null) serrure = FindFirstObjectByType<SerrureTiroir>();
        if (serrure == null) Debug.LogError("DetecteurCle : aucun script SerrureTiroir trouvé dans la scène.");

        if (cle == null)
            Debug.LogError("DetecteurCle : glisse l'objet cle (depuis la Hierarchy) dans la case Cle.");
        else if (!cle.scene.IsValid())
            Debug.LogError("DetecteurCle : la case Cle contient le prefab du dossier Assets. Glisse plutôt l'objet cle depuis la Hierarchy.");

        Collider zone = GetComponent<Collider>();
        if (zone == null) Debug.LogError("DetecteurCle : la Serrure n'a pas de collider. Ajoute un Box Collider avec Is Trigger coché.");
        else if (!zone.isTrigger) Debug.LogError("DetecteurCle : coche Is Trigger sur le collider de la Serrure.");
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Serrure touchée par : " + other.name);

        // On ne réagit qu'à la bonne clé (ou à un de ses morceaux).
        bool estLaCle = cle != null &&
            ((other.attachedRigidbody != null && other.attachedRigidbody.gameObject == cle) ||
             other.transform.IsChildOf(cle.transform));
        if (!estLaCle) return;

        // Le tiroir s'ouvre seulement pendant l'énigme 1 (après avoir cliqué Commencer).
        if (GameManager.Instance.Etat != EtatJeu.Enigme1)
        {
            Debug.Log("Clé dans la serrure, mais l'état du jeu est " + GameManager.Instance.Etat + " : clique d'abord sur Commencer.");
            return;
        }

        serrure.OuvrirTiroir();
    }
}
