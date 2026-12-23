using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

/// <summary>
/// Añade el menú "Sin Señal > Añadir objetivo del nivel": coloca la tarjeta, el ascensor
/// y la partida (reglas e interfaz) que falten en la escena abierta.
/// </summary>
public static class CreadorObjetivoNivel
{
    private const string Prefabs = "Assets/_Project/Prefabs";
    private const string UI = "Assets/_Project/UI";

    [MenuItem("Sin Señal/Añadir objetivo del nivel")]
    private static void Anadir()
    {
        Colocar<GestorPartida>("Partida", CrearPartida, Vector3.zero);
        Colocar<TarjetaAcceso>("TarjetaAcceso", CrearTarjeta, new Vector3(6f, 0.6f, -4.5f));
        Colocar<Ascensor>("Ascensor", CrearAscensor, new Vector3(-8f, 0f, 6f));

        AnadirEscenaALaBuild();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Objetivo del nivel añadido. Guarda la escena con Ctrl+S.");
    }

    // Crea el prefab si no existe y lo pone en la escena si todavía no hay ninguno.
    private static void Colocar<T>(string nombre, Func<GameObject> crear, Vector3 posicion) where T : Component
    {
        if (Object.FindAnyObjectByType<T>() != null) return;

        string ruta = $"{Prefabs}/{nombre}.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
        if (prefab == null)
        {
            GameObject modelo = crear();
            modelo.name = nombre;
            prefab = PrefabUtility.SaveAsPrefabAsset(modelo, ruta);
            Object.DestroyImmediate(modelo);
        }

        var copia = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        copia.transform.position = posicion;
        Undo.RegisterCreatedObjectUndo(copia, "Añadir objetivo del nivel");
    }

    private static GameObject CrearPartida()
    {
        string rutaPanel = $"{UI}/PanelSinSenal.asset";
        var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(rutaPanel);
        if (panel == null)
        {
            panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>($"{UI}/TemaSinSenal.tss");
            // La interfaz crece y encoge con la ventana, tomando 1920 x 1080 como referencia.
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.match = 0.5f;
            AssetDatabase.CreateAsset(panel, rutaPanel);
        }

        var partida = new GameObject();
        var documento = partida.AddComponent<UIDocument>();
        documento.panelSettings = panel;
        documento.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{UI}/Partida.uxml");
        partida.AddComponent<GestorPartida>();
        partida.AddComponent<InterfazPartida>();
        return partida;
    }

    private static GameObject CrearTarjeta()
    {
        GameObject tarjeta = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tarjeta.transform.localScale = new Vector3(0.6f, 0.4f, 0.06f);
        tarjeta.GetComponent<Renderer>().sharedMaterial =
            CreadorSalaPruebas.ObtenerMaterial("M_Tarjeta", new Color(1f, 0.8f, 0.15f));

        // Zona de recogida de 1 m, más amplia que la tarjeta (se divide por la escala).
        var zona = tarjeta.GetComponent<BoxCollider>();
        zona.isTrigger = true;
        zona.size = new Vector3(1f / 0.6f, 1f / 0.4f, 1f / 0.06f);

        tarjeta.AddComponent<TarjetaAcceso>();
        return tarjeta;
    }

    private static GameObject CrearAscensor()
    {
        var ascensor = new GameObject();
        Material material = CreadorSalaPruebas.ObtenerMaterial("M_Ascensor", new Color(0.55f, 0.6f, 0.65f));

        CrearPieza(ascensor.transform, "Plataforma", new Vector3(0f, 0.03f, 0f), new Vector3(2.4f, 0.06f, 2.4f), material, false);
        CrearPieza(ascensor.transform, "Fondo", new Vector3(0f, 1.1f, 1.3f), new Vector3(2.6f, 2.2f, 0.2f), material, true);

        var zona = ascensor.AddComponent<BoxCollider>();
        zona.isTrigger = true;
        zona.center = new Vector3(0f, 0.75f, 0f);
        zona.size = new Vector3(1.6f, 1.5f, 1.6f);

        var objetoLuz = new GameObject("Luz");
        objetoLuz.transform.SetParent(ascensor.transform, false);
        objetoLuz.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        var luz = objetoLuz.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.range = 4f;
        luz.intensity = 8f;
        luz.color = new Color(1f, 0.2f, 0.2f);

        var serializado = new SerializedObject(ascensor.AddComponent<Ascensor>());
        serializado.FindProperty("luz").objectReferenceValue = luz;
        serializado.ApplyModifiedPropertiesWithoutUndo();
        return ascensor;
    }

    public static GameObject CrearPieza(Transform padre, string nombre, Vector3 posicion, Vector3 escala, Material material, bool choca)
    {
        GameObject pieza = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pieza.name = nombre;
        pieza.transform.SetParent(padre, false);
        pieza.transform.localPosition = posicion;
        pieza.transform.localScale = escala;
        pieza.GetComponent<Renderer>().sharedMaterial = material;
        if (!choca) Object.DestroyImmediate(pieza.GetComponent<Collider>());
        return pieza;
    }

    // Para poder recargar una escena al reintentar tiene que estar en la lista de la build.
    private static void AnadirEscenaALaBuild()
    {
        string ruta = EditorSceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(ruta) || EditorBuildSettings.scenes.Any(e => e.path == ruta)) return;

        EditorBuildSettings.scenes = EditorBuildSettings.scenes
            .Append(new EditorBuildSettingsScene(ruta, true)).ToArray();
    }
}
