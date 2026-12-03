using UnityEngine;

public class Menus : MonoBehaviour
{
    [SerializeField]
    private GameObject accueil;
    [SerializeField]
    private GameObject instruction;

    private void Start()
    {
        Menu();
    }
    /// <summary>
    /// Passer a la fenetre d'instruction
    /// </summary>
    public void Instruction()
    {
        accueil.SetActive(false);
        instruction.SetActive(true);
    }
    /// <summary>
    /// Passe a la fenetre d'accueil
    /// </summary>
    public void Menu()
    {
        accueil.SetActive(true);
        instruction.SetActive(false);
    }

    /// <summary>
    /// Ferme le jeu
    /// </summary>
    public void Quitter()
    {
        Application.Quit();
    }

    /// <summary>
    /// Commence le jeu
    /// </summary>
    public void Jouer()
    {
        ControleurJeu.Instance.Joueur.ModeUi = false;
        ControleurJeu.Instance.EnJeu = true;
        this.gameObject.SetActive(false);
    }
}
