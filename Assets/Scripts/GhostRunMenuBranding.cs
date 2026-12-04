using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Adds a branded title to the existing main-menu Canvas without modifying gameplay logic.
public sealed class GhostRunMenuBranding : MonoBehaviour
{
    private const string MenuSceneName = "MainMenu";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InstallOnMenu()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        TryInstall(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => TryInstall(scene);

    private static void TryInstall(Scene scene)
    {
        if (scene.name != MenuSceneName) return;

        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null || canvas.transform.Find("GhostRunBrandTitle") != null) return;

        GameObject titleObject = new GameObject("GhostRunBrandTitle", typeof(RectTransform), typeof(Text), typeof(Shadow));
        titleObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = titleObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -24f);
        rect.sizeDelta = new Vector2(760f, 100f);

        Text title = titleObject.GetComponent<Text>();
        title.text = "GHOST RUN";
        title.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        title.fontSize = 58;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = new Color(0.72f, 0.95f, 0.25f, 1f);
        title.horizontalOverflow = HorizontalWrapMode.Overflow;
        title.verticalOverflow = VerticalWrapMode.Overflow;

        Shadow shadow = titleObject.GetComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
        shadow.effectDistance = new Vector2(3f, -3f);
    }
}
