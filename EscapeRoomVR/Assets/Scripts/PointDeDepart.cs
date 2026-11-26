using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;

// Remet le joueur à son point de départ quand la scène démarre (et donc aussi après "Recommencer").
// À placer sur "XR Origin Hands (XR Rig)".
// Le point de départ = la position et la direction (flèche bleue) du XR Origin dans la scène.
//
// Pourquoi : la position de la tête (casque ou simulateur) est gardée quand la scène se recharge.
// Sans ce script, le joueur réapparaît décalé, parfois hors de la salle, et tombe.
[RequireComponent(typeof(XROrigin))]
public class PointDeDepart : MonoBehaviour
{
    Vector3 positionDepart;
    Vector3 directionDepart;

    void Awake()
    {
        positionDepart = transform.position;
        directionDepart = transform.forward;
    }

    IEnumerator Start()
    {
        Replacer();
        // Deuxième passage, le temps que le casque donne la vraie position de la tête.
        yield return new WaitForSeconds(0.2f);
        Replacer();
    }

    public void Replacer()
    {
        XROrigin origin = GetComponent<XROrigin>();
        if (origin.Camera == null) return;
        Transform cam = origin.Camera.transform;

        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Tourner : le regard prend la direction de la flèche bleue de départ.
        Vector3 regard = cam.forward;
        regard.y = 0f;
        Vector3 cible = directionDepart;
        cible.y = 0f;
        if (regard.sqrMagnitude > 0.001f && cible.sqrMagnitude > 0.001f)
            origin.RotateAroundCameraUsingOriginUp(Vector3.SignedAngle(regard, cible, Vector3.up));

        // Déplacer : la tête revient au-dessus du point de départ, les pieds au niveau du sol.
        Vector3 tete = cam.position;
        transform.position += new Vector3(
            positionDepart.x - tete.x,
            positionDepart.y - transform.position.y,
            positionDepart.z - tete.z);

        if (cc != null) cc.enabled = true;
    }
}
