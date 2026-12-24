using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class SettingsTab
{
    public string tabName = "Sound";
    public Button tabButton;
    public GameObject contentPage;
}

public class SettingsTabManager : MonoBehaviour
{
    [Header("Tabs (Order = Top to Bottom)")]
    [SerializeField] private List<SettingsTab> tabs = new List<SettingsTab>();

    [Header("Tab Button Colors")]
    [SerializeField] private Color activeTabColor = new Color(1f, 0.78f, 0.2f, 1f);
    [SerializeField] private Color inactiveTabColor = new Color(0.85f, 0.85f, 0.85f, 1f);

    [SerializeField] private int defaultTabIndex = 0;

    private void Awake()
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            int index = i;
            if (tabs[i].tabButton != null)
            {
                tabs[i].tabButton.onClick.AddListener(() => SelectTab(index));
            }
        }
    }

    private void OnEnable()
    {
        SelectTab(defaultTabIndex);
    }

    public void SelectTab(int index)
    {
        if (tabs == null || tabs.Count == 0) return;
        index = Mathf.Clamp(index, 0, tabs.Count - 1);

        for (int i = 0; i < tabs.Count; i++)
        {
            bool isSelected = (i == index);

            if (tabs[i].contentPage != null)
            {
                tabs[i].contentPage.SetActive(isSelected);
            }

            if (tabs[i].tabButton != null && tabs[i].tabButton.targetGraphic != null)
            {
                tabs[i].tabButton.targetGraphic.color = isSelected ? activeTabColor : inactiveTabColor;
            }
        }
    }
}
