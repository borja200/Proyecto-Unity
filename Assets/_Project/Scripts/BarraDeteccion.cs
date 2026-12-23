using UnityEngine;

/// <summary>
/// Barra que flota sobre una cámara o un guardia y muestra su medidor de detección.
/// Solo se ve cuando el medidor no está vacío.
/// </summary>
[RequireComponent(typeof(Canvas))]
public class BarraDeteccion : MonoBehaviour
{
    [SerializeField] private MedidorDeteccion medidor;
    [SerializeField] private RectTransform relleno;

    private Canvas lienzo;
    private Transform camara;

    private void Awake()
    {
        lienzo = GetComponent<Canvas>();
        if (Camera.main != null) camara = Camera.main.transform;
    }

    private void LateUpdate()
    {
        lienzo.enabled = medidor.Nivel > 0f;

        // El ancla derecha marca hasta dónde llega el relleno: 0 = vacío, 1 = barra entera.
        relleno.anchorMax = new Vector2(medidor.Nivel, 1f);

        // Mismo giro que la cámara del juego, para que la barra se vea siempre de frente.
        if (camara != null) transform.rotation = camara.rotation;
    }
}
