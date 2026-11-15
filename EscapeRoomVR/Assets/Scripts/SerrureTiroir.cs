using UnityEngine;

public class SerrureTiroir : MonoBehaviour
{
    public Transform tiroir;
    public float distanceOuverture = 0.3f;
    public AudioSource son;

    private bool ouvert = false;

    public void OuvrirTiroir()
    {
        if (ouvert) return;

        ouvert = true;

        tiroir.localPosition += new Vector3(0f, 0f, distanceOuverture);

        if (son != null)
        {
            son.Play();
        }

        GameManager.Instance.TerminerEnigme(1);
    }

    [ContextMenu("Test : Ouvrir le tiroir")]
void TestOuvrirTiroir()
{
    OuvrirTiroir();
}
}
