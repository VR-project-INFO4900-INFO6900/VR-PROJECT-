using UnityEngine;
using TMPro;
using System;

public class PortUSB : MonoBehaviour
{
    public AudioSource son;
    public TMP_Text affichageBinaire;

    private bool usbInseree = false;

    public void InsererUSB()
    {
        if (usbInseree) return;

        usbInseree = true;

        if (son != null)
        {
            son.Play();
        }

        if (affichageBinaire != null)
        {
            affichageBinaire.text =
                Convert.ToString(GameManager.Instance.codePorte, 2);
        }

        GameManager.Instance.TerminerEnigme(2);
    }
}