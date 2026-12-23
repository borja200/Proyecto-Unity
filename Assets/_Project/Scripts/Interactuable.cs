using UnityEngine;

/// <summary>
/// Base de todo lo que se usa con la tecla de interactuar (terminales, y más adelante rejillas).
/// Necesita un collider "trigger" que marca la zona desde la que se puede usar.
/// </summary>
[RequireComponent(typeof(Collider))]
public abstract class Interactuable : MonoBehaviour
{
    [Tooltip("Segundos que hay que mantener la tecla.")]
    [SerializeField] private float segundos = 1.5f;

    public float Segundos => segundos;

    /// <summary>Qué hace, para el aviso en pantalla: "apagar la cámara".</summary>
    public abstract string Descripcion { get; }

    /// <summary>False si ahora mismo no se puede usar.</summary>
    public abstract bool Disponible { get; }

    /// <summary>Se llama al completar la interacción.</summary>
    public abstract void Interactuar();
}
