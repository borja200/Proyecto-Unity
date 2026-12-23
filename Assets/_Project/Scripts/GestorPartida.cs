using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Reglas del nivel: guarda si se tiene la tarjeta y decide cuándo se gana o se pierde.
/// Los demás scripts se enteran de lo que pasa por sus eventos.
/// </summary>
public class GestorPartida : MonoBehaviour
{
    public enum Estado { Jugando, Victoria, Derrota }

    private const string EscenaMenu = "MenuPrincipal";

    /// <summary>Acceso desde cualquier script. Hay un solo gestor por escena.</summary>
    public static GestorPartida Instancia { get; private set; }

    public Estado EstadoActual { get; private set; } = Estado.Jugando;
    public bool TieneTarjeta { get; private set; }
    public bool HayMenu => Application.CanStreamedLevelBeLoaded(EscenaMenu);

    public event Action TarjetaRecogida;
    public event Action<string> Aviso;
    public event Action<Estado> PartidaTerminada;

    private MedidorDeteccion[] medidores;

    private void Awake()
    {
        Instancia = this;
        // Al recargar la escena el tiempo sigue parado si no se reactiva.
        Time.timeScale = 1f;
    }

    private void Start()
    {
        medidores = FindObjectsByType<MedidorDeteccion>();
        foreach (MedidorDeteccion medidor in medidores) medidor.DronDetectado += Perder;
    }

    private void OnDestroy()
    {
        foreach (MedidorDeteccion medidor in medidores ?? Array.Empty<MedidorDeteccion>())
        {
            if (medidor != null) medidor.DronDetectado -= Perder;
        }
        if (Instancia == this) Instancia = null;
    }

    public void RecogerTarjeta()
    {
        TieneTarjeta = true;
        TarjetaRecogida?.Invoke();
    }

    /// <summary>Lo llama el ascensor cuando entra el dron.</summary>
    public void EntrarEnAscensor()
    {
        if (TieneTarjeta) Terminar(Estado.Victoria);
        else Aviso?.Invoke("Necesitas la tarjeta de acceso");
    }

    public void Reintentar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene(EscenaMenu);
    }

    private void Perder()
    {
        Terminar(Estado.Derrota);
    }

    private void Terminar(Estado resultado)
    {
        // Solo se puede terminar una vez: no se pierde después de haber ganado.
        if (EstadoActual != Estado.Jugando) return;

        EstadoActual = resultado;
        Time.timeScale = 0f; // detiene el movimiento, las cámaras y los medidores
        PartidaTerminada?.Invoke(resultado);
    }
}
