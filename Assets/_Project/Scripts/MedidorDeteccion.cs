using System;
using UnityEngine;

/// <summary>
/// Medidor de detección de una cámara o un guardia. Se llena mientras su cono ve al dron,
/// más rápido cuanto más cerca está, y se vacía poco a poco cuando deja de verlo.
/// </summary>
public class MedidorDeteccion : MonoBehaviour
{
    [SerializeField] private ConoVision cono;

    [Header("Segundos hasta llenarse")]
    [SerializeField] private float segundosDeCerca = 0.5f;
    [SerializeField] private float segundosDeLejos = 2f;
    [Tooltip("Segundos que tarda en vaciarse del todo.")]
    [SerializeField] private float segundosVaciado = 3f;

    [Header("Color de la luz")]
    [SerializeField] private Color colorVigilando = new Color(1f, 0.85f, 0.3f);
    [SerializeField] private Color colorDetectando = new Color(1f, 0.1f, 0.1f);

    private Collider dron;
    private bool avisado;

    /// <summary>Nivel del medidor, de 0 (vacío) a 1 (detectado).</summary>
    public float Nivel { get; private set; }

    public bool VeAlDron { get; private set; }

    /// <summary>Se lanza una vez cuando el medidor se llena. La pantalla de derrota lo usará.</summary>
    public event Action DronDetectado;

    private void Start()
    {
        var movimiento = FindAnyObjectByType<MovimientoDron>();
        if (movimiento != null) dron = movimiento.GetComponent<Collider>();
        else Debug.LogWarning("No hay ningún dron en la escena: el medidor no detectará nada.", this);
    }

    /// <summary>Apaga o enciende la vigilancia. Al apagarla, el medidor vuelve a cero.</summary>
    public void Encender(bool encendido)
    {
        enabled = encendido;
        cono.Encender(encendido);
        VeAlDron = false;
        Nivel = 0f;
        avisado = false;
    }

    private void Update()
    {
        VeAlDron = dron != null && cono.Ve(dron);

        if (VeAlDron)
        {
            float distancia = Vector3.Distance(cono.transform.position, dron.bounds.center);
            float segundos = Mathf.Lerp(segundosDeCerca, segundosDeLejos, distancia / cono.Alcance);
            Nivel = Mathf.MoveTowards(Nivel, 1f, Time.deltaTime / segundos);
        }
        else
        {
            Nivel = Mathf.MoveTowards(Nivel, 0f, Time.deltaTime / segundosVaciado);
        }

        cono.CambiarColor(Color.Lerp(colorVigilando, colorDetectando, Nivel));

        if (Nivel >= 1f && !avisado)
        {
            avisado = true;
            Debug.Log($"¡DETECTADO por {name}!", this);
            DronDetectado?.Invoke();
        }
        else if (Nivel <= 0f)
        {
            avisado = false;
        }
    }
}
