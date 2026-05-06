using System;
using DG.Tweening;
using UnityEngine;

public class BrickView : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite wholeSprite;
    [SerializeField] private Sprite brokenSprite;

    [Header("Positions")]
    [SerializeField] private Transform centerPosition;
    [SerializeField] private float entryOffsetX = 8f;
    [SerializeField] private float exitOffsetX = 8f;

    [Header("Animation")]
    [SerializeField] private float entryDuration = 0.35f;
    [SerializeField] private float exitDuration = 0.35f;
    [SerializeField] private Ease entryEase = Ease.OutCubic;
    [SerializeField] private Ease exitEase = Ease.InCubic;

    private Tween activeTween;

    public void Spawn(Action onComplete)
    {
        KillTween();

        if (spriteRenderer != null && wholeSprite != null)
            spriteRenderer.sprite = wholeSprite;

        Vector3 center = centerPosition.position;
        transform.position = new Vector3(center.x + entryOffsetX, center.y, center.z);

        activeTween = transform
            .DOMoveX(center.x, entryDuration)
            .SetEase(entryEase)
            .OnComplete(() => onComplete?.Invoke());
    }

    public void Break(Action onComplete)
    {
        KillTween();

        if (spriteRenderer != null && brokenSprite != null)
            spriteRenderer.sprite = brokenSprite;

        Vector3 center = centerPosition.position;
        float targetX = center.x - exitOffsetX;

        activeTween = transform
            .DOMoveX(targetX, exitDuration)
            .SetEase(exitEase)
            .OnComplete(() => onComplete?.Invoke());
    }

    private void KillTween()
    {
        if (activeTween != null && activeTween.IsActive())
            activeTween.Kill();
        activeTween = null;
    }

    private void OnDisable()
    {
        KillTween();
    }
}
