using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System.Collections;

[System.Serializable]
public class Ingrediente
{
    public string nombre;
    public Sprite sprite;
}

public class TortaBuilder : MonoBehaviour
{
    [Header("Prefabs y panel")]
    public GameObject ingredientePrefab;
    public Transform panelContenedor;
    public TextMeshProUGUI resultadoTexto;

    [Header("Ingredientes")]
    public List<Ingrediente> ingredientes;

    List<int> secuenciaUsuario = new List<int>();
    List<Ingrediente> ingredientesMezclados = new List<Ingrediente>();

    [Header("Panel donde se construye la torta")]
    public Transform panelTortaConstruida;

    [Header("Resultado Visual")]
    public Sprite tortaBien;
    public Sprite tortaMal;
    public Image imagenResultado;

    [Header("Audio y Clips")]
    public AudioSource audioSource;

    public AudioClip sonidoBien;
    public AudioClip sonidoMal;

    [Header("Tiempo y puntuación")]
    public float tiempoTotal = 30f;
    private float tiempoRestante;
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoPuntaje;
    private int puntaje = 0;
    private bool tiempoActivo = true;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        tiempoRestante = tiempoTotal;
        puntaje = 0;
        ActualizarUI();
        MostrarIngredientes();
    }

        void Update()
    {
        if (tiempoActivo)
        {
            tiempoRestante -= Time.deltaTime;
            if (tiempoRestante <= 0)
            {
                tiempoRestante = 0;
                tiempoActivo = false;
                resultadoTexto.text = "¡Tiempo terminado!";
                resultadoTexto.gameObject.SetActive(true);
                Debug.Log("¡Tiempo terminado!");

                if (imagenResultado != null)
                {
                    imagenResultado.gameObject.SetActive(false);
                }

                return;
            }

            ActualizarUI();
        }
        else
        {
            // Permitir reinicio presionando R si el tiempo ya no está activo
            if (Input.GetKeyDown(KeyCode.R))
            {
                ReiniciarJuego();
                return;
            }
        }

        for (int i = 1; i <= ingredientesMezclados.Count && i <= 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0 + i))
            {
                secuenciaUsuario.Add(i - 1);
                Debug.Log("Seleccionaste: " + i);
            }
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (!tiempoActivo)
                return;

            if (secuenciaUsuario.Count == ingredientes.Count)
            {
                VerificarSecuencia();
            }
            else
            {
                Debug.Log("Secuencia incompleta. Reiniciando secuencia...");
                secuenciaUsuario.Clear();
            }
        }

        // Si el usuario se pasa del número de ingredientes, también reseteamos
        if (secuenciaUsuario.Count > ingredientes.Count)
        {
            Debug.Log("Te pasaste del número de ingredientes. Reiniciando secuencia...");
            secuenciaUsuario.Clear();
        }
    }

    void MostrarIngredientes()
    {
        foreach (Transform t in panelContenedor) Destroy(t.gameObject);

        ingredientesMezclados = new List<Ingrediente>(ingredientes);
        Shuffle(ingredientesMezclados);

        for (int i = 0; i < ingredientesMezclados.Count; i++)
        {
            Ingrediente ing = ingredientesMezclados[i];

            GameObject go = Instantiate(ingredientePrefab, panelContenedor);
            go.transform.localScale = Vector3.one;

            var img = go.GetComponent<Image>();
            img.sprite = ing.sprite;
            img.preserveAspect = true;

            TextMeshProUGUI textoTMP = go.GetComponentInChildren<TextMeshProUGUI>(true);
            if (textoTMP != null)
            {
                textoTMP.text = (i + 1).ToString();
                textoTMP.gameObject.SetActive(true);
            }

            var le = go.GetComponent<LayoutElement>();
            if (le == null) le = go.AddComponent<LayoutElement>();

            switch (ing.nombre.ToLower())
            {
                case "masa":
                    le.preferredWidth = 200;
                    le.preferredHeight = 300;
                    break;
                case "crema":
                    le.preferredWidth = 180;
                    le.preferredHeight = 80;
                    break;
                case "cereza":
                case "frutilla":
                    le.preferredWidth = 60;
                    le.preferredHeight = 60;
                    break;
                default:
                    le.preferredWidth = ing.sprite.texture.width;
                    le.preferredHeight = ing.sprite.texture.height;
                    break;
            }
        }

        secuenciaUsuario.Clear();
        if (imagenResultado != null) imagenResultado.gameObject.SetActive(false);
    }

    void VerificarSecuencia()
    {
        if (!tiempoActivo) return; // ← evita que se instancie nueva torta si el tiempo terminó
        if (secuenciaUsuario.Count != ingredientes.Count)
        {
            resultadoTexto.text = "¡Secuencia incompleta!";
            Debug.Log("¡Secuencia incompleta!");
            return;
        }

        StartCoroutine(MostrarConstruccionAnimadaYVerificar());
    }

    IEnumerator MostrarConstruccionAnimadaYVerificar()
    {
        foreach (Transform t in panelTortaConstruida)
            Destroy(t.gameObject);

        yield return new WaitForSeconds(0.3f);

        for (int i = 0; i < ingredientes.Count; i++)
        {
            Ingrediente ing = ingredientesMezclados[secuenciaUsuario[i]]; // ← cambio aquí

            GameObject go = new GameObject("Ingrediente_" + ing.nombre);
            go.transform.SetParent(panelTortaConstruida, false);

            Image img = go.AddComponent<Image>();
            img.sprite = ing.sprite;
            img.preserveAspect = true;
            img.color = new Color(1, 1, 1, 0);

            LayoutElement le = go.AddComponent<LayoutElement>();

            switch (ing.nombre.ToLower())
            {
                case "masa":
                    le.preferredWidth = 200;
                    le.preferredHeight = 300;
                    break;
                case "crema":
                    le.preferredWidth = 180;
                    le.preferredHeight = 80;
                    break;
                case "cereza":
                case "frutilla":
                    le.preferredWidth = 60;
                    le.preferredHeight = 60;
                    break;
                default:
                    le.preferredWidth = ing.sprite.texture.width;
                    le.preferredHeight = ing.sprite.texture.height;
                    break;
            }

            float tiempo = 0f;
            float duracion = 0.4f;

            while (tiempo < duracion)
            {
                tiempo += Time.deltaTime;
                float alpha = Mathf.Clamp01(tiempo / duracion);
                img.color = new Color(1, 1, 1, alpha);
                yield return null;
            }

            img.color = Color.white;
            yield return new WaitForSeconds(0.2f);
        }

        // Verificación
        bool correcto = true;
        for (int i = 0; i < ingredientes.Count; i++)
        {
            Ingrediente ingUsuario = ingredientesMezclados[secuenciaUsuario[i]];
            Ingrediente ingCorrecto = ingredientes[i];

            if (ingUsuario.nombre != ingCorrecto.nombre)
            {
                correcto = false;
                break;
            }
        }

        if (imagenResultado != null)
        {
            imagenResultado.gameObject.SetActive(true);
            imagenResultado.sprite = correcto ? tortaBien : tortaMal;
        }

        if (correcto)
        {
            imagenResultado.sprite = tortaBien;
            audioSource.PlayOneShot(sonidoBien);
            // resultadoTexto.text = "¡Bien!";
            puntaje++;
        }
        else
        {
            imagenResultado.sprite = tortaMal;
            audioSource.PlayOneShot(sonidoMal);
            // resultadoTexto.text = "¡Mal!";
        }

        ActualizarUI();

        yield return new WaitForSeconds(1.5f);

        // Si el tiempo sigue activo, carga nuevo intento
        if (tiempoActivo)
            MostrarIngredientes();

        secuenciaUsuario.Clear();

    }

    void Shuffle<T>(List<T> lista)
    {
        for (int i = 0; i < lista.Count; i++)
        {
            int rnd = Random.Range(i, lista.Count);
            T temp = lista[i];
            lista[i] = lista[rnd];
            lista[rnd] = temp;
        }
    }
    
    void ActualizarUI()
    {
        if (textoTiempo != null)
            textoTiempo.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante).ToString();

        if (textoPuntaje != null)
            textoPuntaje.text = "Puntaje: " + puntaje.ToString();
    }

        void ReiniciarJuego()
    {
        tiempoRestante = tiempoTotal;
        tiempoActivo = true;
        puntaje = 0;
        secuenciaUsuario.Clear();
        resultadoTexto.text = "";
        imagenResultado.gameObject.SetActive(false);

        MostrarIngredientes();
        ActualizarUI();

        Debug.Log("¡Juego reiniciado!");
    }



}
