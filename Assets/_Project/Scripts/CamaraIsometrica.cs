using UnityEngine;

/// <summary>
/// Cámara isométrica fija: mantiene siempre el mismo ángulo y sigue al objetivo.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class CamaraIsometrica : MonoBehaviour
{
    [Tooltip("Objeto al que sigue la cámara (el dron).")]
    [SerializeField] private Transform objetivo;

    [Header("Ángulo")]
    [SerializeField] private float inclinacion = 35.264f;
    [SerializeField] private float giro = 45f;

    [Header("Encuadre")]
    [SerializeField] private float distancia = 30f;
    [Tooltip("Tamaño ortográfico: cuanto mayor, más escenario se ve.")]
    [SerializeField] private float zoom = 9f;
    [Tooltip("Segundos que tarda en alcanzar al objetivo.")]
    [SerializeField] private float suavizado = 0.15f;

    private Camera camara;
    private Vector3 velocidad;

    private void OnEnable()
    {
        camara = GetComponent<Camera>();
        Colocar(true);
    }

    // LateUpdate: se ejecuta cuando el dron ya se ha movido en este fotograma.
    private void LateUpdate()
    {
        Colocar(!Application.isPlaying);
    }

    private void Colocar(bool alInstante)
    {
        camara.orthographic = true;
        camara.orthographicSize = zoom;
        transform.rotation = Quaternion.Euler(inclinacion, giro, 0f);

        if (objetivo == null) return;

        Vector3 destino = objetivo.position - transform.forward * distancia;

        transform.position = alInstante
            ? destino
            : Vector3.SmoothDamp(transform.position, destino, ref velocidad, suavizado);
    }
}
