using UnityEngine;
using UnityEditor;
using UnityEngine.U2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class StructureGeneratorWindow : EditorWindow
{
    // ==========================================
    // 1. ORIGINAL BASE ASSETS (100% PRESERVED KEYS)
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
    [Header("Terrain")]
    public SpriteShape terrainProfile; // Drag RockHill_Profile here ONCE!

    // ==========================================
    // 2. DYNAMIC CUSTOM OBJECT LIBRARY
    // ==========================================
    public List<string> customKeys = new List<string>();
    public List<GameObject> customPrefabs = new List<GameObject>();

    // UI State
    private Vector2 scrollPos;
    private string customSearch = "";
    private string blueprintSearch = "";

    private bool foldCustom, foldWood, foldStone, foldIce, foldExtras, foldBlueprints;

    private List<StructureBlueprint> allBlueprints = new List<StructureBlueprint>();
    private List<bool> blueprintSelections = new List<bool>();

    private const string OutputFolder = "Assets/Resources/EpicStructures";

    [MenuItem("BitterBirds/Ultimate Structure Builder")]
    public static void ShowWindow()
    {
        GetWindow<StructureGeneratorWindow>("Structure Builder");
    }

    private void OnEnable()
    {
        // Load foldout states (Clean default: Custom & Blueprints open, Base collapsed)
        foldCustom = EditorPrefs.GetBool("SB_Fold_Custom", true);
        foldWood = EditorPrefs.GetBool("SB_Fold_Wood", false);
        foldStone = EditorPrefs.GetBool("SB_Fold_Stone", false);
        foldIce = EditorPrefs.GetBool("SB_Fold_Ice", false);
        foldExtras = EditorPrefs.GetBool("SB_Fold_Extras", false);
        foldBlueprints = EditorPrefs.GetBool("SB_Fold_Blueprints", true);

        // Load original saved prefabs (Exact original keys!)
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

        if (EditorPrefs.HasKey("terrainProfile"))
            terrainProfile = AssetDatabase.LoadAssetAtPath<SpriteShape>(EditorPrefs.GetString("terrainProfile"));

        int enemyCount = EditorPrefs.GetInt("enemyPrefabs_Count", 0);
        enemyPrefabs = new GameObject[enemyCount];
        for (int i = 0; i < enemyCount; i++) enemyPrefabs[i] = LoadSavedPrefab("enemyPrefabs_" + i);

        // Load dynamic custom items (Exact original keys!)
        customKeys.Clear();
        customPrefabs.Clear();
        int customCount = EditorPrefs.GetInt("CustomItems_Count", 0);
        for (int i = 0; i < customCount; i++)
        {
            customKeys.Add(EditorPrefs.GetString("CustomKey_" + i, "new_item_" + i));
            customPrefabs.Add(LoadSavedPrefab("CustomPrefab_" + i));
        }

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

        // NATURAL SORT: Level_1, Level_2 ... Level_9, Level_10 ... Level_15!
        allBlueprints = allBlueprints.OrderBy(b => NaturalSortKey(b.Name)).ToList();

        for (int i = 0; i < allBlueprints.Count; i++)
        {
            bool saved = EditorPrefs.GetBool("SB_BP_" + allBlueprints[i].Name, true);
            blueprintSelections.Add(saved);
        }
    }

    private static string NaturalSortKey(string input)
    {
        return Regex.Replace(input ?? "", @"\d+", m => m.Value.PadLeft(10, '0'));
    }

    private void OnGUI()
    {
        // Top Utility Bar
        GUILayout.BeginHorizontal(EditorStyles.toolbar);
        if (GUILayout.Button("Expand All", EditorStyles.toolbarButton, GUILayout.Width(75))) SetAllFoldouts(true);
        if (GUILayout.Button("Collapse All", EditorStyles.toolbarButton, GUILayout.Width(80))) SetAllFoldouts(false);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("↻ Refresh Blueprints", EditorStyles.toolbarButton, GUILayout.Width(130))) FindAllBlueprints();
        if (GUILayout.Button("Open Output Folder", EditorStyles.toolbarButton, GUILayout.Width(125))) OpenOutputFolder();
        GUILayout.EndHorizontal();

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        GUILayout.Space(6);

        // ===============================================
        // 1. COLLAPSIBLE CUSTOM OBJECTS (WITH DROP ZONE & AUTO-NAME)
        // ===============================================
        foldCustom = DrawFoldoutHeader($"CUSTOM OBJECTS ({customKeys.Count})", foldCustom, "SB_Fold_Custom", new Color(0.25f, 0.55f, 0.75f));
        if (foldCustom)
        {
            GUILayout.BeginVertical("box");

            // Drag & Drop Multi-Add Zone
            DrawDropZone();

            // Search Bar
            GUILayout.BeginHorizontal();
            customSearch = EditorGUILayout.TextField("Search", customSearch);
            if (!string.IsNullOrEmpty(customSearch) && GUILayout.Button("Clear", GUILayout.Width(48))) customSearch = "";
            GUILayout.EndHorizontal();
            GUILayout.Space(4);

            // Detect duplicate names
            var dupKeys = customKeys
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .GroupBy(k => k)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            if (dupKeys.Count > 0)
            {
                EditorGUILayout.HelpBox("Duplicate names found: " + string.Join(", ", dupKeys) + ". Custom names must be unique!", MessageType.Error);
            }

            int removeIndex = -1;
            bool dirtyCustom = false;

            for (int i = 0; i < customKeys.Count; i++)
            {
                string key = customKeys[i] ?? "";
                string prefabName = customPrefabs[i] != null ? customPrefabs[i].name : "";

                if (!string.IsNullOrEmpty(customSearch) &&
                    key.IndexOf(customSearch, System.StringComparison.OrdinalIgnoreCase) < 0 &&
                    prefabName.IndexOf(customSearch, System.StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                bool isDup = dupKeys.Contains(key);
                GUILayout.BeginHorizontal();

                if (isDup) GUI.backgroundColor = new Color(1f, 0.45f, 0.45f);
                string newKey = EditorGUILayout.TextField(key, GUILayout.Width(170));
                if (isDup) GUI.backgroundColor = Color.white;
                if (newKey != key) { customKeys[i] = newKey; dirtyCustom = true; }

                GameObject newPrefab = (GameObject)EditorGUILayout.ObjectField(customPrefabs[i], typeof(GameObject), false);
                if (newPrefab != customPrefabs[i])
                {
                    customPrefabs[i] = newPrefab;
                    // Auto-name if empty or default placeholder!
                    if (newPrefab != null && (string.IsNullOrWhiteSpace(customKeys[i]) || customKeys[i].StartsWith("new_item_")))
                    {
                        customKeys[i] = newPrefab.name;
                    }
                    dirtyCustom = true;
                }

                // 1-Click Auto-Sync Name from Prefab
                GUI.enabled = customPrefabs[i] != null;
                if (GUILayout.Button(new GUIContent("↻", "Auto-name from prefab"), GUILayout.Width(24)))
                {
                    customKeys[i] = customPrefabs[i].name;
                    dirtyCustom = true;
                }
                GUI.enabled = true;

                GUI.backgroundColor = new Color(0.95f, 0.35f, 0.35f);
                if (GUILayout.Button("X", GUILayout.Width(24))) removeIndex = i;
                GUI.backgroundColor = Color.white;

                GUILayout.EndHorizontal();
            }

            if (removeIndex >= 0)
            {
                customKeys.RemoveAt(removeIndex);
                customPrefabs.RemoveAt(removeIndex);
                dirtyCustom = true;
            }

            GUILayout.Space(5);
            GUI.backgroundColor = new Color(0.35f, 0.85f, 0.95f);
            if (GUILayout.Button("+ ADD EMPTY SLOT", GUILayout.Height(26)))
            {
                customKeys.Add("new_item_" + customKeys.Count);
                customPrefabs.Add(null);
                dirtyCustom = true;
            }
            GUI.backgroundColor = Color.white;

            if (dirtyCustom) SaveCustomLibrary();

            GUILayout.EndVertical();
        }

        GUILayout.Space(6);

        // ===============================================
        // 2. COLLAPSIBLE BASE ASSETS (Exact Original Keys!)
        // ===============================================
        foldWood = DrawFoldoutHeader("WOOD (8 Assets)", foldWood, "SB_Fold_Wood", new Color(0.65f, 0.45f, 0.25f));
        if (foldWood)
        {
            GUILayout.BeginVertical("box");
            w_SolidCrate = DrawAndSaveSlot("Wood Crate (2x2)", w_SolidCrate, "w_SolidCrate");
            w_FrameCrate = DrawAndSaveSlot("Wood Frame (2x2)", w_FrameCrate, "w_FrameCrate");
            w_PlankCrate = DrawAndSaveSlot("Wood Plank Crate (2x2)", w_PlankCrate, "w_PlankCrate");
            w_Plank = DrawAndSaveSlot("Wood Plank (6x1)", w_Plank, "w_Plank");
            w_Pillar = DrawAndSaveSlot("Wood Pillar (1x6)", w_Pillar, "w_Pillar");
            w_Triangle = DrawAndSaveSlot("Wood Triangle (1.05)", w_Triangle, "w_Triangle");
            w_Boulder = DrawAndSaveSlot("Wood Boulder (1x1)", w_Boulder, "w_Boulder");
            w_Small = DrawAndSaveSlot("Small Wood (1x1)", w_Small, "w_Small");
            GUILayout.EndVertical();
        }

        GUILayout.Space(4);
        foldStone = DrawFoldoutHeader("STONE (6 Assets)", foldStone, "SB_Fold_Stone", new Color(0.45f, 0.50f, 0.55f));
        if (foldStone)
        {
            GUILayout.BeginVertical("box");
            s_Crate = DrawAndSaveSlot("Stone Crate (2x2)", s_Crate, "s_Crate");
            s_Plank = DrawAndSaveSlot("Stone Plank (6x1)", s_Plank, "s_Plank");
            s_Pillar = DrawAndSaveSlot("Stone Pillar (1x6)", s_Pillar, "s_Pillar");
            s_Triangle = DrawAndSaveSlot("Stone Triangle (1.05)", s_Triangle, "s_Triangle");
            s_Boulder = DrawAndSaveSlot("Stone Boulder (1x1)", s_Boulder, "s_Boulder");
            s_Small = DrawAndSaveSlot("Small Stone (1x1)", s_Small, "s_Small");
            GUILayout.EndVertical();
        }

        GUILayout.Space(4);
        foldIce = DrawFoldoutHeader("ICE (6 Assets)", foldIce, "SB_Fold_Ice", new Color(0.35f, 0.65f, 0.85f));
        if (foldIce)
        {
            GUILayout.BeginVertical("box");
            i_Crate = DrawAndSaveSlot("Ice Crate (2x2)", i_Crate, "i_Crate");
            i_Plank = DrawAndSaveSlot("Ice Plank (6x1)", i_Plank, "i_Plank");
            i_Pillar = DrawAndSaveSlot("Ice Pillar (1x6)", i_Pillar, "i_Pillar");
            i_Triangle = DrawAndSaveSlot("Ice Triangle (1.05)", i_Triangle, "i_Triangle");
            i_Boulder = DrawAndSaveSlot("Ice Boulder (1x1)", i_Boulder, "i_Boulder");
            i_Small = DrawAndSaveSlot("Small Ice (1x1)", i_Small, "i_Small");
            GUILayout.EndVertical();
        }

        GUILayout.Space(4);
        foldExtras = DrawFoldoutHeader($"HAZARDS & ENEMIES ({enemyPrefabs.Length} Enemies)", foldExtras, "SB_Fold_Extras", new Color(0.70f, 0.30f, 0.30f));
        if (foldExtras)
        {
            GUILayout.BeginVertical("box");
            tnt = DrawAndSaveSlot("TNT Block (2x2)", tnt, "tnt");

            SpriteShape newProfile = (SpriteShape)EditorGUILayout.ObjectField("Terrain Profile", terrainProfile, typeof(SpriteShape), false);
            if (newProfile != terrainProfile)
            {
                terrainProfile = newProfile;
                if (terrainProfile != null) EditorPrefs.SetString("terrainProfile", AssetDatabase.GetAssetPath(terrainProfile));
                else EditorPrefs.DeleteKey("terrainProfile");
            }

            EditorGUI.BeginChangeCheck();
            SerializedObject so = new SerializedObject(this);
            EditorGUILayout.PropertyField(so.FindProperty("enemyPrefabs"), new GUIContent("Enemy Array"), true);
            if (EditorGUI.EndChangeCheck())
            {
                so.ApplyModifiedProperties();
                EditorPrefs.SetInt("enemyPrefabs_Count", enemyPrefabs.Length);
                for (int i = 0; i < enemyPrefabs.Length; i++) SavePrefabPath("enemyPrefabs_" + i, enemyPrefabs[i]);
            }
            GUILayout.EndVertical();
        }

        GUILayout.Space(10);

        // ===============================================
        // 3. COLLAPSIBLE BLUEPRINT CHECKLIST (Naturally Sorted + 2-Column!)
        // ===============================================
        int checkedCount = blueprintSelections.Count(x => x);
        foldBlueprints = DrawFoldoutHeader($"STRUCTURES TO BUILD ({checkedCount}/{allBlueprints.Count} Selected)", foldBlueprints, "SB_Fold_Blueprints", new Color(0.25f, 0.60f, 0.35f));
        if (foldBlueprints)
        {
            GUILayout.BeginVertical("box");
            if (allBlueprints.Count > 0)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Select All", GUILayout.Width(90))) SetAllBlueprints(true);
                if (GUILayout.Button("Select None", GUILayout.Width(90))) SetAllBlueprints(false);
                blueprintSearch = EditorGUILayout.TextField(blueprintSearch);
                if (!string.IsNullOrEmpty(blueprintSearch) && GUILayout.Button("X", GUILayout.Width(24))) blueprintSearch = "";
                GUILayout.EndHorizontal();
                GUILayout.Space(6);

                // Clean 2-column grid
                List<int> visibleIndices = new List<int>();
                for (int i = 0; i < allBlueprints.Count; i++)
                {
                    if (string.IsNullOrEmpty(blueprintSearch) ||
                        allBlueprints[i].Name.IndexOf(blueprintSearch, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        visibleIndices.Add(i);
                    }
                }

                for (int k = 0; k < visibleIndices.Count; k += 2)
                {
                    GUILayout.BeginHorizontal();
                    DrawBlueprintCheckbox(visibleIndices[k]);
                    if (k + 1 < visibleIndices.Count) DrawBlueprintCheckbox(visibleIndices[k + 1]);
                    else GUILayout.FlexibleSpace();
                    GUILayout.EndHorizontal();
                }
            }
            else
            {
                GUILayout.Label("No Structure Blueprints found!", EditorStyles.helpBox);
            }
            GUILayout.EndVertical();
        }

        GUILayout.Space(8);
        EditorGUILayout.EndScrollView();

        // ===============================================
        // 4. PINNED BOTTOM GENERATE BAR (Always Visible!)
        // ===============================================
        GUILayout.BeginVertical(EditorStyles.helpBox);
        GUI.backgroundColor = checkedCount > 0 ? new Color(0.35f, 0.90f, 0.40f) : Color.gray;
        GUI.enabled = checkedCount > 0;
        if (GUILayout.Button($"GENERATE {checkedCount} CHECKED STRUCTURE{(checkedCount == 1 ? "" : "S")}", GUILayout.Height(38)))
        {
            int count = 0;
            for (int i = 0; i < allBlueprints.Count; i++)
            {
                if (blueprintSelections[i])
                {
                    GenerateStructure(allBlueprints[i]);
                    count++;
                }
            }
            if (count > 0)
            {
                AssetDatabase.Refresh();
                Debug.Log($"<color=green>SUCCESS:</color> Generated {count} selected structure(s) in {OutputFolder}!");
            }
        }
        GUI.enabled = true;
        GUI.backgroundColor = Color.white;
        GUILayout.EndVertical();
    }

    // =========================================================
    // UI HELPERS
    // =========================================================

    private void DrawDropZone()
    {
        Rect dropArea = GUILayoutUtility.GetRect(0f, 40f, GUILayout.ExpandWidth(true));
        GUIStyle style = new GUIStyle(EditorStyles.helpBox)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            fontSize = 11
        };
        GUI.Box(dropArea, "DROP 1 OR MORE PREFABS HERE  →  AUTO-ADD & AUTO-NAME", style);

        Event evt = Event.current;
        if (dropArea.Contains(evt.mousePosition))
        {
            if (evt.type == EventType.DragUpdated)
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                evt.Use();
            }
            else if (evt.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                bool added = false;
                foreach (Object obj in DragAndDrop.objectReferences)
                {
                    if (obj is GameObject go && PrefabUtility.IsPartOfPrefabAsset(go))
                    {
                        if (!customPrefabs.Contains(go))
                        {
                            customKeys.Add(go.name);
                            customPrefabs.Add(go);
                            added = true;
                        }
                    }
                }
                if (added)
                {
                    SaveCustomLibrary();
                    Repaint();
                }
                evt.Use();
            }
        }
    }

    private bool DrawFoldoutHeader(string title, bool state, string prefKey, Color tint)
    {
        Color prev = GUI.backgroundColor;
        GUI.backgroundColor = tint;
        GUILayout.BeginHorizontal(EditorStyles.helpBox);
        GUI.backgroundColor = prev;

        bool newState = EditorGUILayout.Foldout(state, title, true, EditorStyles.foldoutHeader);
        if (newState != state) EditorPrefs.SetBool(prefKey, newState);

        GUILayout.EndHorizontal();
        return newState;
    }

    private void DrawBlueprintCheckbox(int index)
    {
        bool current = blueprintSelections[index];
        bool next = EditorGUILayout.ToggleLeft(" " + allBlueprints[index].Name, current);
        if (next != current)
        {
            blueprintSelections[index] = next;
            EditorPrefs.SetBool("SB_BP_" + allBlueprints[index].Name, next);
        }
    }

    private void SetAllFoldouts(bool open)
    {
        foldCustom = foldWood = foldStone = foldIce = foldExtras = foldBlueprints = open;
        EditorPrefs.SetBool("SB_Fold_Custom", open);
        EditorPrefs.SetBool("SB_Fold_Wood", open);
        EditorPrefs.SetBool("SB_Fold_Stone", open);
        EditorPrefs.SetBool("SB_Fold_Ice", open);
        EditorPrefs.SetBool("SB_Fold_Extras", open);
        EditorPrefs.SetBool("SB_Fold_Blueprints", open);
    }

    private void SetAllBlueprints(bool selected)
    {
        for (int i = 0; i < allBlueprints.Count; i++)
        {
            blueprintSelections[i] = selected;
            EditorPrefs.SetBool("SB_BP_" + allBlueprints[i].Name, selected);
        }
    }

    private void OpenOutputFolder()
    {
        if (!Directory.Exists(OutputFolder)) Directory.CreateDirectory(OutputFolder);
        AssetDatabase.Refresh();
        Object folderObj = AssetDatabase.LoadAssetAtPath<Object>(OutputFolder);
        if (folderObj != null) EditorGUIUtility.PingObject(folderObj);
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
        if (!Directory.Exists(OutputFolder)) Directory.CreateDirectory(OutputFolder);
        GameObject parent = new GameObject(blueprint.Name);
        blueprint.Build(this, parent);
        string path = $"{OutputFolder}/{blueprint.Name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(parent, path);
        DestroyImmediate(parent);
    }

    private GameObject DrawAndSaveSlot(string label, GameObject currentObj, string saveKey)
    {
        GameObject newObj = (GameObject)EditorGUILayout.ObjectField(label, currentObj, typeof(GameObject), false);
        if (newObj != currentObj) SavePrefabPath(saveKey, newObj);
        return newObj;
    }

    private void SavePrefabPath(string key, GameObject obj)
    {
        if (obj != null)
        {
            string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(obj));
            EditorPrefs.SetString(key, guid);
        }
        else EditorPrefs.DeleteKey(key);
    }

    private GameObject LoadSavedPrefab(string key)
    {
        if (!EditorPrefs.HasKey(key)) return null;
        string saved = EditorPrefs.GetString(key);
        if (saved.StartsWith("Assets/"))
            return AssetDatabase.LoadAssetAtPath<GameObject>(saved);
        string path = AssetDatabase.GUIDToAssetPath(saved);
        return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    // =========================================================
    // PUBLIC HELPERS (100% Backward Compatible + Scale-Proof!)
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

    public GameObject Spawn(string customKey, float x, float y, GameObject parent, float rotationZ = 0f, bool flipX = false)
    {
        GameObject prefab = GetCustom(customKey);
        if (prefab != null) return Spawn(prefab, x, y, parent, rotationZ, flipX);
        return null;
    }

    public GameObject Spawn(GameObject prefab, float x, float y, GameObject parent, float rotationZ = 0f, bool flipX = false)
    {
        if (prefab == null)
        {
            Debug.LogWarning("<color=orange>Structure Builder:</color> Skipped a NULL prefab slot! Re-assign it in Structure Builder.");
            return null;
        }

        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        obj.transform.position = new Vector2(x, y);
        obj.transform.rotation = Quaternion.Euler(0, 0, rotationZ);
        obj.transform.parent = parent.transform;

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

        GameObject balloon = Spawn(balloonName, attachX, balloonY, targetObject.transform.parent.gameObject);
        GameObject thread = Spawn(threadName, attachX, targetPos.y + 1.5f, balloon);

        if (balloon != null)
        {
            DistanceJoint2D[] strayJoints = balloon.GetComponents<DistanceJoint2D>();
            foreach (var j in strayJoints) DestroyImmediate(j);

            DistanceJoint2D rope = balloon.AddComponent<DistanceJoint2D>();
            rope.connectedBody = targetObject.GetComponent<Rigidbody2D>();
            rope.anchor = new Vector2(0f, -0.5f);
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

    public void TieRope(GameObject topObject, GameObject bottomObject, float worldX)
    {
        if (topObject == null || bottomObject == null) return;

        float topWorldY = topObject.transform.position.y - 0.5f;
        float bottomWorldY = bottomObject.transform.position.y + 1.0f;

        Vector3 worldPointTop = new Vector3(worldX, topWorldY, 0);
        Vector3 worldPointBottom = new Vector3(worldX, bottomWorldY, 0);

        DistanceJoint2D rope = topObject.AddComponent<DistanceJoint2D>();
        rope.connectedBody = bottomObject.GetComponent<Rigidbody2D>();
        rope.autoConfigureConnectedAnchor = false;
        rope.anchor = topObject.transform.InverseTransformPoint(worldPointTop);
        rope.connectedAnchor = bottomObject.transform.InverseTransformPoint(worldPointBottom);
        rope.autoConfigureDistance = false;
        rope.distance = Mathf.Abs(topWorldY - bottomWorldY);
        rope.maxDistanceOnly = true;
    }

    // =========================================================
    // PROCEDURAL CURVED TERRAIN (Islands, Cliffs, Slopes, U-Bowls!)
    // =========================================================
    public struct TerrainPoint
    {
        public Vector2 pos;
        public ShapeTangentMode mode;
        public Vector2 leftTangent;
        public Vector2 rightTangent;

        // Sharp corner (flat tops, vertical cliffs, straight slopes)
        public TerrainPoint(float x, float y)
        {
            pos = new Vector2(x, y);
            mode = ShapeTangentMode.Linear;
            leftTangent = Vector2.zero;
            rightTangent = Vector2.zero;
        }

        // Smooth Bezier curve (hills, U-shaped bowls, rolling valleys!)
        public TerrainPoint(float x, float y, float leftX, float leftY, float rightX, float rightY)
        {
            pos = new Vector2(x, y);
            mode = ShapeTangentMode.Continuous;
            leftTangent = new Vector2(leftX, leftY);
            rightTangent = new Vector2(rightX, rightY);
        }
    }

    // Points MUST go CLOCKWISE: Left -> Top -> Right -> Bottom!
    public GameObject SpawnTerrain(string name, TerrainPoint[] points, GameObject parent, SpriteShape customProfile = null)
    {
        SpriteShape profileToUse = customProfile != null ? customProfile : terrainProfile;
        if (profileToUse == null)
        {
            Debug.LogError("<color=red>Structure Builder:</color> Assign 'Terrain Profile' (RockHill_Profile) first!");
            return null;
        }

        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent.transform, false);
        obj.transform.localPosition = Vector3.zero;

        SpriteShapeController ssc = obj.AddComponent<SpriteShapeController>();
        ssc.spriteShape = profileToUse;
        ssc.splineDetail = 16;          // Silky-smooth curves
        ssc.colliderDetail = 16; // Makes the physics collider curve just as smoothly as the visual!
        ssc.autoUpdateCollider = true;

        Spline spline = ssc.spline;
        spline.Clear();
        spline.isOpenEnded = false;     // Solid closed terrain

        for (int i = 0; i < points.Length; i++)
        {
            spline.InsertPointAt(i, points[i].pos);
            spline.SetTangentMode(i, points[i].mode);
            if (points[i].mode != ShapeTangentMode.Linear)
            {
                spline.SetLeftTangent(i, points[i].leftTangent);
                spline.SetRightTangent(i, points[i].rightTangent);
            }
        }

        // Solid Static collider so fast birds & boulders can NEVER pass inside!
        PolygonCollider2D poly = obj.AddComponent<PolygonCollider2D>();
        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        ssc.RefreshSpriteShape();
        ssc.BakeCollider();

        return obj;
    }
}