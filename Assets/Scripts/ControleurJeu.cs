using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControleurJeu : MonoBehaviour
{
    public static ControleurJeu Instance { get; private set; }


    [field: SerializeField]
    public PlayerInput Controles { get; private set; }

    [field: SerializeField]
    public Joueur Joueur { get; private set; }

    public string CodePorteSortie { get; private set; }

    public float Temps { get; private set;}

    public bool EnJeu;
    [SerializeField]
    private TextMeshPro texteTemps;

    /// <summary>
    /// genere le code pour la porte finale.
    /// </summary>
    private void Awake()
    {
        EnJeu = false;
        for(int i = 0;i<6; i++)
        {
            if (i != 4)
            {
                CodePorteSortie += Random.Range(1,10).ToString();
            }
            else
            {
                CodePorteSortie += Random.Range(2, 10).ToString();//Pour que le four flash au moins deux fois
            }
            
            
        }
        Debug.Log(CodePorteSortie);

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Affiche le temps sur la TV.
    /// </summary>
    private void Update()
    {
        if (EnJeu)
        {
            Temps += Time.deltaTime;
            
            //source temps : https://gamedevbeginner.com/how-to-make-countdown-timer-in-unity-minutes-seconds/
            int minutes = Mathf.FloorToInt(Temps / 60);
            int secondes = Mathf.FloorToInt(Temps % 60);

            texteTemps.text = $"{minutes:00}:{secondes:00}";
        }
    }
}
