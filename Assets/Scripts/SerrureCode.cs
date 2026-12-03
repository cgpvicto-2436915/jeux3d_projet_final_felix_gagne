using System;
using System.Collections;
using TMPro;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClavierCode : MonoBehaviour, IInteragir
{
    private string codeSaisi;

    private string bonCode;
    private bool verrouiller;

    [SerializeField]
    private GameObject ui;

    [SerializeField]
    private TextMeshProUGUI texteCode;

    [SerializeField]
    private Joueur joueur;

    [SerializeField]
    private Porte porte;

    [SerializeField]
    private AudioSource audioBip;
    [SerializeField]
    private AudioSource audioAccess;

    private void Start()
    {
        ui.gameObject.SetActive(false);
        bonCode = ControleurJeu.Instance.CodePorteSortie;
        codeSaisi = "";
        AfficherCode();
        verrouiller = false;
    }

    private void OnDestroy()
    {
        if(ControleurJeu.Instance == null)
        {
            return;
        }
    }

    /// <summary>
    /// Affiche le code saisi sur le clavier a code.
    /// </summary>
    public void AfficherCode()
    {
        if (verrouiller) { return; }
        //Source : https://discussions.unity.com/t/changing-color-of-textmeshpro-in-code/804006/2
        texteCode.color = Color.white;

        string codeAfficher = "";
 
        for (int i = 0; i < bonCode.Length; i++) {
            if(codeSaisi.Length > i)
            {
                codeAfficher += codeSaisi[i] + " ";
            }
            else
            {
                codeAfficher+= "_ ";
            }
            
        }
        texteCode.SetText(codeAfficher);
    }

    /// <summary>
    /// Ajoute le chiffre au code saisi. 
    /// </summary>
    /// <param name="chiffre">le chiffre a ajouter</param>
    public void AjouterChiffre(string chiffre)
    {
        audioBip.time = 0.3f;
        audioBip.Play();


        if (verrouiller) { return; }

        if (codeSaisi.Length <bonCode.Length)
        {
            codeSaisi += chiffre;
        }
        
        AfficherCode();
    }

    /// <summary>
    /// Verifie si le code est correct
    /// </summary>
    public void Valider()
    {
        audioBip.time = 0.3f;
        audioBip.Play();
        verrouiller =true;
        if(codeSaisi == bonCode)
        { 
            
            StartCoroutine(SuccesCoroutine());
        }
        else
        {
            StartCoroutine(ErreurCoroutine());
        }
    }

    /// <summary>
    /// Affiche une erreur sur le clavier a code.
    /// Qui flash 3 fois.
    /// Empeche de pouvoir entrer des données pendant l'erreur.
    /// </summary>
    /// <returns></returns>
    private IEnumerator ErreurCoroutine()
    {
        texteCode.color = Color.red;
        for (int i = 0;i < 3; i++)
        {
            codeSaisi = "";
            texteCode.SetText("ERREUR!");

            yield return new WaitForSeconds(0.75f);
            texteCode.SetText("");
            yield return new WaitForSeconds(0.75f);
        }
        verrouiller = false;
        AfficherCode();
    }

    /// <summary>
    /// Affiche le code en vert, et attend un peu 
    /// avant de faire la victoire(Ouvrir la porte).
    /// </summary>
    /// <returns></returns>
    private IEnumerator SuccesCoroutine()
    {
        texteCode.color = Color.green;
        yield return new WaitForSeconds(1f);
        fermer();
        audioAccess.Play();
        yield return new WaitForSeconds(1f);
        porte.Ouvrir();
        ControleurJeu.Instance.Joueur.musique.victoire();

    }

    /// <summary>
    /// Ferme la fenetre du clavier a code
    /// </summary>
    public void fermer()
    {
        codeSaisi = "";
        ui.gameObject.SetActive(false);
        joueur.ModeUi = false;
    }

    /// <summary>
    /// Reinitialise le code saisi.
    /// </summary>
    public void Supprimer()
    {
        audioBip.time = 0.3f;
        audioBip.Play();
        if (verrouiller) { return; }
        codeSaisi = "";
        AfficherCode();
        
    }

    /// <summary>
    /// Ouvre la fenetre du clavier a code.
    /// </summary>
    public void Interagir()
    {
        ui.gameObject.SetActive(true);
        AfficherCode();
        joueur.ModeUi = true;
    }
}
