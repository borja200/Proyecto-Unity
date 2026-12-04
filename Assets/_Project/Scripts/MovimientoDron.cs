using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Mueve el dron con teclado o mando. Las direcciones son relativas a la cámara:
/// "arriba" en el control es "arriba" en la pantalla.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class MovimientoDron : MonoBehaviour
{
    [Header("Velocidad (m/s)")]
    [SerializeField] private float velocidadNormal = 4f;
    [SerializeField] private float velocidadSigilo = 2f;
    [Tooltip("Cuánto cambia la velocidad por segundo. Más alto = respuesta más brusca.")]
    [SerializeField] private float aceleracion = 25f;

    [Header("Giro")]
    [Tooltip("Grados por segundo que gira el dron hacia donde se mueve.")]
    [SerializeField] private float velocidadGiro = 720f;

    [Tooltip("Cámara de referencia para las direcciones. Si se deja vacío, usa la Main Camera.")]
    [SerializeField] private Transform camara;

    private CharacterController controlador;
    private InputAction accionMover;
    private InputAction accionSigilo;
    private Vector3 velocidad;

    /// <summary>True mientras se mantiene pulsado el modo silencioso.</summary>
    public bool EnSigilo { get; private set; }

    /// <summary>Velocidad actual en m/s (la usará el suelo ruidoso).</summary>
    public float Rapidez => velocidad.magnitude;

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
        // El dron vuela a altura fija: sin escalón, no se sube encima de las paredes bajas.
        controlador.stepOffset = 0f;

        // Acciones del asset ControlesSinSenal, configurado como "project-wide actions".
        accionMover = InputSystem.actions.FindAction("Jugador/Mover", true);
        accionSigilo = InputSystem.actions.FindAction("Jugador/Sigilo", true);

        if (camara == null && Camera.main != null) camara = Camera.main.transform;
    }

    private void Update()
    {
        Vector2 entrada = accionMover.ReadValue<Vector2>();
        EnSigilo = accionSigilo.IsPressed();

        Vector3 direccion = DireccionSegunCamara(entrada);
        float maxima = EnSigilo ? velocidadSigilo : velocidadNormal;

        // MoveTowards acerca la velocidad a la deseada poco a poco: arranca y frena con suavidad.
        velocidad = Vector3.MoveTowards(velocidad, direccion * maxima, aceleracion * Time.deltaTime);

        // Move gestiona los choques: el dron se desliza por las paredes en vez de atravesarlas.
        controlador.Move(velocidad * Time.deltaTime);

        if (direccion.sqrMagnitude > 0.01f)
        {
            Quaternion haciaDondeVa = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, haciaDondeVa, velocidadGiro * Time.deltaTime);
        }
    }

    // Convierte la entrada 2D (x = derecha, y = arriba) en una dirección del suelo según la cámara.
    private Vector3 DireccionSegunCamara(Vector2 entrada)
    {
        if (camara == null) return new Vector3(entrada.x, 0f, entrada.y);

        Vector3 adelante = camara.forward;
        adelante.y = 0f;
        adelante.Normalize();

        Vector3 derecha = camara.right;
        derecha.y = 0f;
        derecha.Normalize();

        // ClampMagnitude: en diagonal no se va más rápido; con el joystick a medias se va más lento.
        return Vector3.ClampMagnitude(adelante * entrada.y + derecha * entrada.x, 1f);
    }
}
