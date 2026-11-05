using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Les étapes de la partie, dans l'ordre où elles s'enchaînent.
public enum EtatJeu { Accueil, Enigme1, Enigme2, Enigme3, Victoire, Echec }

// Chef d'orchestre de la partie : il connaît l'état du jeu, fait descendre le minuteur
// et garde le code de la porte. Les autres scripts passent toujours par
// GameManager.Instance (on ne le glisse jamais dans le champ d'un prefab).
//
// Exemple : une énigme résolue appelle GameManager.Instance.TerminerEnigme(1),
// et un écran qui veut réagir s'abonne à GameManager.Instance.EtatChange.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Tooltip("Durée de la partie en secondes (600 = 10 minutes).")]
    public float dureePartie = 600f;

    [Tooltip("Code à taper sur le pavé de la porte. Affiché en binaire sur l'ordinateur (42 = 101010).")]
    public int codePorte = 42;

    public EtatJeu Etat { get; private set; } = EtatJeu.Accueil;
    public float TempsRestant { get; private set; }

    // Le code en binaire, pour l'écran de l'ordinateur (énigme 2 -> 3).
    public string CodeBinaire => Convert.ToString(codePorte, 2);

    // Vrai pendant les 3 énigmes : c'est là que le minuteur tourne.
    public bool PartieEnCours => Etat == EtatJeu.Enigme1 || Etat == EtatJeu.Enigme2 || Etat == EtatJeu.Enigme3;

    // Prévient les autres scripts (écrans, sons...) à chaque changement d'état.
    public event Action<EtatJeu> EtatChange;

    void Awake()
    {
        // Un seul GameManager par scène : un deuxième se supprime et le signale.
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Deux GameManager dans la scène : celui de « " + name + " » est supprimé.");
            Destroy(gameObject);
            return;
        }
        Instance = this;
        TempsRestant = dureePartie;
        Debug.Log("État du jeu : " + Etat + " (code de la porte : " + codePorte + " = " + CodeBinaire + " en binaire)");
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Update()
    {
        if (!PartieEnCours) return;

        TempsRestant -= Time.deltaTime;
        if (TempsRestant <= 0f)
        {
            TempsRestant = 0f;
            ChangerEtat(EtatJeu.Echec);
        }
    }

    // Appelé par le bouton Commencer de l'écran d'accueil.
    public void DemarrerPartie()
    {
        if (Etat != EtatJeu.Accueil) return;
        TempsRestant = dureePartie;
        ChangerEtat(EtatJeu.Enigme1);
    }

    // Appelé par chaque énigme quand elle est résolue. Une énigme résolue
    // dans le désordre (par exemple la 3 pendant la 1) est ignorée.
    public void TerminerEnigme(int numero)
    {
        if (numero == 1 && Etat == EtatJeu.Enigme1) ChangerEtat(EtatJeu.Enigme2);
        else if (numero == 2 && Etat == EtatJeu.Enigme2) ChangerEtat(EtatJeu.Enigme3);
        else if (numero == 3 && Etat == EtatJeu.Enigme3) ChangerEtat(EtatJeu.Victoire);
        else Debug.Log("Énigme " + numero + " ignorée : l'état actuel est " + Etat + ".");
    }

    // Recharge la scène pour rejouer depuis l'accueil.
    // La scène doit être dans la Scene List de File > Build Profiles.
    public void Recommencer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ChangerEtat(EtatJeu nouvelEtat)
    {
        Etat = nouvelEtat;
        Debug.Log("État du jeu : " + nouvelEtat + " (temps restant : " + FormaterTemps(TempsRestant) + ")");
        EtatChange?.Invoke(nouvelEtat);
    }

    static string FormaterTemps(float secondes)
    {
        int s = Mathf.CeilToInt(secondes);
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }

    // --- Tests sans les autres scripts : en Play, clic droit sur le composant GameManager
    // dans l'Inspector (ou les trois points), puis choisir une commande « Test ». ---

    [ContextMenu("Test : Démarrer la partie")]
    void TestDemarrer() => DemarrerPartie();

    [ContextMenu("Test : Résoudre l'énigme en cours")]
    void TestResoudreEnigme()
    {
        if (Etat == EtatJeu.Enigme1) TerminerEnigme(1);
        else if (Etat == EtatJeu.Enigme2) TerminerEnigme(2);
        else if (Etat == EtatJeu.Enigme3) TerminerEnigme(3);
        else Debug.Log("Aucune énigme en cours (état : " + Etat + ").");
    }

    [ContextMenu("Test : Plus que 5 secondes")]
    void TestPresqueFini()
    {
        if (PartieEnCours) TempsRestant = 5f;
    }

    [ContextMenu("Test : Recommencer")]
    void TestRecommencer() => Recommencer();
}
