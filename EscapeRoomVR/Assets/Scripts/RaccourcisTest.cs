using UnityEngine;
using UnityEngine.InputSystem;

// Raccourcis clavier pour tester le parcours dans Unity sans casque.
// Ils marchent seulement dans l'éditeur (jamais dans le casque).
// À placer sur un objet vide "RaccourcisTest" dans la scène EscapeRoom_D213.
//
//   F1 : Commencer la partie
//   F2 : Mettre la clé sur la serrure (énigme 1 : le tiroir doit s'ouvrir)
//   F3 : Mettre la clé USB dans le port (énigme 2 : l'écran doit afficher 101010)
//   F4 : Taper le code 42 et valider (énigme 3 : le panneau de victoire doit apparaître)
//
// F2 et F3 déplacent vraiment les objets : on teste donc les vrais détecteurs
// (DetecteurCle et le XR Socket Interactor du port), pas un raccourci qui les contourne.
public class RaccourcisTest : MonoBehaviour
{
    [Header("Énigme 1")]
    public Transform cle;
    public Transform serrure;

    [Header("Énigme 2")]
    public Transform cleUSB;
    [Tooltip("PortUSB, ou mieux son enfant \"[PortUSB] Attach\".")]
    public Transform portUSB;

    [Header("Énigme 3")]
    public ClavierCode clavier;

    void Start()
    {
        if (!Application.isEditor) { enabled = false; return; }
        Debug.Log("Raccourcis de test : F1 Commencer | F2 clé → serrure | F3 clé USB → port | F4 code 42");
    }

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        if (k.f1Key.wasPressedThisFrame)
        {
            Debug.Log("[Test] F1 : Commencer");
            GameManager.Instance.DemarrerPartie();
        }
        if (k.f2Key.wasPressedThisFrame)
        {
            Debug.Log("[Test] F2 : clé posée sur la serrure");
            Deplacer(cle, serrure);
        }
        if (k.f3Key.wasPressedThisFrame)
        {
            Debug.Log("[Test] F3 : clé USB posée dans le port");
            Deplacer(cleUSB, portUSB);
        }
        if (k.f4Key.wasPressedThisFrame && clavier != null)
        {
            Debug.Log("[Test] F4 : code 42 tapé et validé");
            clavier.AjouterChiffre("4");
            clavier.AjouterChiffre("2");
            clavier.Valider();
        }
    }

    static void Deplacer(Transform objet, Transform cible)
    {
        if (objet == null || cible == null)
        {
            Debug.LogWarning("[Test] Une case de RaccourcisTest est vide.");
            return;
        }
        Rigidbody rb = objet.GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        objet.position = cible.position;
        if (rb != null) rb.position = cible.position;
    }
}
