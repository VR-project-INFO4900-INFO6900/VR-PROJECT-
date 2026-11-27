using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// #6 Audio 3D : indice sonore pour trouver la clé cachée.
// La clé émet un petit son régulier, en 3D : on l'entend seulement de près,
// et il vient de l'endroit où elle est cachée.
// Le son joue pendant l'énigme 1 et s'arrête dès que le joueur attrape la clé.
// À placer sur l'objet "cle" (celui qui a le XR Grab Interactable).
[RequireComponent(typeof(AudioSource))]
public class IndiceSonore : MonoBehaviour
{
    [Tooltip("Son court joué à intervalle régulier.")]
    public AudioClip son;

    [Tooltip("Temps entre deux sons, en secondes.")]
    public float intervalle = 2.5f;

    [Range(0f, 1f)]
    public float volume = 0.6f;

    [Tooltip("Au-delà de cette distance (en mètres), on n'entend plus rien.")]
    public float porteeMax = 4f;

    AudioSource source;
    XRGrabInteractable grab;
    bool trouvee;
    Coroutine boucle;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 1f;                        // 3D
        source.rolloffMode = AudioRolloffMode.Linear;    // silence complet au-delà de porteeMax
        source.minDistance = 0.3f;
        source.maxDistance = porteeMax;
        source.dopplerLevel = 0f;

        grab = GetComponent<XRGrabInteractable>();
        if (grab != null) grab.selectEntered.AddListener(QuandAttrapee);
    }

    void Start()
    {
        GameManager.Instance.EtatChange += MettreAJour;
        MettreAJour(GameManager.Instance.Etat);
    }

    void OnDestroy()
    {
        if (grab != null) grab.selectEntered.RemoveListener(QuandAttrapee);
        if (GameManager.Instance != null) GameManager.Instance.EtatChange -= MettreAJour;
    }

    void MettreAJour(EtatJeu etat)
    {
        bool doitJouer = etat == EtatJeu.Enigme1 && !trouvee;
        if (doitJouer && boucle == null) boucle = StartCoroutine(Boucle());
        else if (!doitJouer && boucle != null) { StopCoroutine(boucle); boucle = null; }
    }

    IEnumerator Boucle()
    {
        while (true)
        {
            if (son != null) source.PlayOneShot(son, volume);
            yield return new WaitForSeconds(intervalle);
        }
    }

    void QuandAttrapee(SelectEnterEventArgs args)
    {
        trouvee = true;
        MettreAJour(GameManager.Instance.Etat);
    }

#if UNITY_EDITOR
    // Quand on ajoute le script, un son du projet est mis par défaut.
    void Reset()
    {
        son = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/VRTemplateAssets/Audio/Button_14_hover.wav");
    }
#endif
}
