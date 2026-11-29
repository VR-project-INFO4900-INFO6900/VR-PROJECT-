using System.Collections;
using UnityEngine;

// Énigme 1 (Mariama) : la serrure du tiroir.
// Quand la clé ouvre la serrure, le tiroir glisse vers l'extérieur et le son joue.
// Le mouvement est réglé sur le son D213_Tiroir_Ouverture.wav :
// déclic de la serrure, glissement sur les rails, puis butée en fin de course.
public class SerrureTiroir : MonoBehaviour
{
    public Transform tiroir;
    public float distanceOuverture = 0.3f;
    public AudioSource son;

    [Header("Mouvement (réglé sur le son du tiroir)")]
    [Tooltip("Temps entre le déclic de la serrure et le début du glissement, en secondes.")]
    public float delaiAvantGlissement = 0.18f;

    [Tooltip("Durée du glissement jusqu'à la butée, en secondes.")]
    public float dureeGlissement = 0.65f;

    private bool ouvert = false;

    public void OuvrirTiroir()
    {
        if (ouvert) return;

        ouvert = true;

        if (son != null)
        {
            son.Play();
        }

        StartCoroutine(Glisser());

        GameManager.Instance.TerminerEnigme(1);
    }

    IEnumerator Glisser()
    {
        yield return new WaitForSeconds(delaiAvantGlissement);

        Vector3 depart = tiroir.localPosition;
        Vector3 arrivee = depart + new Vector3(0f, 0f, distanceOuverture);
        float temps = 0f;

        while (temps < dureeGlissement)
        {
            temps += Time.deltaTime;
            float u = Mathf.Clamp01(temps / dureeGlissement);
            // Ralentit un peu en fin de course mais garde de la vitesse : le tiroir tape la butée.
            float p = u * (1.4f - 0.4f * u);
            tiroir.localPosition = Vector3.LerpUnclamped(depart, arrivee, p);
            yield return null;
        }

        tiroir.localPosition = arrivee;
    }

    [ContextMenu("Test : Ouvrir le tiroir")]
    void TestOuvrirTiroir()
    {
        OuvrirTiroir();
    }
}
