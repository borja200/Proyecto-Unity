using UnityEngine;

/// <summary>Salida del nivel. Su luz es roja hasta que se consigue la tarjeta, y entonces verde.</summary>
[RequireComponent(typeof(Collider))]
public class Ascensor : MonoBehaviour
{
    [SerializeField] private Light luz;
    [SerializeField] private Color colorBloqueado = new Color(1f, 0.2f, 0.2f);
    [SerializeField] private Color colorAbierto = new Color(0.2f, 1f, 0.4f);

    private void Start()
    {
        luz.color = colorBloqueado;
        GestorPartida.Instancia.TarjetaRecogida += Abrir;
    }

    private void OnDestroy()
    {
        if (GestorPartida.Instancia != null) GestorPartida.Instancia.TarjetaRecogida -= Abrir;
    }

    private void Abrir()
    {
        luz.color = colorAbierto;
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (otro.TryGetComponent(out MovimientoDron _)) GestorPartida.Instancia.EntrarEnAscensor();
    }
}
