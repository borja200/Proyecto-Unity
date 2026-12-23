using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Añade el menú "Sin Señal > Añadir terminales y puerta": cierra el ascensor de la sala
/// de pruebas con una puerta y pone terminales para ella (fuera y dentro) y para la cámara.
/// </summary>
public static class CreadorHackeo
{
    private const string Prefabs = "Assets/_Project/Prefabs";
    private const string NombreZona = "ZonaHackeo";

    [MenuItem("Sin Señal/Añadir terminales y puerta")]
    private static void Anadir()
    {
        if (GameObject.Find(NombreZona) != null)
        {
            Debug.Log($"La escena ya tiene {NombreZona}. Bórrala si quieres volver a crearla.");
            return;
        }

        var dron = Object.FindAnyObjectByType<MovimientoDron>();
        var camara = Object.FindAnyObjectByType<CamaraSeguridad>();
        if (dron == null || camara == null)
        {
            Debug.LogWarning("Hacen falta un dron y una cámara de seguridad: usa antes las otras opciones del menú.");
            return;
        }

        if (dron.GetComponent<InteraccionDron>() == null) Undo.AddComponent<InteraccionDron>(dron.gameObject);

        var zona = new GameObject(NombreZona);
        Undo.RegisterCreatedObjectUndo(zona, "Añadir terminales y puerta");

        // Muros bajos alrededor del ascensor, con un hueco de 2 m para la puerta.
        Material pared = CreadorSalaPruebas.ObtenerMaterial("M_Pared", new Color(0.75f, 0.78f, 0.82f));
        CreadorObjetivoNivel.CrearPieza(zona.transform, "MuroIzquierdo", new Vector3(-9.5f, 0.5f, 4f), new Vector3(1f, 1f, 0.5f), pared, true);
        CreadorObjetivoNivel.CrearPieza(zona.transform, "MuroDerecho", new Vector3(-6f, 0.5f, 4f), new Vector3(2f, 1f, 0.5f), pared, true);
        CreadorObjetivoNivel.CrearPieza(zona.transform, "MuroLateral", new Vector3(-5.25f, 0.5f, 6.125f), new Vector3(0.5f, 1f, 3.75f), pared, true);

        GameObject puerta = Colocar("PuertaHackeable", CrearPuerta, zona.transform, new Vector3(-8f, 0f, 4f));
        GameObject terminalPuerta = Colocar("Terminal", CrearTerminal, zona.transform, new Vector3(0f, 0f, 7f));
        GameObject terminalCamara = Colocar("Terminal", CrearTerminal, zona.transform, new Vector3(-1f, 0f, -6.8f));
        // Dentro del ascensor, para poder salir si se cierra la puerta y no se tiene la tarjeta.
        GameObject terminalSalida = Colocar("Terminal", CrearTerminal, zona.transform, new Vector3(-6.1f, 0f, 7.2f));
        terminalPuerta.name = "TerminalPuerta";
        terminalCamara.name = "TerminalCamara";
        terminalSalida.name = "TerminalSalida";

        CreadorCamaraSeguridad.Asignar(terminalPuerta.GetComponent<Terminal>(), "objetivo", puerta.GetComponent<PuertaHackeable>());
        CreadorCamaraSeguridad.Asignar(terminalSalida.GetComponent<Terminal>(), "objetivo", puerta.GetComponent<PuertaHackeable>());
        CreadorCamaraSeguridad.Asignar(terminalCamara.GetComponent<Terminal>(), "objetivo", camara);

        EditorSceneManager.MarkSceneDirty(zona.scene);
        Selection.activeGameObject = zona;
        Debug.Log("Terminales y puerta añadidos. Guarda la escena con Ctrl+S.");
    }

    private static GameObject Colocar(string nombre, Func<GameObject> crear, Transform padre, Vector3 posicion)
    {
        string ruta = $"{Prefabs}/{nombre}.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
        if (prefab == null)
        {
            GameObject modelo = crear();
            modelo.name = nombre;
            prefab = PrefabUtility.SaveAsPrefabAsset(modelo, ruta);
            Object.DestroyImmediate(modelo);
        }

        var copia = (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre);
        copia.transform.position = posicion;
        return copia;
    }

    private static GameObject CrearPuerta()
    {
        var raiz = new GameObject();
        Material material = CreadorSalaPruebas.ObtenerMaterial("M_Puerta", new Color(0.9f, 0.45f, 0.1f));
        // Más fina y algo más baja que el muro, para esconderse dentro de él al abrirse.
        GameObject hoja = CreadorObjetivoNivel.CrearPieza(raiz.transform, "Hoja",
            new Vector3(0f, 0.475f, 0f), new Vector3(2f, 0.95f, 0.3f), material, true);

        var hueco = raiz.AddComponent<BoxCollider>();
        hueco.isTrigger = true;
        hueco.center = new Vector3(0f, 0.5f, 0f);
        hueco.size = new Vector3(2f, 1f, 0.6f);

        var puerta = raiz.AddComponent<PuertaHackeable>();
        var serializado = new SerializedObject(puerta);
        serializado.FindProperty("hoja").objectReferenceValue = hoja.transform;
        serializado.FindProperty("duracionHackeo").floatValue = 10f;
        serializado.ApplyModifiedPropertiesWithoutUndo();
        return raiz;
    }

    private static GameObject CrearTerminal()
    {
        var raiz = new GameObject();
        Material material = CreadorSalaPruebas.ObtenerMaterial("M_Terminal", new Color(0.2f, 0.23f, 0.28f));
        CreadorObjetivoNivel.CrearPieza(raiz.transform, "Base", new Vector3(0f, 0.45f, 0f), new Vector3(0.7f, 0.9f, 0.5f), material, true);
        GameObject pantalla = CreadorObjetivoNivel.CrearPieza(raiz.transform, "Pantalla",
            new Vector3(0f, 1.05f, 0f), new Vector3(0.75f, 0.06f, 0.55f), ObtenerMaterialPantalla(), false);
        pantalla.transform.localRotation = Quaternion.Euler(-30f, 0f, 0f);

        // Zona desde la que se puede hackear.
        var zona = raiz.AddComponent<BoxCollider>();
        zona.isTrigger = true;
        zona.center = new Vector3(0f, 0.75f, 0f);
        zona.size = new Vector3(2.6f, 1.5f, 2.4f);

        CreadorCamaraSeguridad.Asignar(raiz.AddComponent<Terminal>(), "pantalla", pantalla.GetComponent<Renderer>());
        return raiz;
    }

    // Shader Unlit: no le afectan las luces, así que la pantalla parece encendida.
    private static Material ObtenerMaterialPantalla()
    {
        const string ruta = "Assets/_Project/Materials/M_PantallaTerminal.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material != null) return material;

        material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        material.SetColor("_BaseColor", new Color(0.1f, 0.85f, 0.95f));
        AssetDatabase.CreateAsset(material, ruta);
        return material;
    }
}
