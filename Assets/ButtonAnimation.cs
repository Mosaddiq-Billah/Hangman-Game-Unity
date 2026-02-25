using DG.Tweening;
using UnityEngine;

public class ButtonAnimation : MonoBehaviour
{

    void OnEnable()
    {
        transform.localScale = Vector3.zero;

        transform.DOScale(1f, 0.35f)
            .SetEase(Ease.OutBounce);
    }
}
