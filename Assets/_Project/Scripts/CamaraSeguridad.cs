using UnityEngine;

/// <summary>
/// Cámara de seguridad: gira de un lado a otro con una pausa en cada extremo.
/// Mientras ve al dron se queda quieta mirando, y al hackearla se apaga. Con amplitud 0 es una cámara fija.
/// </summary>
public class CamaraSeguridad : Hackeable
{
    [Tooltip("Parte que gira. Lleva el cono de visión.")]
    [SerializeField] private Transform cabezal;
    [SerializeField] private MedidorDeteccion medidor;

    [Header("Barrido")]
    [Tooltip("Grados que gira a cada lado del centro.")]
    [SerializeField] private float amplitud = 35f;
    [Tooltip("Grados por segundo.")]
    [SerializeField] private float velocidadGiro = 20f;
    [Tooltip("Segundos de pausa en cada extremo.")]
    [SerializeField] private float pausa = 1f;
    [Tooltip("Grados que mira hacia abajo.")]
    [SerializeField] private float inclinacion = 47f;

    private float giro;
    private float sentido = 1f;
    private float espera;

    public override string AccionHackeo => "apagar la cámara";
    public override string EstadoHackeado => "Cámara apagada";

    private void Update()
    {
        if (Hackeado || medidor.VeAlDron) return;

        if (espera > 0f)
        {
            espera -= Time.deltaTime;
            return;
        }

        float extremo = amplitud * sentido;
        giro = Mathf.MoveTowards(giro, extremo, velocidadGiro * Time.deltaTime);
        cabezal.localRotation = Quaternion.Euler(inclinacion, giro, 0f);

        if (Mathf.Approximately(giro, extremo))
        {
            sentido = -sentido;
            espera = pausa;
        }
    }

    protected override void AlHackear()
    {
        medidor.Encender(false);
    }

    protected override void AlRestaurar()
    {
        medidor.Encender(true);
    }
}
