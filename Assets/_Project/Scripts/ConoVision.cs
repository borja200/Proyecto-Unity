using UnityEngine;

/// <summary>
/// Cono de visión reutilizable (cámaras y guardias). Mira hacia el eje Z de su objeto.
/// La luz Spot usa los mismos valores que la detección: lo que se ve es lo que detecta.
/// </summary>
[RequireComponent(typeof(Light))]
public class ConoVision : MonoBehaviour
{
    [Tooltip("Apertura total del cono, en grados.")]
    [SerializeField, Range(1f, 179f)] private float angulo = 60f;
    [Tooltip("Distancia máxima a la que ve, en metros.")]
    [SerializeField] private float alcance = 8f;
    [Tooltip("Capas que se tienen en cuenta al comprobar si algo tapa la vista.")]
    [SerializeField] private LayerMask capas = Physics.DefaultRaycastLayers;

    private Light luz;

    public float Alcance => alcance;

    private void Awake()
    {
        SincronizarLuz();
    }

    // Se ejecuta en el editor al cambiar un valor en el Inspector.
    private void OnValidate()
    {
        SincronizarLuz();
    }

    public void CambiarColor(Color color)
    {
        luz.color = color;
    }

    public void Encender(bool encendido)
    {
        luz.enabled = encendido;
    }

    /// <summary>
    /// True si el cono ve al objetivo. Comprueba el centro y la base,
    /// porque la luz del suelo toca la base del dron antes que su centro.
    /// </summary>
    public bool Ve(Collider objetivo)
    {
        Bounds limites = objetivo.bounds;
        Vector3 centro = limites.center;
        Vector3 basePies = centro + Vector3.down * (limites.extents.y * 0.9f);

        return VePunto(centro, objetivo) || VePunto(basePies, objetivo);
    }

    private bool VePunto(Vector3 punto, Collider objetivo)
    {
        Vector3 haciaPunto = punto - transform.position;
        float distancia = haciaPunto.magnitude;

        // 1. ¿Está lo bastante cerca?
        if (distancia > alcance) return false;

        // 2. ¿Está dentro del ángulo? La mitad a cada lado de la dirección en la que mira.
        if (Vector3.Angle(transform.forward, haciaPunto) > angulo * 0.5f) return false;

        // 3. ¿Hay algo en medio? Si lo primero que toca el rayo no es el objetivo, está tapado.
        bool toca = Physics.Raycast(transform.position, haciaPunto, out RaycastHit golpe,
            distancia, capas, QueryTriggerInteraction.Ignore);
        return !toca || golpe.collider == objetivo;
    }

    private void SincronizarLuz()
    {
        if (luz == null) luz = GetComponent<Light>();
        if (luz == null) return;

        luz.type = LightType.Spot;
        luz.spotAngle = angulo;
        luz.innerSpotAngle = angulo * 0.95f; // borde nítido, para que se vea dónde acaba
        luz.range = alcance;
    }
}
