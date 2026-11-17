using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;

public class StructureGeneratorWindow : EditorWindow
{
    // ==========================================
    // YOUR ORIGINAL ASSET LIBRARY (100% PRESERVED)
    // ==========================================
    [Header("Wood")]
    public GameObject w_SolidCrate, w_FrameCrate, w_PlankCrate, w_Plank, w_Pillar, w_Triangle, w_Boulder, w_Small;

    [Header("Stone")]
    public GameObject s_Crate, s_Plank, s_Pillar, s_Triangle, s_Boulder, s_Small;

    [Header("Ice")]
    public GameObject i_Crate, i_Plank, i_Pillar, i_Triangle, i_Boulder, i_Small;

    [Header("Extras")]
    public GameObject tnt;
    public GameObject[] enemyPrefabs = new GameObject[0];

    // ==========================================
    // NEW: DYNAMIC CUSTOM OBJECT LIBRARY
    // ==========================================
    public List<string> customKeys = new List<string>();
    public List<GameObject> customPrefabs = new List<GameObject>();

    private Vector2 scrollPos;

    // The lists that hold the scripts and their checkbox states!
    private List<StructureBlueprint> allBlueprints = new List<StructureBlueprint>();
    private List<bool> blueprintSelections = new List<bool>();

    [MenuItem("BitterBirds/Ultimate Structure Builder")]
    public static void ShowWindow()
    {
        GetWindow<StructureGeneratorWindow>("Structure Builder");
    }

    private void OnEnable()
    {
        // 1. Load your original saved prefabs (Keys unchanged!)
        w_SolidCrate = LoadSavedPrefab("w_SolidCrate"); w_FrameCrate = LoadSavedPrefab("w_FrameCrate");
        w_PlankCrate = LoadSavedPrefab("w_PlankCrate"); w_Plank = LoadSavedPrefab("w_Plank");
        w_Pillar = LoadSavedPrefab("w_Pillar"); w_Triangle = LoadSavedPrefab("w_Triangle");
        w_Boulder = LoadSavedPrefab("w_Boulder"); w_Small = LoadSavedPrefab("w_Small");

        s_Crate = LoadSavedPrefab("s_Crate"); s_Plank = LoadSavedPrefab("s_Plank");
        s_Pillar = LoadSavedPrefab("s_Pillar"); s_Triangle = LoadSavedPrefab("s_Triangle");
        s_Boulder = LoadSavedPrefab("s_Boulder"); s_Small = LoadSavedPrefab("s_Small");

        i_Crate = LoadSavedPrefab("i_Crate"); i_Plank = LoadSavedPrefab("i_Plank");
        i_Pillar = LoadSavedPrefab("i_Pillar"); i_Triangle = LoadSavedPrefab("i_Triangle");
        i_Boulder = LoadSavedPrefab("i_Boulder"); i_Small = LoadSavedPrefab("i_Small");

        tnt = LoadSavedPrefab("tnt");

        int enemyCount = EditorPrefs.GetInt("enemyPrefabs_Count", 0);
        enemyPrefabs = new GameObject[enemyCount];
        for (int i = 0; i < enemyCount; i++) enemyPrefabs[i] = LoadSavedPrefab("enemyPrefabs_" + i);

        // 2. Load any dynamic custom items you add
        customKeys.Clear();
        customPrefabs.Clear();
        int customCount = EditorPrefs.GetInt("CustomItems_Count", 0);
        for (int i = 0; i < customCount; i++)
        {
            customKeys.Add(EditorPrefs.GetString("CustomKey_" + i, "new_item"));
            customPrefabs.Add(LoadSavedPrefab("CustomPrefab_" + i));
        }

        // 3. Automatically find all your custom building scripts!
        FindAllBlueprints();
    }

