using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotController : MonoBehaviour
{
    public LevelController levelManager; // arrástralo desde el inspector


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Meta"))
        {
            Debug.Log("¡Meta alcanzada!");
            levelManager.MostrarVictoria(); // llama a la función desde el LevelManager
            levelManager.fuenteSonido.PlayOneShot(levelManager.sonidoWin);

        }
    }
}
