using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public Transform conejo;
    public Animator animator;

    public float velocidadMovimiento = 1.3f;
    public float delayEntreAcciones = 0.8f;

    private int posicionActual = 0;

    public List<Accion> instrucciones = new List<Accion>();

    private bool ejecutandoSecuencia = false;

    public GameObject flechaPrefab;
    public Transform panelInstrucciones;
    public Sprite avanzarSprite;
    public Sprite saltarSprite;
    public AudioClip sonidoSalto;
    public AudioClip sonidoWin;
    public AudioClip sonidoLose;

    private AudioSource audioSource;

    public AudioSource audioMusica;

    private List<GameObject> flechasInstanciadas = new List<GameObject>();
    public GameObject casillaPrefab;
    public Transform contenedorCasillas;
    public int cantidadCasillas = 4;

    private List<Transform> listaCasillas = new List<Transform>();
    public Transform[] Casillas => listaCasillas.ToArray();
    public List<int> casillasNoSolidas = new List<int>();
    public GameObject panelVictoria;

    private bool ejeHorizontalBloqueado = false;
    private bool ejeVerticalBloqueado = false;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        GenerarCasillas();
        Debug.Log("sonidoSalto es: " + sonidoSalto);
    }

void Update()
{
    if (!ejecutandoSecuencia)
    {

        // Joystick: D-Pad (ejes)
        float ejeH = Input.GetAxisRaw("Horizontal");
        float ejeV = Input.GetAxisRaw("Vertical");

        // Horizontal
        if (!ejeHorizontalBloqueado)
        {
            if (ejeH == 1f)
            {
                instrucciones.Add(Accion.Avanzar);
                MostrarFlechaUI(Accion.Avanzar);
                Debug.Log("Agregada instrucción: AVANZAR (Joystick)");
                ejeHorizontalBloqueado = true;
            }
        }
        if (ejeH == 0f)
            ejeHorizontalBloqueado = false;

        // Vertical
        if (!ejeVerticalBloqueado)
        {
            if (ejeV == 1f)
            {
                instrucciones.Add(Accion.Saltar);
                MostrarFlechaUI(Accion.Saltar);
                Debug.Log("Agregada instrucción: SALTAR (Joystick)");
                ejeVerticalBloqueado = true;
            }
        }
        if (ejeV == 0f)
            ejeVerticalBloqueado = false;

        // Ejecutar (Espacio o Círculo)
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton1))
        {
            EjecutarInstrucciones();
        }

        // Quitar última (Backspace o X)
        if (Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.JoystickButton2))
        {
            QuitarUltimaInstruccion();
        }
    }

    // Reiniciar (R o Start)
    if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.JoystickButton9))
    {
        ReiniciarNivel();
    }
}


    void QuitarUltimaInstruccion()
    {
        if (instrucciones.Count > 0)
        {
            instrucciones.RemoveAt(instrucciones.Count - 1);

            GameObject ultimaFlecha = flechasInstanciadas[flechasInstanciadas.Count - 1];
            flechasInstanciadas.RemoveAt(flechasInstanciadas.Count - 1);
            Destroy(ultimaFlecha);
        }
    }



    public void EjecutarInstrucciones()
    {
        posicionActual = 0;
        ejecutandoSecuencia = true;
        StartCoroutine(EjecutarSecuencia());
    }

    IEnumerator EjecutarSecuencia()
    {
        for (int i = 0; i < instrucciones.Count; i++)
        {
            Accion accion = instrucciones[i];

            for (int j = 0; j < flechasInstanciadas.Count; j++)
            {
                Image img = flechasInstanciadas[j].GetComponent<Image>();
                if (j < i)
                    img.color = Color.yellow;
                else if (j == i)
                    img.color = new Color(1f, 1f, 0f, 1f);
                else
                    img.color = Color.white;
            }

            if (i < flechasInstanciadas.Count)
            {
                StartCoroutine(ResaltarFlecha(flechasInstanciadas[i]));
            }

            int avance = (accion == Accion.Avanzar) ? 1 : 2;
            int nuevaPos = posicionActual + avance;

            if (nuevaPos >= listaCasillas.Count)
                nuevaPos = listaCasillas.Count - 1;

            Vector3 destino = listaCasillas[nuevaPos].position;

            if (accion == Accion.Avanzar || accion == Accion.Saltar)
            {
                audioSource.PlayOneShot(sonidoSalto);
                animator.Play("salta");
            }

            float duracion = 0.5f;
            float tiempo = 0f;
            Vector3 origen = conejo.position;
            float alturaMax = (accion == Accion.Saltar) ? 2.0f : 1.0f;

            while (tiempo < duracion)
            {
                float t = tiempo / duracion;
                Vector3 pos = Vector3.Lerp(origen, destino, t);
                float altura = alturaMax * Mathf.Sin(Mathf.PI * t);
                pos.y += altura;
                conejo.position = pos;

                tiempo += Time.deltaTime;
                yield return null;
            }

            conejo.position = destino;
            posicionActual = nuevaPos;

            if (!CasillaEsSolida(nuevaPos))
            {
                yield return new WaitForSeconds(0.3f);

                if (audioMusica != null)
                    audioMusica.Stop();

                audioSource.PlayOneShot(sonidoLose);

                animator.Play("muerte");
                yield return new WaitForSeconds(1f);

                conejo.gameObject.SetActive(false);
                ejecutandoSecuencia = false;
                yield break;
            }

            animator.Play("conejo");
            yield return new WaitForSeconds(delayEntreAcciones);
        }

        ejecutandoSecuencia = false;

        if (audioMusica != null)
            audioMusica.Stop();

        audioSource.PlayOneShot(sonidoWin);
        // Mostrar el panel de victoria
        if (panelVictoria != null)
            panelVictoria.SetActive(true);
    }

    IEnumerator ResaltarFlecha(GameObject flecha)
    {
        Image img = flecha.GetComponent<Image>();
        Color originalColor = img.color;
        Vector3 originalScale = flecha.transform.localScale;

        float tiempo = 0f;
        float duracion = 0.3f;

        while (tiempo < duracion)
        {
            float t = Mathf.PingPong(tiempo * 5f, 1f);
            img.color = Color.Lerp(Color.yellow, Color.white, t);
            flecha.transform.localScale = Vector3.Lerp(originalScale, originalScale * 1.3f, t);

            tiempo += Time.deltaTime;
            yield return null;
        }

        img.color = originalColor;
        flecha.transform.localScale = originalScale;
    }

    bool CasillaEsSolida(int indice)
    {
        if (indice >= listaCasillas.Count) return false;

        Casilla c = listaCasillas[indice].GetComponent<Casilla>();
        return c != null && c.esSolida;
    }

    public void ReiniciarNivel()
    {
        StopAllCoroutines();

        instrucciones.Clear();
        posicionActual = 0;

        // 🔥 Destruir las casillas anteriores
        foreach (Transform casilla in listaCasillas)
        {
            if (casilla != null)
            {
                Destroy(casilla.gameObject);
            }
        }

        listaCasillas.Clear();

        // 🎲 Volver a generar casillas
        GenerarCasillas();

        // 🎯 Reiniciar conejo
        conejo.position = listaCasillas[0].position + new Vector3(0, 0.2f, 0);
        conejo.gameObject.SetActive(true);

        // 🎵 Música y animación
        if (audioMusica != null)
            audioMusica.Play();

        animator.Play("conejo");

        // 🎯 Flechas UI
        ejecutandoSecuencia = false;
        flechasInstanciadas.Clear();
        foreach (Transform child in panelInstrucciones)
        {
            Destroy(child.gameObject);
        }
        if (panelVictoria != null)
        panelVictoria.SetActive(false);
    }



    void MostrarFlechaUI(Accion accion)
    {
        GameObject flecha = Instantiate(flechaPrefab, panelInstrucciones);
        Image img = flecha.GetComponent<Image>();

        if (accion == Accion.Avanzar)
            img.sprite = avanzarSprite;
        else
            img.sprite = saltarSprite;

        flechasInstanciadas.Add(flecha);
    }

       void GenerarCasillas()
    {
        foreach (Transform hijo in contenedorCasillas)
        {
            Destroy(hijo.gameObject);
        }
        if (cantidadCasillas < 4)
        {
            Debug.LogError("cantidadCasillas demasiado baja. Debe ser >= 4.");
            return;
        }

        int intentos = 0;
        int maxIntentos = 20;

        casillasNoSolidas.Clear();
        while (casillasNoSolidas.Count < 2 && intentos < maxIntentos)
        {
            int index = Random.Range(1, cantidadCasillas - 1);

            if (!casillasNoSolidas.Contains(index) &&
                (casillasNoSolidas.Count == 0 || Mathf.Abs(index - casillasNoSolidas[0]) > 1))
            {
                casillasNoSolidas.Add(index);
            }

            intentos++;
        }

        if (casillasNoSolidas.Count < 2)
        {
            Debug.LogWarning("No se pudo generar suficientes casillas no sólidas no contiguas. Usando valores por defecto.");
            casillasNoSolidas.Clear();
            casillasNoSolidas.Add(1); // fallback
            casillasNoSolidas.Add(cantidadCasillas - 2); // fallback
        }

        listaCasillas.Clear();

        for (int i = 0; i < cantidadCasillas; i++)
        {
            GameObject nuevaCasilla = Instantiate(casillaPrefab, contenedorCasillas);
            nuevaCasilla.transform.localPosition = new Vector3(i * 2f, 0f, 0f);
            nuevaCasilla.name = "Casilla " + i;

            Casilla scriptCasilla = nuevaCasilla.GetComponent<Casilla>();
            if (scriptCasilla != null)
            {
                scriptCasilla.esSolida = !casillasNoSolidas.Contains(i);

                SpriteRenderer sr = nuevaCasilla.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.enabled = scriptCasilla.esSolida;
                }
            }

            listaCasillas.Add(nuevaCasilla.transform);
        }

        conejo.position = listaCasillas[0].position + new Vector3(0, 0.2f, 0);
    }

}
