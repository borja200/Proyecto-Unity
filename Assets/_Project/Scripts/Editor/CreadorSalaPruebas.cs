using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Añade el menú "Sin Señal > Crear sala de pruebas", que monta en la escena abierta
/// una sala de cubos, el dron provisional y la cámara isométrica.
/// Solo funciona en el editor: los scripts de una carpeta "Editor" no entran en la build.
/// </summary>
public static class CreadorSalaPruebas
{
    private const string CarpetaMateriales = "Assets/_Project/Materials";
    private const string NombreSala = "SalaPruebas";
    private const string NombreDron = "Dron";

    [MenuItem("Sin Señal/Crear sala de pruebas")]
    private static void Crear()
    {
        GameObject salaExistente = GameObject.Find(NombreSala);
        GameObject dronExistente = GameObject.Find(NombreDron);

        if (salaExistente != null || dronExistente != null)
        {
            bool sustituir = EditorUtility.DisplayDialog(
                "Sala de pruebas",
                "Ya hay una sala de pruebas o un dron en la escena. ¿Quieres sustituirlos?",
                "Sustituir", "Cancelar");
            if (!sustituir) return;

            if (salaExistente != null) Undo.DestroyObjectImmediate(salaExistente);
            if (dronExistente != null) Undo.DestroyObjectImmediate(dronExistente);
        }

        Material suelo = ObtenerMaterial("M_Suelo", new Color(0.35f, 0.38f, 0.42f));
        Material pared = ObtenerMaterial("M_Pared", new Color(0.75f, 0.78f, 0.82f));
        Material obstaculo = ObtenerMaterial("M_Obstaculo", new Color(0.25f, 0.45f, 0.65f));
        Material dronMat = ObtenerMaterial("M_Dron", new Color(0.1f, 0.9f, 0.9f));

        var sala = new GameObject(NombreSala);
        Undo.RegisterCreatedObjectUndo(sala, "Crear sala de pruebas");

        // Suelo de 20 x 16 m con la cara superior en y = 0.
        CrearCubo(sala.transform, "Suelo", new Vector3(0f, -0.5f, 0f), new Vector3(20f, 1f, 16f), suelo);

        // Paredes norte y este altas; sur y oeste bajas para no tapar la vista isométrica.
        CrearCubo(sala.transform, "ParedNorte", new Vector3(0f, 1.25f, 8.25f), new Vector3(21f, 2.5f, 0.5f), pared);
        CrearCubo(sala.transform, "ParedEste", new Vector3(10.25f, 1.25f, 0f), new Vector3(0.5f, 2.5f, 16f), pared);
        CrearCubo(sala.transform, "ParedSur", new Vector3(0f, 0.25f, -8.25f), new Vector3(21f, 0.5f, 0.5f), pared);
        CrearCubo(sala.transform, "ParedOeste", new Vector3(-10.25f, 0.25f, 0f), new Vector3(0.5f, 0.5f, 16f), pared);

        CrearCubo(sala.transform, "Obstaculo1", new Vector3(-3f, 0.75f, 2f), new Vector3(2f, 1.5f, 2f), obstaculo);
        CrearCubo(sala.transform, "Obstaculo2", new Vector3(4f, 0.75f, -2f), new Vector3(1f, 1.5f, 5f), obstaculo);

        GameObject dron = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        dron.name = NombreDron;
        dron.transform.position = new Vector3(-7f, 0.5f, -5f);
        dron.transform.localScale = Vector3.one * 0.8f;
        dron.GetComponent<Renderer>().sharedMaterial = dronMat;

        // El CharacterController ya es un collider, así que sobra el de la esfera.
        Object.DestroyImmediate(dron.GetComponent<SphereCollider>());
        var controlador = dron.AddComponent<CharacterController>();
        controlador.height = 1f;   // con la escala 0.8 queda una cápsula de 0.8 m
        controlador.radius = 0.5f;
        controlador.center = Vector3.zero;
        controlador.stepOffset = 0f;
        dron.AddComponent<MovimientoDron>();
        dron.AddComponent<InteraccionDron>();

        Undo.RegisterCreatedObjectUndo(dron, "Crear sala de pruebas");

        ConfigurarCamara(dron.transform);

        EditorSceneManager.MarkSceneDirty(sala.scene);
        Selection.activeGameObject = dron;
        Debug.Log("Sala de pruebas creada. Guarda la escena con Ctrl+S.");
    }

    private static void CrearCubo(Transform padre, string nombre, Vector3 posicion, Vector3 escala, Material material)
    {
        GameObject cubo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cubo.name = nombre;
        cubo.transform.SetParent(padre, false);
        cubo.transform.localPosition = posicion;
        cubo.transform.localScale = escala;
        cubo.GetComponent<Renderer>().sharedMaterial = material;
    }

    // Reutiliza el material si ya existe en la carpeta; si no, lo crea con el shader Lit de URP.
    public static Material ObtenerMaterial(string nombre, Color color)
    {
        string ruta = $"{CarpetaMateriales}/{nombre}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material != null) return material;

        material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetColor("_BaseColor", color);
        AssetDatabase.CreateAsset(material, ruta);
        return material;
    }

    private static void ConfigurarCamara(Transform objetivo)
    {
        Camera camara = Camera.main;
        if (camara == null)
        {
            Debug.LogWarning("No hay ninguna cámara con la etiqueta MainCamera: añade CamaraIsometrica a mano.");
            return;
        }

        var camaraIso = camara.GetComponent<CamaraIsometrica>();
        if (camaraIso == null) camaraIso = Undo.AddComponent<CamaraIsometrica>(camara.gameObject);

        // "objetivo" es privado, así que se asigna como lo hace el Inspector.
        var serializado = new SerializedObject(camaraIso);
        serializado.FindProperty("objetivo").objectReferenceValue = objetivo;
        serializado.ApplyModifiedProperties();
    }
}
