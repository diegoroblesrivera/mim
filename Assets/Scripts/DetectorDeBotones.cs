using UnityEngine;

public class DetectorDeBotones : MonoBehaviour
{
    void Update()
    {
        // Revisa botones del 0 al 19 (ajustable)
        for (int i = 0; i < 20; i++)
        {
            if (Input.GetKeyDown("joystick button " + i))
            {
                Debug.Log("Presionaste: joystick button " + i);
            }
        }

        // Detección de ejes (si los usás)
        float ejeX = Input.GetAxis("Horizontal");
        float ejeY = Input.GetAxis("Vertical");

        if (Mathf.Abs(ejeX) > 0.1f || Mathf.Abs(ejeY) > 0.1f)
        {
            Debug.Log("Eje Horizontal: " + ejeX + " | Eje Vertical: " + ejeY);
        }
    }
}
