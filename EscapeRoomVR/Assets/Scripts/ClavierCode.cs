using UnityEngine;
using TMPro;

public class ClavierCode : MonoBehaviour
{
    public TMP_Text affichage;
    public AudioSource sonValide;
    public AudioSource sonErreur;
    public AudioSource sonClic;

    private bool enigmeTerminee = false;
    private string codeSaisi = "";

    public void AjouterChiffre(string chiffre)
    {
        if (enigmeTerminee) return;
        if (sonClic != null) sonClic.Play();

        codeSaisi += chiffre;
        affichage.text = codeSaisi;
        affichage.color = Color.white;
    }

    public void Effacer()
    {
        if (enigmeTerminee) return;
        if (sonClic != null) sonClic.Play();

        codeSaisi = "";
        affichage.text = "ENTRER LE CODE";
        affichage.color = Color.white;
    }

    public void Valider()
    {
        if (enigmeTerminee) return;
        if (sonClic != null) sonClic.Play();

        if (int.TryParse(codeSaisi, out int code) &&
            code == GameManager.Instance.codePorte &&
            GameManager.Instance.Etat == EtatJeu.Enigme3) // #2 : refusé avant l'énigme 3
        {
            affichage.color = Color.green;
            sonValide.Play();

            enigmeTerminee = true;
            GameManager.Instance.TerminerEnigme(3);
        }
        else
        {
            affichage.color = Color.red;
            sonErreur.Play();
        }
    }
}