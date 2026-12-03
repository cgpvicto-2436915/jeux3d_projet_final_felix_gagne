using System;
using UnityEngine;

public class TableChevet : MonoBehaviour
{
    [SerializeField]
    private Statue statue;

    [SerializeField]
    private Animator animateur;

    [SerializeField]
    private AudioSource audioTirroir;

    /// <summary>
    /// 
    /// </summary>
    private void Start()
    {
        statue.ouvrir += Animation;
    }

    /// <summary>
    /// Ouvrir ou fermer le tirroir
    /// </summary>
    /// <param name="ouvert">Ouvrir ou fermer le tirroir</param>
    private void Animation(bool ouvert)
    {

        audioTirroir.Play();

        animateur.SetBool("Ouvert",ouvert);
    }

}
