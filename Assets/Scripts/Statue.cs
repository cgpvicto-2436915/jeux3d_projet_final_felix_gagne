using System;
using UnityEngine;

public class Statue : MonoBehaviour, IInteragir
{
    [SerializeField]
    private Animator animateur;

    private bool ouvert;

    public event Action<bool> ouvrir;

    private void Start()
    {
        ouvert = false;
    }

    /// <summary>
    /// lance un event que la statue est pencher
    /// </summary>
    public void Interagir()
    {
        ouvert = !ouvert;
        animateur.SetBool("Ouvert", ouvert);
        ouvrir?.Invoke(ouvert);
    }
}
