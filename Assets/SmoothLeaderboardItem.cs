using UnityEngine;

public class SmoothLeaderboardItem : MonoBehaviour
{
    RectTransform rect;
    Vector3 velocity;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        rect.anchoredPosition = Vector3.Lerp(
            rect.anchoredPosition,
            rect.localPosition,
            Time.deltaTime * 10f
        );
    }
}