using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

// Menu "Livreur > Construire la scène" : monte toute la scène automatiquement.
public static class ConstruireScene
{
    [MenuItem("Livreur/Construire la scène")]
    static void Construire()
    {
        AjouterTag("Colis");
        AjouterTag("Livraison");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Sol
        GameObject sol = GameObject.CreatePrimitive(PrimitiveType.Plane);
        sol.name = "Sol";
        sol.transform.localScale = new Vector3(2f, 1f, 2f);
        Colorer(sol, new Color(0.6f, 0.6f, 0.6f));

        // Murs autour de l'arène (assez hauts pour ne pas sauter par-dessus)
        CreerMuret(new Vector3(0f, 1.5f, 10.25f), new Vector3(21f, 3f, 0.5f));
        CreerMuret(new Vector3(0f, 1.5f, -10.25f), new Vector3(21f, 3f, 0.5f));
        CreerMuret(new Vector3(10.25f, 1.5f, 0f), new Vector3(0.5f, 3f, 21f));
        CreerMuret(new Vector3(-10.25f, 1.5f, 0f), new Vector3(0.5f, 3f, 21f));

        // Murets
        CreerMuret(new Vector3(0f, 0.4f, 3f), new Vector3(8f, 0.8f, 0.5f));
        CreerMuret(new Vector3(-4f, 0.4f, -3f), new Vector3(8f, 0.8f, 0.5f));
        CreerMuret(new Vector3(4f, 0.4f, -6f), new Vector3(0.5f, 0.8f, 6f));

        // Joueur
        GameObject joueur = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        joueur.name = "Joueur";
        joueur.transform.position = new Vector3(0f, 1f, -8f);
        Colorer(joueur, new Color(0.85f, 0.75f, 0.6f)); // corps beige
        Rigidbody rb = joueur.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // Matériau sans frottement : le joueur ne reste plus "collé" aux murs
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        PhysicsMaterial glisse = new PhysicsMaterial("SansFrottement");
        glisse.dynamicFriction = 0f;
        glisse.staticFriction = 0f;
        glisse.frictionCombine = PhysicsMaterialCombine.Minimum;
        AssetDatabase.CreateAsset(glisse, "Assets/Prefabs/SansFrottement.physicMaterial");
        joueur.GetComponent<Collider>().sharedMaterial = glisse;
        Joueur scriptJoueur = joueur.AddComponent<Joueur>();

        GameObject dos = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dos.name = "ColisSurLeDos";
        Object.DestroyImmediate(dos.GetComponent<Collider>());
        dos.transform.SetParent(joueur.transform);
        dos.transform.localPosition = new Vector3(0f, 1.7f, 0f);
        dos.transform.localScale = Vector3.one * 0.5f;
        Colorer(dos, new Color(0.55f, 0.35f, 0.15f));
        scriptJoueur.colisSurLeDos = dos;

        // Tenue de facteur (juste de la déco, sans collider)
        Color bleuFacteur = new Color(0.1f, 0.15f, 0.5f);
        Color jaune = new Color(1f, 0.8f, 0.1f);
        Deco(joueur, "Casquette", PrimitiveType.Cylinder, new Vector3(0f, 1f, 0f), new Vector3(0.75f, 0.12f, 0.75f), bleuFacteur);
        Deco(joueur, "Visiere", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0.4f), new Vector3(0.5f, 0.05f, 0.35f), bleuFacteur);
        Deco(joueur, "Badge", PrimitiveType.Cube, new Vector3(0f, 1.05f, 0.37f), new Vector3(0.15f, 0.12f, 0.05f), jaune);
        // Sacoche collée sur la hanche droite + sangle fine en travers du ventre
        Deco(joueur, "Sacoche", PrimitiveType.Cube, new Vector3(0.5f, -0.45f, 0f), new Vector3(0.15f, 0.4f, 0.5f), new Color(0.45f, 0.25f, 0.1f));
        // Bandoulière tout autour du corps : 24 petits morceaux posés en anneau penché
        GameObject sangle = new GameObject("Bandouliere");
        sangle.transform.SetParent(joueur.transform);
        sangle.transform.localPosition = Vector3.zero;
        float rayon = 0.51f;
        float pente = Mathf.Tan(35f * Mathf.Deg2Rad);
        int morceaux = 24;
        for (int i = 0; i < morceaux; i++)
        {
            float a = i * Mathf.PI * 2f / morceaux;
            Vector3 pos = new Vector3(rayon * Mathf.Cos(a), -0.1f - rayon * Mathf.Cos(a) * pente, rayon * Mathf.Sin(a));
            Vector3 tangente = new Vector3(-Mathf.Sin(a), Mathf.Sin(a) * pente, Mathf.Cos(a));
            Vector3 dehors = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            GameObject m = Deco(sangle, "Morceau", PrimitiveType.Cube, pos, new Vector3(0.07f, 0.03f, 0.16f), new Color(0.3f, 0.15f, 0.05f));
            m.transform.localRotation = Quaternion.LookRotation(tangente, dehors);
        }
        Deco(joueur, "OeilGauche", PrimitiveType.Sphere, new Vector3(-0.18f, 0.6f, 0.45f), Vector3.one * 0.15f, Color.white);
        Deco(joueur, "OeilDroit", PrimitiveType.Sphere, new Vector3(0.18f, 0.6f, 0.45f), Vector3.one * 0.15f, Color.white);
        // Moustache mexicaine : un morceau au milieu + deux pointes qui tombent
        Color brun = new Color(0.15f, 0.08f, 0.03f);
        Deco(joueur, "Moustache", PrimitiveType.Cube, new Vector3(0f, 0.4f, 0.48f), new Vector3(0.36f, 0.09f, 0.06f), brun);
        Deco(joueur, "MoustacheGauche", PrimitiveType.Cube, new Vector3(-0.22f, 0.3f, 0.45f), new Vector3(0.07f, 0.25f, 0.06f), brun).transform.localRotation = Quaternion.Euler(0f, 0f, -20f);
        Deco(joueur, "MoustacheDroite", PrimitiveType.Cube, new Vector3(0.22f, 0.3f, 0.45f), new Vector3(0.07f, 0.25f, 0.06f), brun).transform.localRotation = Quaternion.Euler(0f, 0f, 20f);

