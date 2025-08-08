using System.Collections;
using System.Collections.Generic;
using UnityEngine;


using UnityEngine;

public class JustStart : MonoBehaviour
{
    public AudioClip audioClip; // Asigna esto en el Inspector
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("No hay AudioSource en este GameObject.");
            return;
        }

        if (audioClip == null)
        {
            Debug.LogError("No se asignó ningún AudioClip.");
            return;
        }

        audioSource.PlayOneShot(audioClip);
    }
}
