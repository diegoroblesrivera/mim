using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelController : MonoBehaviour
{
    public GameObject flechaPrefab;
    public Transform panelInstrucciones;

    public Sprite spriteIzquierda;
    public Sprite spriteArriba;
    public Sprite spriteDerecha;
    public Sprite spriteAbajo; // NUEVO: Sprite para abajo

    public Transform robot;
    public float velocidadMovimiento = 2f;
    public LayerMask capaParedes;

    private List<AccionesRobot> acciones = new List<AccionesRobot>();
    private List<GameObject> flechasInstanciadas = new List<GameObject>();
    private bool ejecutando = false;
    public GameObject panelVictoria;

    private bool detenerEjecucion = false;
    private Vector3 posicionInicialRobot;

    public Rigidbody2D rb;
    [SerializeField] public AudioSource fuenteSonido;
    [SerializeField] public AudioClip sonidoChoque;

    public AudioClip sonidoWin;
    public List<GameObject> flechasUI; // Asegúrate de asignarlas en el orden correcto

    private bool ejeHorizontalBloqueado = false;
    private bool ejeVerticalBloqueado = false;



    public enum AccionesRobot
    {
        Izquierda,
        Arriba,
        Derecha,
        Abajo
    }

    void Start()
    {
        posicionInicialRobot = robot.position;
        rb = robot.GetComponent<Rigidbody2D>();
    }

void Update()
{
    if (!ejecutando)
    {
        // Quitar acción (X en control o Backspace en teclado)
        if (Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.JoystickButton2))
        {
            QuitarUltimaAccion();
        }

        // Joystick: D-Pad (Ejes)
        float ejeH = Input.GetAxisRaw("Horizontal");
        float ejeV = Input.GetAxisRaw("Vertical");

        if (!ejeHorizontalBloqueado)
        {
            if (ejeH == -1f)
            {
                AgregarAccion(AccionesRobot.Izquierda);
                ejeHorizontalBloqueado = true;
            }
            else if (ejeH == 1f)
            {
                AgregarAccion(AccionesRobot.Derecha);
                ejeHorizontalBloqueado = true;
            }
        }
        if (ejeH == 0f)
        {
            ejeHorizontalBloqueado = false;
        }

        if (!ejeVerticalBloqueado)
        {
            if (ejeV == 1f)
            {
                AgregarAccion(AccionesRobot.Arriba);
                ejeVerticalBloqueado = true;
            }
            else if (ejeV == -1f)
            {
                AgregarAccion(AccionesRobot.Abajo);
                ejeVerticalBloqueado = true;
            }
        }
        if (ejeV == 0f)
        {
            ejeVerticalBloqueado = false;
        }

        // Ejecutar secuencia (espacio o Círculo)
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton1))
        {
            StartCoroutine(EjecutarSecuencia());
        }
    }

    // Reiniciar nivel (R o Start)
    if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.JoystickButton9))
    {
        ReiniciarNivel();
    }
}



    public void AgregarAccion(AccionesRobot accion)
    {
        acciones.Add(accion);
        MostrarFlechaUI(accion);
    }

    void MostrarFlechaUI(AccionesRobot accion)
    {
        GameObject flecha = Instantiate(flechaPrefab, panelInstrucciones);
        Image img = flecha.GetComponent<Image>();

        switch (accion)
        {
            case AccionesRobot.Izquierda:
                img.sprite = spriteIzquierda;
                break;
            case AccionesRobot.Arriba:
                img.sprite = spriteArriba;
                break;
            case AccionesRobot.Derecha:
                img.sprite = spriteDerecha;
                break;
            case AccionesRobot.Abajo:
                img.sprite = spriteAbajo; // NUEVO: Mostrar flecha hacia abajo
                break;
        }

        flechasInstanciadas.Add(flecha);
    }

    IEnumerator EjecutarSecuencia()
    {
        ejecutando = true;

        int i = 0;
        foreach (AccionesRobot accion in acciones)
        {
            if (detenerEjecucion)
                yield break;

            // Resaltar la flecha correspondiente
            if (i < flechasUI.Count)
                StartCoroutine(ResaltarFlecha(flechasUI[i]));

            yield return MoverHastaPared(accion);

            if (detenerEjecucion)
                yield break;

            yield return new WaitForSeconds(0.2f);

            i++; // avanzar al siguiente índice
        }

        ejecutando = false;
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


    IEnumerator MoverHastaPared(AccionesRobot accion)
    {
        Vector2 direccion = Vector2.zero;

        switch (accion)
        {
            case AccionesRobot.Izquierda: direccion = Vector2.left; break;
            case AccionesRobot.Arriba: direccion = Vector2.up; break;
            case AccionesRobot.Derecha: direccion = Vector2.right; break;
            case AccionesRobot.Abajo: direccion = Vector2.down; break;
        }

        while (!HayParedDelante(direccion))
        {
            if (detenerEjecucion)
                yield break;

            Vector2 nuevaPos = rb.position + direccion * velocidadMovimiento * Time.deltaTime;
            rb.MovePosition(nuevaPos);
            yield return null;
        }
    }


    bool HayParedDelante(Vector2 direccion)
    {
        float distanciaChequeo = velocidadMovimiento * Time.deltaTime + 0.01f;
        Vector2 tamañoRobot = rb.GetComponent<Collider2D>().bounds.size;

        RaycastHit2D hit = Physics2D.BoxCast(
            rb.position,
            tamañoRobot,
            0f,
            direccion,
            distanciaChequeo,
            capaParedes
        );

        Debug.DrawRay(rb.position, direccion * distanciaChequeo, Color.red);

        if (hit.collider != null)
        {
            if (CameraShake.instancia != null)
                StartCoroutine(CameraShake.instancia.Sacudir(0.1f, 0.15f));

            if (fuenteSonido != null && sonidoChoque != null)
                fuenteSonido.PlayOneShot(sonidoChoque);
            StartCoroutine(Rebote(direccion * -0.05f)); // se empuja levemente hacia atrás


            return true;
        }

        return false;
    }
    IEnumerator Rebote(Vector2 retroceso)
    {
        rb.MovePosition(rb.position + retroceso);
        yield return null;
    }



    public void LimpiarAcciones()
    {
        acciones.Clear();
        foreach (GameObject flecha in flechasInstanciadas)
            Destroy(flecha);
        flechasInstanciadas.Clear();
    }

    public void MostrarVictoria()
    {
        panelVictoria.SetActive(true);
        detenerEjecucion = true;
    }

    public void ReiniciarNivel()
    {
        panelVictoria.SetActive(false);
        robot.position = posicionInicialRobot;
        acciones.Clear();

        foreach (GameObject flecha in flechasInstanciadas)
            Destroy(flecha);
        flechasInstanciadas.Clear();

        ejecutando = false;
        detenerEjecucion = false;
    }

public void QuitarUltimaAccion()
{
    if (acciones.Count > 0)
    {
        // Quitar la última acción de la lista
        acciones.RemoveAt(acciones.Count - 1);

        // Quitar y destruir la última flecha UI
        GameObject ultimaFlecha = flechasInstanciadas[flechasInstanciadas.Count - 1];
        flechasInstanciadas.RemoveAt(flechasInstanciadas.Count - 1);
        Destroy(ultimaFlecha);
    }
}




}