    private void FindAllBlueprints()
    {
        allBlueprints.Clear();
        blueprintSelections.Clear();

        var types = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(StructureBlueprint)));

        foreach (var type in types)
        {
            StructureBlueprint blueprint = (StructureBlueprint)System.Activator.CreateInstance(type);
            allBlueprints.Add(blueprint);
        }

        allBlueprints = allBlueprints.OrderBy(b => b.Name).ToList();

        for (int i = 0; i < allBlueprints.Count; i++)
        {
            blueprintSelections.Add(true);
        }
    }

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        // ===============================================
        // NEW: DYNAMIC CUSTOM OBJECT SECTION
        // ===============================================
        GUILayout.Space(5);
        GUI.backgroundColor = new Color(0.4f, 0.8f, 1f);
        GUILayout.BeginVertical("box");
        GUI.backgroundColor = Color.white;

        GUILayout.Label("CUSTOM OBJECTS (No Script Editing Required!)", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Add items here, type a name, and drag a prefab. Spawn in blueprints using: tools.Spawn(\"name\", x, y, parent);", MessageType.Info);
        GUILayout.Space(5);

        EditorGUI.BeginChangeCheck();
        for (int i = 0; i < customKeys.Count; i++)
        {
            GUILayout.BeginHorizontal();
            customKeys[i] = EditorGUILayout.TextField(customKeys[i], GUILayout.Width(140));
            customPrefabs[i] = (GameObject)EditorGUILayout.ObjectField(customPrefabs[i], typeof(GameObject), false);

            GUI.backgroundColor = Color.red;
            if (GUILayout.Button("X", GUILayout.Width(25)))
            {
                customKeys.RemoveAt(i);
                customPrefabs.RemoveAt(i);
                SaveCustomLibrary();
                GUIUtility.ExitGUI();
            }
            GUI.backgroundColor = Color.white;
            GUILayout.EndHorizontal();
        }

        GUILayout.Space(5);
        GUI.backgroundColor = Color.cyan;
        if (GUILayout.Button("+ ADD NEW MATERIAL / OBJECT", GUILayout.Height(30)))
        {
            customKeys.Add("new_item_" + customKeys.Count);
            customPrefabs.Add(null);
            SaveCustomLibrary();
        }
        GUI.backgroundColor = Color.white;

        if (EditorGUI.EndChangeCheck())
        {
            SaveCustomLibrary();
        }

        GUILayout.EndVertical();

        // ===============================================
        // ORIGINAL STATIC ASSETS (UNTOUCHED)
        // ===============================================
        GUILayout.Space(15);
        GUILayout.Label("ASSIGN PREFABS (Auto-Saves)", EditorStyles.boldLabel);

        // --- WOOD ---
        GUILayout.Label("--- WOOD ---", EditorStyles.boldLabel);
        w_SolidCrate = DrawAndSaveSlot("Wood Crate", w_SolidCrate, "w_SolidCrate");
        w_FrameCrate = DrawAndSaveSlot("Wood Frame", w_FrameCrate, "w_FrameCrate");
        w_PlankCrate = DrawAndSaveSlot("Wood Plank Crate", w_PlankCrate, "w_PlankCrate");
        w_Plank = DrawAndSaveSlot("Wood Plank (6x1)", w_Plank, "w_Plank");
        w_Pillar = DrawAndSaveSlot("Wood Pillar (1x6)", w_Pillar, "w_Pillar");
        w_Triangle = DrawAndSaveSlot("Wood Triangle", w_Triangle, "w_Triangle");
        w_Boulder = DrawAndSaveSlot("Wood Boulder", w_Boulder, "w_Boulder");
        w_Small = DrawAndSaveSlot("Small Wood", w_Small, "w_Small");

        // --- STONE ---
        GUILayout.Space(5); GUILayout.Label("--- STONE ---", EditorStyles.boldLabel);
        s_Crate = DrawAndSaveSlot("Stone Crate", s_Crate, "s_Crate");
        s_Plank = DrawAndSaveSlot("Stone Plank (6x1)", s_Plank, "s_Plank");
        s_Pillar = DrawAndSaveSlot("Stone Pillar (1x6)", s_Pillar, "s_Pillar");
        s_Triangle = DrawAndSaveSlot("Stone Triangle", s_Triangle, "s_Triangle");
        s_Boulder = DrawAndSaveSlot("Stone Boulder", s_Boulder, "s_Boulder");
        s_Small = DrawAndSaveSlot("Small Stone", s_Small, "s_Small");

        // --- ICE ---
        GUILayout.Space(5); GUILayout.Label("--- ICE ---", EditorStyles.boldLabel);
        i_Crate = DrawAndSaveSlot("Ice Crate", i_Crate, "i_Crate");
        i_Plank = DrawAndSaveSlot("Ice Plank (6x1)", i_Plank, "i_Plank");
        i_Pillar = DrawAndSaveSlot("Ice Pillar (1x6)", i_Pillar, "i_Pillar");
        i_Triangle = DrawAndSaveSlot("Ice Triangle", i_Triangle, "i_Triangle");
        i_Boulder = DrawAndSaveSlot("Ice Boulder", i_Boulder, "i_Boulder");
        i_Small = DrawAndSaveSlot("Small Ice", i_Small, "i_Small");

        // --- EXTRAS ---
        GUILayout.Space(5); GUILayout.Label("--- HAZARDS & ENEMIES ---", EditorStyles.boldLabel);
        tnt = DrawAndSaveSlot("TNT Block", tnt, "tnt");

        EditorGUI.BeginChangeCheck();
        SerializedObject so = new SerializedObject(this);
        EditorGUILayout.PropertyField(so.FindProperty("enemyPrefabs"), new GUIContent("Enemy Array"), true);
        if (EditorGUI.EndChangeCheck())
        {
            so.ApplyModifiedProperties();
            EditorPrefs.SetInt("enemyPrefabs_Count", enemyPrefabs.Length);
            for (int i = 0; i < enemyPrefabs.Length; i++) SavePrefabPath("enemyPrefabs_" + i, enemyPrefabs[i]);
        }

        // ===============================================
        // THE CHECKBOX GENERATOR UI
        // ===============================================
        GUILayout.Space(30);
        GUILayout.Label("SELECT STRUCTURES TO BUILD", EditorStyles.boldLabel);

        if (allBlueprints.Count > 0)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Select All"))
            {
                for (int i = 0; i < blueprintSelections.Count; i++) blueprintSelections[i] = true;
            }
            if (GUILayout.Button("Select None"))
            {
                for (int i = 0; i < blueprintSelections.Count; i++) blueprintSelections[i] = false;
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            GUILayout.BeginVertical("box");
            for (int i = 0; i < allBlueprints.Count; i++)
            {
                blueprintSelections[i] = EditorGUILayout.ToggleLeft(" " + allBlueprints[i].Name, blueprintSelections[i]);
            }
            GUILayout.EndVertical();

            GUILayout.Space(10);

            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("GENERATE CHECKED STRUCTURES", GUILayout.Height(40)))
            {
                int generatedCount = 0;

                for (int i = 0; i < allBlueprints.Count; i++)
                {
                    if (blueprintSelections[i])
                    {
                        GenerateStructure(allBlueprints[i]);
                        generatedCount++;
                    }
                }

                if (generatedCount > 0)
                {
                    AssetDatabase.Refresh();
                    Debug.Log($"<color=green>SUCCESS:</color> Generated {generatedCount} selected structures in Assets/Resources/EpicStructures!");
                }
                else
                {
                    Debug.LogWarning("You didn't check any structures to build!");
                }
            }
            GUI.backgroundColor = Color.white;
        }
        else
        {
            GUILayout.Label("No Structure Blueprints found! Create a script that uses 'StructureBlueprint'.", EditorStyles.helpBox);
        }

        EditorGUILayout.EndScrollView();
    }

    private void SaveCustomLibrary()
    {
        EditorPrefs.SetInt("CustomItems_Count", customKeys.Count);
        for (int i = 0; i < customKeys.Count; i++)
        {
            EditorPrefs.SetString("CustomKey_" + i, customKeys[i]);
            SavePrefabPath("CustomPrefab_" + i, customPrefabs[i]);
        }
    }

    private void GenerateStructure(StructureBlueprint blueprint)
    {
        string folder = "Assets/Resources/EpicStructures";
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        GameObject parent = new GameObject(blueprint.Name);

        blueprint.Build(this, parent);

        string path = $"{folder}/{blueprint.Name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(parent, path);
        DestroyImmediate(parent);
    }

    // --- SAVING HELPERS ---
    private GameObject DrawAndSaveSlot(string label, GameObject currentObj, string saveKey)
    {
        GameObject newObj = (GameObject)EditorGUILayout.ObjectField(label, currentObj, typeof(GameObject), false);
        if (newObj != currentObj) SavePrefabPath(saveKey, newObj);
        return newObj;
    }

    private void SavePrefabPath(string key, GameObject obj)
    {
        if (obj != null) EditorPrefs.SetString(key, AssetDatabase.GetAssetPath(obj));
        else EditorPrefs.DeleteKey(key);
    }

    private GameObject LoadSavedPrefab(string key)
    {
        if (EditorPrefs.HasKey(key)) return AssetDatabase.LoadAssetAtPath<GameObject>(EditorPrefs.GetString(key));
        return null;
    }

    // =========================================================
    // PUBLIC HELPERS (Your Blueprint Scripts need these!)
    // =========================================================

    public GameObject GetCustom(string key)
    {
        int index = customKeys.IndexOf(key);
        if (index != -1 && index < customPrefabs.Count && customPrefabs[index] != null)
        {
            return customPrefabs[index];
        }
        Debug.LogError($"<color=red>Structure Builder:</color> Custom item '{key}' is missing or empty!");
        return null;
    }


    // =========================================================
    // PUBLIC HELPERS (With Rotation, Flipping, and Stable Balloons!)
    // =========================================================

    public GameObject Spawn(string customKey, float x, float y, GameObject parent, float rotationZ = 0f, bool flipX = false)
    {
        GameObject prefab = GetCustom(customKey);
        if (prefab != null) return Spawn(prefab, x, y, parent, rotationZ, flipX);
        return null;
    }

    public GameObject Spawn(GameObject prefab, float x, float y, GameObject parent, float rotationZ = 0f, bool flipX = false)
    {
        if (prefab == null) return null;

        // Spawn with rotation!
        Quaternion rot = Quaternion.Euler(0, 0, rotationZ);
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        obj.transform.position = new Vector2(x, y);
        obj.transform.rotation = rot;
        obj.transform.parent = parent.transform;

        // Flip horizontally if requested (Perfect for Ramps!)
        if (flipX)
        {
            Vector3 s = obj.transform.localScale;
            obj.transform.localScale = new Vector3(-Mathf.Abs(s.x), s.y, s.z);
        }

        return obj;
    }

    public void SpawnRandomEnemy(float x, float y, GameObject parent)
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        Spawn(enemyPrefabs[randomIndex], x, y, parent);
    }

    public GameObject AttachBalloon(string balloonName, string threadName, GameObject targetObject, float xOffset = 0f, float threadHeight = 2f)
    {
        if (targetObject == null) return null;

        Vector3 targetPos = targetObject.transform.position;
        float attachX = targetPos.x + xOffset;
        float balloonY = targetPos.y + 0.5f + threadHeight + 0.5f;

        // 1. Spawn the balloon inside the level
        GameObject balloon = Spawn(balloonName, attachX, balloonY, targetObject.transform.parent.gameObject);

        // 2. CRUCIAL: Spawn the thread AS A CHILD OF THE BALLOON!
        GameObject thread = Spawn(threadName, attachX, targetPos.y + 1.5f, balloon);

        if (balloon != null)
        {
            DistanceJoint2D[] strayJoints = balloon.GetComponents<DistanceJoint2D>();
            foreach (var j in strayJoints) DestroyImmediate(j);

            DistanceJoint2D rope = balloon.AddComponent<DistanceJoint2D>();
            rope.connectedBody = targetObject.GetComponent<Rigidbody2D>();

            // ==============================================================
            // --- THE PENDULUM FIX: TIE KNOT TO THE BOTTOM OF THE BALLOON! ---
            // ==============================================================
            rope.anchor = new Vector2(0f, -0.5f); // Moves knot from center to bottom!

            rope.autoConfigureConnectedAnchor = false;

            Vector3 worldKnot = new Vector3(attachX, targetPos.y + 0.5f, 0);
            Vector2 localAnchor = targetObject.transform.InverseTransformPoint(worldKnot);
            rope.connectedAnchor = localAnchor;

            rope.autoConfigureDistance = false;
            rope.distance = threadHeight + 0.5f;
            rope.maxDistanceOnly = true;

            if (thread != null)
            {
                RopeFollow rf = thread.AddComponent<RopeFollow>();
                rf.connectedPlank = targetObject.transform;
                rf.localKnotOffset = localAnchor;
            }
        }

        return balloon;
    }


    // =========================================================
    // SCALE-PROOF ROPE CONNECTOR (Uses World Coordinates!)
    // =========================================================
    public void TieRope(GameObject topObject, GameObject bottomObject, float worldX)
    {
        if (topObject == null || bottomObject == null) return;

        // 1. Pick the exact world points for top and bottom along the vertical line
        float topWorldY = topObject.transform.position.y - 0.5f;
        float bottomWorldY = bottomObject.transform.position.y + 1.0f;

        Vector3 worldPointTop = new Vector3(worldX, topWorldY, 0);
        Vector3 worldPointBottom = new Vector3(worldX, bottomWorldY, 0);

        // 2. Add the Joint to the top object
        DistanceJoint2D rope = topObject.AddComponent<DistanceJoint2D>();
        rope.connectedBody = bottomObject.GetComponent<Rigidbody2D>();

        rope.autoConfigureConnectedAnchor = false;

        // 3. THE MAGIC: InverseTransformPoint automatically handles Scale X: 2 and Scale X: 1.93!
        rope.anchor = topObject.transform.InverseTransformPoint(worldPointTop);
        rope.connectedAnchor = bottomObject.transform.InverseTransformPoint(worldPointBottom);

        rope.autoConfigureDistance = false;
        rope.distance = Mathf.Abs(topWorldY - bottomWorldY);
        rope.maxDistanceOnly = true;
    }
}