        // Prefab Colis
        GameObject colis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        colis.name = "Colis";
        colis.transform.localScale = Vector3.one * 0.6f;
        colis.GetComponent<Collider>().isTrigger = true;
        colis.tag = "Colis";
        colis.AddComponent<Couleur>();
        Colorer(colis, new Color(0.55f, 0.35f, 0.15f));
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        GameObject prefabColis = PrefabUtility.SaveAsPrefabAsset(colis, "Assets/Prefabs/Colis.prefab");
        Object.DestroyImmediate(colis);

        // Prefab Zone de livraison
        GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        zone.name = "ZoneLivraison";
        zone.transform.localScale = new Vector3(2.5f, 0.05f, 2.5f);
        Object.DestroyImmediate(zone.GetComponent<Collider>());
        BoxCollider bc = zone.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(1f, 40f, 1f); // trigger haut pour bien toucher le joueur
        zone.tag = "Livraison";
        zone.AddComponent<Couleur>();
        zone.AddComponent<ZoneMobile>();
        GameObject prefabZone = PrefabUtility.SaveAsPrefabAsset(zone, "Assets/Prefabs/ZoneLivraison.prefab");
        Object.DestroyImmediate(zone);

        // Interface
        GameObject canvasGO = new GameObject("Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();
        // Comme dans le cours : textes en haut à gauche, en gras, taille 27
        Text tVies = CreerTexte(canvasGO, "TexteVies", new Vector2(150f, -50f));
        Text tTemps = CreerTexte(canvasGO, "TexteTemps", new Vector2(150f, -90f));
        Text tFin = CreerTexte(canvasGO, "TexteFin", Vector2.zero);
        // Le message de fin : gros et au milieu de l'écran
        tFin.fontSize = 60;
        tFin.alignment = TextAnchor.MiddleCenter;
        tFin.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        tFin.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        tFin.rectTransform.sizeDelta = new Vector2(900f, 200f);
        Text tListe = CreerTexte(canvasGO, "TexteListe", new Vector2(150f, -190f));

        // Objet Jeu
        GameObject jeu = new GameObject("Jeu");
        Generateur gen = jeu.AddComponent<Generateur>();
        gen.colis = prefabColis;
        gen.zone = prefabZone;
        GestionPartie gestion = jeu.AddComponent<GestionPartie>();
        gestion.generateur = gen;
        gestion.texteListe = tListe;
        gestion.texteVies = tVies;
        gestion.texteTemps = tTemps;
        gestion.texteFin = tFin;
        scriptJoueur.gestion = gestion;

        // Caméra
        Camera cam = Camera.main;
        // Caméra fixe qui voit toute l'arène
        cam.transform.position = new Vector3(0f, 18f, -16f);
        cam.transform.LookAt(new Vector3(0f, 0f, -1f));

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/SampleScene.unity");
        Debug.Log("Scène du Livreur pressé construite et enregistrée !");
    }

    static void CreerMuret(Vector3 pos, Vector3 taille)
    {
        GameObject m = GameObject.CreatePrimitive(PrimitiveType.Cube);
        m.name = "Muret";
        m.transform.position = pos;
        m.transform.localScale = taille;
        Colorer(m, new Color(0.8f, 0.3f, 0.2f));
    }

    static Text CreerTexte(GameObject parent, string nom, Vector2 pos)
    {
        GameObject go = new GameObject(nom);
        go.transform.SetParent(parent.transform, false);
        Text t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 27;
        t.fontStyle = FontStyle.Bold;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.rectTransform.anchorMin = new Vector2(0f, 1f);
        t.rectTransform.anchorMax = new Vector2(0f, 1f);
        t.rectTransform.sizeDelta = new Vector2(250f, 30f);
        t.rectTransform.anchoredPosition = pos;
        return t;
    }

    static GameObject Deco(GameObject parent, string nom, PrimitiveType forme, Vector3 pos, Vector3 taille, Color c)
    {
        GameObject go = GameObject.CreatePrimitive(forme);
        go.name = nom;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent.transform);
        go.transform.localPosition = pos;
        go.transform.localScale = taille;
        Colorer(go, c);
        return go;
    }

    static void Colorer(GameObject go, Color c)
    {
        Renderer r = go.GetComponent<Renderer>();
        Material m = new Material(r.sharedMaterial);
        m.color = c;
        r.sharedMaterial = m;
    }

    static void AjouterTag(string tag)
    {
        SerializedObject tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        }
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tm.ApplyModifiedProperties();
    }
}
