using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public MonkeyController monkey;
    public TreeManager treeManager;

    [Header("UI")]
    public GameObject btnStart;
    public GameObject btnSkins;
    public GameObject panelSkins;
    public ScrollRect skinsScrollRect;

    [Header("Ustawienia")]
    public float restartDelay = 1.5f;

    private void Start()
    {
        ShowMenu();
    }

    public void ShowMenu()
    {
        // UI
        if (btnStart != null) btnStart.SetActive(true);
        if (btnSkins != null) btnSkins.SetActive(true);

        // panel skinów chowamy (na starcie / po śmierci)
        if (panelSkins != null) panelSkins.SetActive(false);

        // małpa nie reaguje, ustawiona w pozycji startowej
        if (monkey != null)
        {
            monkey.ResetForNewGame();      // pozycja, rotacja, score = 0
            monkey.EnableControl(false);   // brak skakania w menu
        }

        // drzewo wraca do stanu początkowego
        if (treeManager != null)
        {
            treeManager.RegenerateTree();
        }
    }

    public void StartGame()
    {
        if (btnStart != null) btnStart.SetActive(false);
        if (btnSkins != null) btnSkins.SetActive(false);

        if (panelSkins != null) panelSkins.SetActive(false);

        if (monkey != null)
        {
            monkey.ResetForNewGame();
            monkey.EnableControl(true);    // od teraz można skakać
        }
    }

    // ⇩⇩⇩ TU JEST ZMIENIONA METODA ⇩⇩⇩
    public void OpenSkinMenu()
    {
        if (panelSkins == null) return;

        // przełącznik: jeśli panel jest aktywny -> zamknij, jeśli nie -> otwórz
        bool newState = !panelSkins.activeSelf;
        panelSkins.SetActive(newState);

        // jeśli właśnie otworzyliśmy panel – przewiń listę skinów na górę
        if (newState && skinsScrollRect != null)
        {
            skinsScrollRect.verticalNormalizedPosition = 1f;
        }
    }

    /// <summary>
    /// Wołane przez MonkeyController po zakończeniu animacji spadania.
    /// </summary>
    public void OnMonkeyDeathFinished()
    {
        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(restartDelay);
        ShowMenu();
    }
}
