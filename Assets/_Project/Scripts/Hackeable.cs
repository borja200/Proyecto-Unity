using System.Collections;
using UnityEngine;

/// <summary>
/// Base de lo que se puede hackear desde un terminal. Lleva la cuenta del tiempo;
/// cada clase hija decide qué pasa al empezar y al terminar.
/// </summary>
public abstract class Hackeable : MonoBehaviour
{
    [Header("Hackeo")]
    [Tooltip("Segundos que dura el efecto.")]
    [SerializeField] private float duracionHackeo = 8f;

    public bool Hackeado { get; private set; }
    public float TiempoRestante { get; private set; }

    /// <summary>Lo que hace el hackeo: "apagar la cámara".</summary>
    public abstract string AccionHackeo { get; }

    /// <summary>Cómo queda mientras dura: "Cámara apagada".</summary>
    public abstract string EstadoHackeado { get; }

    public void Hackear()
    {
        if (!Hackeado) StartCoroutine(CuentaAtras());
    }

    protected abstract void AlHackear();
    protected abstract void AlRestaurar();

    // Una corrutina es una función que se reparte en varios fotogramas:
    // "yield return null" la pausa hasta el siguiente.
    private IEnumerator CuentaAtras()
    {
        Hackeado = true;
        TiempoRestante = duracionHackeo;
        AlHackear();

        while (TiempoRestante > 0f)
        {
            yield return null;
            TiempoRestante -= Time.deltaTime;
        }

        Hackeado = false;
        AlRestaurar();
    }
}
