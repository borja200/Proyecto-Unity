using UnityEngine;

/// <summary>
/// Terminal que hackea una cámara o una puerta.
/// La pantalla está en cian cuando se puede usar y en verde mientras dura el hackeo.
/// </summary>
public class Terminal : Interactuable
{
    [Tooltip("Cámara o puerta que controla.")]
    [SerializeField] private Hackeable objetivo;

    [Header("Pantalla")]
    [SerializeField] private Renderer pantalla;
    [SerializeField] private Color colorListo = new Color(0.1f, 0.85f, 0.95f);
    [SerializeField] private Color colorHackeado = new Color(0.2f, 1f, 0.4f);

    public override string Descripcion => objetivo.AccionHackeo;
    public override bool Disponible => objetivo != null && !objetivo.Hackeado;

    public override void Interactuar()
    {
        objetivo.Hackear();
    }

    private void Start()
    {
        if (objetivo == null) Debug.LogWarning("Este terminal no tiene asignado ningún objetivo.", this);
    }

    private void Update()
    {
        pantalla.material.color = Disponible ? colorListo : colorHackeado;
    }
}
