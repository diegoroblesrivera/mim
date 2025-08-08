using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIInstrucciones : MonoBehaviour
{
    public GameObject flechaPrefab;
    public Transform panelInstrucciones;
    public Sprite avanzarSprite;
    public Sprite saltarSprite;

    private List<Accion> instrucciones = new List<Accion>();

    public void AgregarAccion(Accion accion)
    {
        instrucciones.Add(accion);

        GameObject flecha = Instantiate(flechaPrefab, panelInstrucciones);
        Image imagen = flecha.GetComponent<Image>();

        if (accion == Accion.Avanzar)
            imagen.sprite = avanzarSprite;
        else
            imagen.sprite = saltarSprite;
    }
}
