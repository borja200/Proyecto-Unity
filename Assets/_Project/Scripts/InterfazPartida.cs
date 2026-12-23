using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Conecta la interfaz (Partida.uxml) con el gestor: objetivo actual, avisos
/// y pantalla de victoria o derrota.
/// </summary>
[RequireComponent(typeof(UIDocument), typeof(GestorPartida))]
public class InterfazPartida : MonoBehaviour
{
    private const string ClaseOculto = "oculto";

    [SerializeField] private float segundosAviso = 2f;

    private GestorPartida gestor;
    private Label objetivo;
    private Label aviso;
    private VisualElement pantallaFin;
    private Label titulo;
    private Label mensaje;
    private Button botonReintentar;
    private Button botonMenu;
    private Coroutine avisoEnCurso;

    private void OnEnable()
    {
        gestor = GetComponent<GestorPartida>();

        // Q busca un elemento del UXML por su nombre.
        VisualElement raiz = GetComponent<UIDocument>().rootVisualElement;
        objetivo = raiz.Q<Label>("objetivo");
        aviso = raiz.Q<Label>("aviso");
        pantallaFin = raiz.Q<VisualElement>("pantallaFin");
        titulo = raiz.Q<Label>("titulo");
        mensaje = raiz.Q<Label>("mensaje");
        botonReintentar = raiz.Q<Button>("botonReintentar");
        botonMenu = raiz.Q<Button>("botonMenu");

        botonReintentar.clicked += gestor.Reintentar;
        botonMenu.clicked += gestor.VolverAlMenu;
        gestor.TarjetaRecogida += MostrarTarjeta;
        gestor.Aviso += MostrarAviso;
        gestor.PartidaTerminada += MostrarFin;

        objetivo.text = "Consigue la tarjeta de acceso";
    }

    private void OnDisable()
    {
        botonReintentar.clicked -= gestor.Reintentar;
        botonMenu.clicked -= gestor.VolverAlMenu;
        gestor.TarjetaRecogida -= MostrarTarjeta;
        gestor.Aviso -= MostrarAviso;
        gestor.PartidaTerminada -= MostrarFin;
    }

    private void MostrarTarjeta()
    {
        objetivo.text = "Tarjeta conseguida: ve al ascensor";
        objetivo.AddToClassList("objetivo--conseguido");
    }

    private void MostrarAviso(string texto)
    {
        if (avisoEnCurso != null) StopCoroutine(avisoEnCurso);
        avisoEnCurso = StartCoroutine(AvisoTemporal(texto));
    }

    private IEnumerator AvisoTemporal(string texto)
    {
        aviso.text = texto;
        aviso.RemoveFromClassList(ClaseOculto);
        yield return new WaitForSeconds(segundosAviso);
        aviso.AddToClassList(ClaseOculto);
    }

    private void MostrarFin(GestorPartida.Estado resultado)
    {
        bool victoria = resultado == GestorPartida.Estado.Victoria;
        titulo.text = victoria ? "¡NIVEL SUPERADO!" : "DETECTADO";
        titulo.AddToClassList(victoria ? "titulo--victoria" : "titulo--derrota");
        mensaje.text = victoria
            ? "Chispa ha llegado al ascensor con la tarjeta."
            : "La seguridad de Helix te ha descubierto.";
        botonReintentar.text = victoria ? "Jugar de nuevo" : "Reintentar";

        // El menú principal todavía no existe: el botón se activa solo cuando se añada su escena.
        botonMenu.SetEnabled(gestor.HayMenu);

        aviso.AddToClassList(ClaseOculto);
        pantallaFin.RemoveFromClassList(ClaseOculto);
        // Con el foco puesto se puede elegir también con teclado o mando.
        botonReintentar.schedule.Execute(() => botonReintentar.Focus());
    }
}
