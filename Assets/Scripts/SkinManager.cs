using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkinManager : MonoBehaviour
{
    [System.Serializable]
    public class SkinDefinition
    {
        public string id;           // np. "Monkey", "Tiger", "Panda"
        public Sprite sprite;       // obrazek postaci
        public bool defaultUnlocked; // czy dostêpny od pocz¹tku
    }

    [Header("Dane skinów")]
    public List<SkinDefinition> skins = new List<SkinDefinition>();

    [Header("UI")]
    public Transform skinsContainer;     // rodzic przycisków (np. GridLayout w PanelSkins)
    public GameObject skinButtonPrefab;  // prefab przycisku ze skórk¹
    public Button filterAllButton;
    public Button filterOwnedButton;

    [Header("Postaæ w grze")]
    public MonkeyController monkey;      // nasza postaæ

    private bool showOwnedOnly = false;

    private const string PREF_SELECTED_SKIN = "selected_skin";
    private const string PREF_UNLOCK_PREFIX = "skin_unlocked_";

    private void Start()
    {
        if (monkey == null)
            monkey = FindObjectOfType<MonkeyController>();

        // podpinamy filtry
        if (filterAllButton != null)
            filterAllButton.onClick.AddListener(() => { showOwnedOnly = false; RefreshButtons(); });

        if (filterOwnedButton != null)
            filterOwnedButton.onClick.AddListener(() => { showOwnedOnly = true; RefreshButtons(); });

        GenerateButtons();
        LoadSelectedSkin();
    }

    // ------------------------------------
    // GENEROWANIE / ODSWIE¯ANIE PRZYCISKÓW
    // ------------------------------------
    void ClearButtons()
    {
        if (skinsContainer == null) return;

        for (int i = skinsContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(skinsContainer.GetChild(i).gameObject);
        }
    }

    void GenerateButtons()
    {
        ClearButtons();

        if (skinsContainer == null || skinButtonPrefab == null) return;

        foreach (var skin in skins)
        {
            bool unlocked = IsUnlocked(skin);

            // jeœli pokazujemy tylko posiadane, a ten jest zablokowany -> pomijamy
            if (showOwnedOnly && !unlocked)
                continue;

            GameObject btnObj = Instantiate(skinButtonPrefab, skinsContainer);
            var btn = btnObj.GetComponent<Button>();
            var img = btnObj.GetComponent<Image>();

            if (img != null)
                img.sprite = skin.sprite;

            // wyszarzenie + blokada klikniêcia dla zablokowanych
            if (!unlocked)
            {
                if (img != null)
                    img.color = new Color(1f, 1f, 1f, 0.3f); // pó³przezroczyste

                if (btn != null)
                    btn.interactable = false;
            }

            // jeœli odblokowany – mo¿na klikn¹æ i wybraæ
            if (unlocked && btn != null)
            {
                SkinDefinition capturedSkin = skin; // lokalna kopia dla lambdy
                btn.onClick.AddListener(() => { SelectSkin(capturedSkin); });
            }
        }
    }

    void RefreshButtons()
    {
        GenerateButtons();
    }

    // ------------------
    // ODBLOKOWANIE SKINÓW
    // ------------------
    bool IsUnlocked(SkinDefinition skin)
    {
        if (skin.defaultUnlocked) return true;

        string key = PREF_UNLOCK_PREFIX + skin.id;
        int v = PlayerPrefs.GetInt(key, 0);
        return v == 1;
    }

    public void UnlockSkin(string skinId)
    {
        string key = PREF_UNLOCK_PREFIX + skinId;
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        RefreshButtons();
    }

    // ---------------------------
    // WYBÓR I ZAPIS WYBRANEGO SKINA
    // ---------------------------
    void SelectSkin(SkinDefinition skin)
    {
        if (monkey != null)
        {
            monkey.SetSkinSprite(skin.sprite);
        }

        PlayerPrefs.SetString(PREF_SELECTED_SKIN, skin.id);
        PlayerPrefs.Save();
    }

    void LoadSelectedSkin()
    {
        string selectedId = PlayerPrefs.GetString(PREF_SELECTED_SKIN, "");

        // jeœli nic nie zapisane – bierzemy pierwszy defaultUnlocked
        if (string.IsNullOrEmpty(selectedId))
        {
            var firstDefault = skins.Find(s => s.defaultUnlocked);
            if (firstDefault != null)
            {
                SelectSkin(firstDefault);
            }
            return;
        }

        var skin = skins.Find(s => s.id == selectedId);
        if (skin != null)
        {
            SelectSkin(skin);
        }
    }
}
