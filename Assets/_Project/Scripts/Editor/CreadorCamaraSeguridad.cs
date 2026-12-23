using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// Añade el menú "Sin Señal > Añadir cámara de seguridad". La primera vez crea el prefab;
/// después coloca copias de ese prefab en la escena abierta.
/// </summary>
public static class CreadorCamaraSeguridad
{
    private const string RutaPrefab = "Assets/_Project/Prefabs/CamaraSeguridad.prefab";

    [MenuItem("Sin Señal/Añadir cámara de seguridad")]
    private static void Anadir()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefab);
        if (prefab == null) prefab = CrearPrefab();

        var camara = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        // En la pared este de la sala de pruebas, mirando hacia dentro.
        camara.transform.SetPositionAndRotation(new Vector3(9.7f, 2.3f, -2f), Quaternion.Euler(0f, -90f, 0f));
        GameObjectUtility.EnsureUniqueNameForSibling(camara);
        Undo.RegisterCreatedObjectUndo(camara, "Añadir cámara de seguridad");

        EditorSceneManager.MarkSceneDirty(camara.scene);
        Selection.activeGameObject = camara;
        Debug.Log("Cámara de seguridad añadida. Guarda la escena con Ctrl+S.");
    }

    private static GameObject CrearPrefab()
    {
        var raiz = new GameObject("CamaraSeguridad");
        var medidor = raiz.AddComponent<MedidorDeteccion>();
        var camara = raiz.AddComponent<CamaraSeguridad>();

        // Cabezal: gira y lleva la luz y el cono de visión.
        var cabezal = new GameObject("Cabezal");
        cabezal.transform.SetParent(raiz.transform, false);
        cabezal.transform.localRotation = Quaternion.Euler(47f, 0f, 0f);
        var luz = cabezal.AddComponent<Light>();
        luz.intensity = 60f;
        luz.color = new Color(1f, 0.85f, 0.3f);
        luz.shadows = LightShadows.Hard; // las sombras marcan dónde no ve
        var cono = cabezal.AddComponent<ConoVision>();

        // Cuerpo provisional, sin collider ni sombra para que no tape su propia vista.
        GameObject cuerpo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cuerpo.name = "Cuerpo";
        Object.DestroyImmediate(cuerpo.GetComponent<Collider>());
        cuerpo.transform.SetParent(cabezal.transform, false);
        cuerpo.transform.localPosition = new Vector3(0f, 0f, -0.25f);
        cuerpo.transform.localScale = new Vector3(0.3f, 0.3f, 0.5f);
        var visual = cuerpo.GetComponent<Renderer>();
        visual.sharedMaterial = CreadorSalaPruebas.ObtenerMaterial("M_CamaraSeguridad", new Color(0.15f, 0.15f, 0.18f));
        visual.shadowCastingMode = ShadowCastingMode.Off;

        CrearBarra(raiz.transform, medidor);

        Asignar(medidor, "cono", cono);
        Asignar(camara, "cabezal", cabezal.transform);
        Asignar(camara, "medidor", medidor);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(raiz, RutaPrefab);
        Object.DestroyImmediate(raiz);
        return prefab;
    }

    private static void CrearBarra(Transform padre, MedidorDeteccion medidor)
    {
        var objeto = new GameObject("Barra", typeof(Canvas));
        objeto.transform.SetParent(padre, false);
        objeto.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        objeto.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        var rect = (RectTransform)objeto.transform;
        rect.sizeDelta = new Vector2(1.6f, 0.25f);

        CrearImagen("Fondo", rect, new Color(0f, 0f, 0f, 0.7f));
        RectTransform relleno = CrearImagen("Relleno", rect, new Color(1f, 0.15f, 0.15f));
        relleno.anchorMax = new Vector2(0f, 1f);

        var barra = objeto.AddComponent<BarraDeteccion>();
        Asignar(barra, "medidor", medidor);
        Asignar(barra, "relleno", relleno);
    }

    private static RectTransform CrearImagen(string nombre, Transform padre, Color color)
    {
        var imagen = new GameObject(nombre, typeof(RectTransform)).AddComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = false;
        RectTransform rect = imagen.rectTransform;
        rect.SetParent(padre, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    // Asigna un campo privado como lo haría el Inspector.
    private static void Asignar(Object componente, string campo, Object valor)
    {
        var serializado = new SerializedObject(componente);
        serializado.FindProperty(campo).objectReferenceValue = valor;
        serializado.ApplyModifiedPropertiesWithoutUndo();
    }
}
