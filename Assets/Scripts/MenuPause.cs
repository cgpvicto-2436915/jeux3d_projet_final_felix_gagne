using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuPause : MonoBehaviour
{
    [SerializeField]
    private GameObject ui;
    private InputAction action;

    private void Start()
    {
        action = ControleurJeu.Instance.Controles.actions.FindAction("Pause");
        action.performed += Pause;
        ui.SetActive(false);
    }
    private void OnDestroy()
    {
        if (action == null){
            return;
        }
        action.performed -= Pause;
    }

    public void Pause(InputAction.CallbackContext contexte)
    {
        ControleurJeu.Instance.Joueur.ModeUi = true;
        Time.timeScale = 0f;
        ui.SetActive(true);
    }

    public void Quitter()
    {
        Application.Quit();
    }

    public void Rejouer()
    {
        Time.timeScale = 1.0f;
        //source : https://stackoverflow.com/questions/65851443/how-do-i-restart-the-scene-that-im-currently-in-through-script-in-unity-2d-so
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Reprendre()
    {
        //source : https://gamedevbeginner.com/the-right-way-to-pause-the-game-in-unity/
        ControleurJeu.Instance.Joueur.ModeUi = false;
        Time.timeScale = 1.0f;
        ui.SetActive(false);
    }
}
