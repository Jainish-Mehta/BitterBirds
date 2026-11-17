using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelMapBuilder : EditorWindow
{
    public GameObject buttonPrefab;
    public Transform gridParent;

    public int startLevel = 1;
    public int endLevel = 10;

    [MenuItem("BitterBirds/Level Map Builder")]
    public static void ShowWindow()
    {
        GetWindow<LevelMapBuilder>("Map Builder");
    }

    private void OnEnable()
    {
        // 1. Load the saved Button Prefab from your hard drive
        string prefabPath = EditorPrefs.GetString("MapBuilder_ButtonPrefab", "");
        if (!string.IsNullOrEmpty(prefabPath))
        {
            buttonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        }

        // 2. Load the saved numbers
        startLevel = EditorPrefs.GetInt("MapBuilder_Start", 1);
        endLevel = EditorPrefs.GetInt("MapBuilder_End", 10);

        AutoFindGrid();
    }

    private void AutoFindGrid()
    {
        // Search the active scene for "LevelGrid"
        if (gridParent == null)
        {
            GameObject gridObj = GameObject.Find("LevelGrid");
            if (gridObj != null)
            {
                gridParent = gridObj.transform;
            }
        }
    }

    private void OnGUI()
    {
        // --- THE FIX: Constantly auto-find whenever you switch scenes! ---
        AutoFindGrid();

        GUILayout.Label("Level Map Generator", EditorStyles.boldLabel);
        GUILayout.Space(5);

        // Helper message to remind you which scene you are in
        string currentScene = SceneManager.GetActiveScene().name;
        if (gridParent == null)
        {
            EditorGUILayout.HelpBox($"You are in scene '{currentScene}'. Open your 'LevelMap' scene to auto-connect the LevelGrid!", MessageType.Warning);
        }

        GUILayout.Space(10);

        // --- PREFAB SAVING ---
        EditorGUI.BeginChangeCheck();
        buttonPrefab = (GameObject)EditorGUILayout.ObjectField("Button Prefab", buttonPrefab, typeof(GameObject), false);
        if (EditorGUI.EndChangeCheck() && buttonPrefab != null)
        {
            string path = AssetDatabase.GetAssetPath(buttonPrefab);
            EditorPrefs.SetString("MapBuilder_ButtonPrefab", path);
        }

        gridParent = (Transform)EditorGUILayout.ObjectField("Grid Parent", gridParent, typeof(Transform), true);

        GUILayout.Space(10);

        // --- NUMBER SAVING ---
        EditorGUI.BeginChangeCheck();
        startLevel = EditorGUILayout.IntField("Start Level", startLevel);
        endLevel = EditorGUILayout.IntField("End Level", endLevel);
        if (EditorGUI.EndChangeCheck())
        {
            EditorPrefs.SetInt("MapBuilder_Start", startLevel);
            EditorPrefs.SetInt("MapBuilder_End", endLevel);
        }

        GUILayout.Space(20);
        GUI.backgroundColor = Color.green;

        if (GUILayout.Button("GENERATE BUTTONS", GUILayout.Height(40)))
        {
            GenerateButtons();
        }

        GUI.backgroundColor = Color.red;
        if (GUILayout.Button("CLEAR ALL BUTTONS", GUILayout.Height(30)))
        {
            ClearButtons();
        }
    }

    private void GenerateButtons()
    {
        if (buttonPrefab == null || gridParent == null)
        {
            Debug.LogError("Map Builder: You must assign the Button Prefab and be inside your LevelMap scene!");
            return;
        }

        if (startLevel > endLevel)
        {
            Debug.LogError("Map Builder: Start Level must be less than or equal to End Level!");
            return;
        }

        for (int i = startLevel; i <= endLevel; i++)
        {
            GameObject newBtn = (GameObject)PrefabUtility.InstantiatePrefab(buttonPrefab, gridParent);
            newBtn.name = "Level_" + i + "_Button";

            LevelButton script = newBtn.GetComponent<LevelButton>();
            if (script != null)
            {
                script.levelNumber = i;
            }

            TextMeshProUGUI btnText = newBtn.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                btnText.text = i.ToString();
            }

            EditorUtility.SetDirty(newBtn);
        }

        Debug.Log($"<color=green>SUCCESS:</color> Generated levels {startLevel} to {endLevel}!");
    }

    private void ClearButtons()
    {
        if (gridParent == null) return;

        for (int i = gridParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(gridParent.GetChild(i).gameObject);
        }
    }
}