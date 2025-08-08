using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake instancia; // Singleton

    void Awake()
    {
        instancia = this;
    }

    public IEnumerator Sacudir(float duracion, float magnitud)
    {
        Vector3 posicionOriginal = transform.localPosition;

        float tiempoPasado = 0f;

        while (tiempoPasado < duracion)
        {
            float x = Random.Range(-1f, 1f) * magnitud;
            float y = Random.Range(-1f, 1f) * magnitud;

            transform.localPosition = posicionOriginal + new Vector3(x, y, 0f);

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = posicionOriginal;
    }
}
