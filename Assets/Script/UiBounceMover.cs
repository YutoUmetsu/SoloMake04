using UnityEngine;

public class UiBounceMover : MonoBehaviour
{
    [Header("Targets (RectTransform)")]
    [SerializeField] private RectTransform topImage;     // 上側のImage
    [SerializeField] private RectTransform middleImage;  // 真ん中（動かすImage）
    [SerializeField] private RectTransform bottomImage;  // 下側のImage

    [Header("Motion")]
    [SerializeField] private float speed = 120f;       // ピクセル/秒
    [SerializeField] private bool startMovingUp = true;
    [SerializeField] private float padding = 0f;       // 当たり判定の余白（px）

    private int direction = 1; // 1 = 上, -1 = 下

    void Awake()
    {
        if (middleImage == null)
        {
            middleImage = GetComponent<RectTransform>();
        }

        direction = startMovingUp ? 1 : -1;
    }

    void Update()
    {
        if (topImage == null || middleImage == null || bottomImage == null) return;

        // 上下のImageの内側の端を計算
        float topInnerEdge = topImage.anchoredPosition.y - (topImage.rect.height * (1f - topImage.pivot.y));
        float bottomInnerEdge = bottomImage.anchoredPosition.y + (bottomImage.rect.height * bottomImage.pivot.y);

        // 真ん中のImageの半分の高さ（Pivotが中央前提。ズレる場合はpivotに合わせて調整）
        float middleHalfHeight = middleImage.rect.height * 0.5f;

        float maxY = topInnerEdge - middleHalfHeight - padding;
        float minY = bottomInnerEdge + middleHalfHeight + padding;

        // 範囲が逆転している場合の保険
        if (maxY < minY) return;

        Vector2 pos = middleImage.anchoredPosition;
        pos.y += direction * speed * Time.deltaTime;

        if (pos.y >= maxY)
        {
            pos.y = maxY;
            direction = -1; // 下へ跳ね返る
        }
        else if (pos.y <= minY)
        {
            pos.y = minY;
            direction = 1;  // 上へ跳ね返る
        }

        middleImage.anchoredPosition = pos;
    }
}
