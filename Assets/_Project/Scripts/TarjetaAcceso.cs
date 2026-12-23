using UnityEngine;

/// <summary>Tarjeta que se recoge al pasar por encima. Gira y flota para llamar la atención.</summary>
[RequireComponent(typeof(Collider))]
public class TarjetaAcceso : MonoBehaviour
{
    [SerializeField] private float velocidadGiro = 90f;
    [SerializeField] private float alturaFlotacion = 0.12f;

    private Vector3 posicionInicial;

    private void Start()
    {
        posicionInicial = transform.position;
    }

    private void Update()
    {
        transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.World);
        transform.position = posicionInicial + Vector3.up * (Mathf.Sin(Time.time * 3f) * alturaFlotacion);
    }

    // El collider es un trigger: no choca, solo avisa de quién entra.
    private void OnTriggerEnter(Collider otro)
    {
        if (!otro.TryGetComponent(out MovimientoDron _)) return;

        GestorPartida.Instancia.RecogerTarjeta();
        Destroy(gameObject);
    }
}
