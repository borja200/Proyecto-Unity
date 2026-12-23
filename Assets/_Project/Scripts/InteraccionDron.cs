using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Permite al dron usar lo que tiene cerca manteniendo pulsada la tecla de interactuar.
/// Soltar la tecla o alejarse cancela el progreso.
/// </summary>
public class InteraccionDron : MonoBehaviour
{
    private InputAction accion;
    private bool esperandoSoltar;
    private float tiempo;

    /// <summary>Lo que se puede usar ahora mismo, o null si no hay nada cerca.</summary>
    public Interactuable Cercano { get; private set; }

    /// <summary>Progreso de 0 a 1.</summary>
    public float Progreso => Cercano == null ? 0f : Mathf.Clamp01(tiempo / Cercano.Segundos);

    /// <summary>Tecla o botón que hay que pulsar, para los avisos en pantalla.</summary>
    public string Tecla
    {
        get
        {
            string tecla = accion.GetBindingDisplayString(group: "Keyboard&Mouse");
            return Gamepad.current == null
                ? tecla
                : $"{tecla} / {accion.GetBindingDisplayString(group: "Gamepad")}";
        }
    }

    private void Awake()
    {
        accion = InputSystem.actions.FindAction("Jugador/Interactuar", true);
    }

    private void Update()
    {
        bool pulsada = accion.IsPressed();
        if (!pulsada) esperandoSoltar = false;

        if (Cercano == null || !Cercano.Disponible || !pulsada || esperandoSoltar)
        {
            tiempo = 0f;
            return;
        }

        tiempo += Time.deltaTime;
        if (tiempo < Cercano.Segundos) return;

        tiempo = 0f;
        // Hay que soltar la tecla antes de volver a usarla: evita repetir sin querer.
        esperandoSoltar = true;
        Cercano.Interactuar();
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (!otro.TryGetComponent(out Interactuable interactuable)) return;
        Cercano = interactuable;
        tiempo = 0f;
    }

    private void OnTriggerExit(Collider otro)
    {
        if (!otro.TryGetComponent(out Interactuable interactuable) || interactuable != Cercano) return;
        Cercano = null;
        tiempo = 0f;
    }
}
