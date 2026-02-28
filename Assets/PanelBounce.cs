using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class PanelBounce : MonoBehaviour
{
    CanvasGroup cg;
    RectTransform rect;

    void Awake()
    {
        cg = GetComponent<CanvasGroup>();
        rect = GetComponent<RectTransform>();
    }

    void OnEnable()
    {
        // kill old tweens (important if reused)
        rect.DOKill();
        cg.DOKill();

        rect.localScale = Vector3.one * 0.6f;
        cg.alpha = 0;

        cg.DOFade(1, 0.25f);
        rect.DOScale(1f, 0.4f).SetEase(Ease.OutBack);

      //  rect.localScale = Vector3.one;
       // cg.localScale = Vector3.one;
    }

   
}