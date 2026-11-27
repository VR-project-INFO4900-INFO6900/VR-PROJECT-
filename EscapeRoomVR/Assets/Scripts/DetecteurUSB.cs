using UnityEngine;

// Branche la clé USB quand elle touche le port (énigme 2).
// À placer sur l'objet "PortUSB", qui doit avoir un collider avec "Is Trigger" coché.
// Utilise le script PortUSB de Mariama : son, écran en binaire (101010) et GameManager.
// Écrit dans la Console ce qui ne va pas.
public class DetecteurUSB : MonoBehaviour
{
    [Tooltip("La clé USB : l'objet \"CleUSB\" de la HIERARCHY (pas le prefab du dossier Assets).")]
    public GameObject cleUSB;

    [Tooltip("Le script PortUSB. Laisser vide : il est trouvé tout seul.")]
    public PortUSB port;

    void Awake()
    {
        if (port == null) port = GetComponentInParent<PortUSB>();
        if (port == null) port = FindFirstObjectByType<PortUSB>();
        if (port == null) Debug.LogError("DetecteurUSB : aucun script PortUSB trouvé dans la scène.");
        else if (port.affichageBinaire == null)
            Debug.LogError("DetecteurUSB : dans le script PortUSB, la case Affichage Binaire est vide. Glisse le Text (TMP) de l'écran de l'ordinateur dedans.");

        if (cleUSB == null)
            Debug.LogError("DetecteurUSB : glisse l'objet CleUSB (depuis la Hierarchy) dans la case Cle USB.");
        else if (!cleUSB.scene.IsValid())
            Debug.LogError("DetecteurUSB : la case Cle USB contient le prefab du dossier Assets. Glisse plutôt l'objet CleUSB depuis la Hierarchy.");

        Collider zone = GetComponent<Collider>();
        if (zone == null) Debug.LogError("DetecteurUSB : le PortUSB n'a pas de collider. Ajoute un Box Collider avec Is Trigger coché.");
        else if (!zone.isTrigger) Debug.LogError("DetecteurUSB : coche Is Trigger sur le collider du PortUSB.");
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Port USB touché par : " + other.name);

        bool estLaCleUSB = cleUSB != null &&
            ((other.attachedRigidbody != null && other.attachedRigidbody.gameObject == cleUSB) ||
             other.transform.IsChildOf(cleUSB.transform));
        if (!estLaCleUSB) return;

        // La clé USB compte seulement pendant l'énigme 2 (après avoir ouvert le tiroir).
        if (GameManager.Instance.Etat != EtatJeu.Enigme2)
        {
            Debug.Log("Clé USB dans le port, mais l'état du jeu est " + GameManager.Instance.Etat + " : il faut d'abord ouvrir le tiroir.");
            return;
        }

        port.InsererUSB();
    }
}
