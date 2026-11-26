using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// La clé USB reste rangée dans le tiroir : elle ne tombe pas et elle sort avec le tiroir
// quand il s'ouvre. Dès que le joueur l'attrape puis la lâche, elle redevient un objet
// normal (avec gravité).
// À placer sur CleUSB. Glisser "TiroirMobile" dans la case Tiroir.
[RequireComponent(typeof(XRGrabInteractable))]
public class CleDansTiroir : MonoBehaviour
{
    [Tooltip("La partie du tiroir qui bouge (TiroirMobile).")]
    public Transform tiroir;

    Rigidbody rb;
    XRGrabInteractable grab;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grab = GetComponent<XRGrabInteractable>();

        // Une fois lâchée, la clé ne doit pas revenir dans le tiroir.
        grab.retainTransformParent = false;

        // Rangée dans le tiroir : elle le suit et ne tombe pas.
        if (tiroir != null) transform.SetParent(tiroir, true);
        if (rb != null) rb.isKinematic = true;

        grab.selectExited.AddListener(QuandLachee);
    }

    void OnDestroy()
    {
        if (grab != null) grab.selectExited.RemoveListener(QuandLachee);
    }

    void QuandLachee(SelectExitEventArgs args)
    {
        transform.SetParent(null, true);
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}
