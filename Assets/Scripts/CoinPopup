using UnityEngine;
using TMPro;

public class CoinPopup : MonoBehaviour
{
    private TMP_Text text;
    private RectTransform rect;
    private float life = 0f;

    public static void Show(Vector3 position, int value)
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        Camera cam = Camera.main;

        if (canvas == null || cam == null) return;

        GameObject obj = new GameObject(
            "CoinPopup", typeof(RectTransform));

        obj.transform.SetParent(canvas.transform, false);

        CoinPopup popup = obj.AddComponent<CoinPopup>();

        popup.text = obj.AddComponent<TextMeshProUGUI>();
        popup.rect = obj.GetComponent<RectTransform>();

        popup.text.text = "+" + value;
        popup.text.fontSize = 48;
        popup.text.fontStyle = FontStyles.Bold;
        popup.text.alignment = TextAlignmentOptions.Center;
        popup.text.raycastTarget = false;

        // 根據硬幣種類設定顏色
        if (value == 1000)
            popup.text.color = new Color32(255, 220, 60, 255);
        else if (value == 100)
            popup.text.color = Color.white;
        else
            popup.text.color = new Color32(255, 175, 110, 255);

        popup.text.outlineColor = Color.black;
        popup.text.outlineWidth = 0.2f;

        // 將硬幣位置轉換成 UI 座標
        RectTransform canvasRect =
            canvas.GetComponent<RectTransform>();

        popup.rect.anchorMin = canvasRect.pivot;
        popup.rect.anchorMax = canvasRect.pivot;
        popup.rect.sizeDelta = new Vector2(280, 90);

        Vector2 screenPos = cam.WorldToScreenPoint(position);

        Camera uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : canvas.worldCamera;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, screenPos, uiCam, out Vector2 localPos);

        popup.rect.anchoredPosition = localPos;
    }

    void Update()
    {
        life += Time.unscaledDeltaTime;

        // 文字向上移動
        rect.anchoredPosition +=
            Vector2.up * 100f * Time.unscaledDeltaTime;

        // 文字逐漸透明
        Color color = text.color;
        color.a = Mathf.Clamp01(1f - life);
        text.color = color;

        // 一秒後刪除文字
        if (life >= 1f)
            Destroy(gameObject);
    }
}
