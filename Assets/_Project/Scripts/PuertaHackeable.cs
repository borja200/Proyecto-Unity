using UnityEngine;

/// <summary>
/// Puerta corredera que se abre al hackearla y se cierra al acabar el tiempo.
/// No se cierra mientras el dron está debajo, para no atraparlo.
/// </summary>
public class PuertaHackeable : Hackeable
{
    [Header("Puerta")]
    [SerializeField] private Transform hoja;
    [Tooltip("Cuánto se desplaza la hoja al abrirse.")]
    [SerializeField] private Vector3 desplazamiento = new Vector3(1.9f, 0f, 0f);
    [Tooltip("Metros por segundo.")]
    [SerializeField] private float velocidad = 4f;

    private Vector3 cerrada;
    private bool dronDebajo;

    public override string AccionHackeo => "abrir la puerta";
    public override string EstadoHackeado => "Puerta abierta";

    private void Awake()
    {
        cerrada = hoja.localPosition;
    }

    private void Update()
    {
        Vector3 destino = Hackeado || dronDebajo ? cerrada + desplazamiento : cerrada;
        hoja.localPosition = Vector3.MoveTowards(hoja.localPosition, destino, velocidad * Time.deltaTime);
    }

    // La puerta se mueve sola en Update según "Hackeado": no hace falta nada más aquí.
    protected override void AlHackear() { }
    protected override void AlRestaurar() { }

    private void OnTriggerEnter(Collider otro)
    {
        // Solo cuenta si ya está abierta; si no, acercarse por fuera la abriría.
        if (Hackeado && otro.TryGetComponent(out MovimientoDron _)) dronDebajo = true;
    }

    private void OnTriggerExit(Collider otro)
    {
        if (otro.TryGetComponent(out MovimientoDron _)) dronDebajo = false;
    }
}
