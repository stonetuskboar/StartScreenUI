
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnpressableButton : BasicUIView
{
    public TextColorTweenObj buttonText;
    public ImageColorTweenObj buttonImage;
    [NonSerialized]
    public Vector3 OgPosition;
    protected Vector2 OgSize;
    public float hoverTime = 0.2f;
    public float unHoverTime = 0.3f;
    protected override void Awake()
    {
        base.Awake();
        buttonImage.image.alphaHitTestMinimumThreshold = 0.05f;
        OgSize = rectTransform.sizeDelta;
        OgPosition = transform.localPosition;
    }

    public void Hover()
    {
        buttonText.Hover(hoverTime);
        buttonImage.Hover(hoverTime);
        DoLocalScaleTween(1.2f * Vector3.one, hoverTime + 0.1f, type: EaseType.M3Spring);
    }
    public void UnHover()
    {
        buttonText.UnHover(unHoverTime);
        buttonImage.UnHover(unHoverTime);
        DoLocalScaleTween(Vector3.one, unHoverTime + 0.1f, type: EaseType.M3Spring);
    }


    public void SetText(string text)
    {
        buttonText.text.text = text;
    }

    public void SetPrice(int price)
    {
        buttonText.text.text = price.ToString();
    }

    public void Shake()
    {
        buttonText.SetColorToHover();
        buttonImage.SetColorToHover();
        GetVibrationData().Set(5, 6f);
        SetSize(OgSize);
        DoSizeTween(1.2f * OgSize, 0.6f, type: EaseType.VibrationCustom);
        buttonText.DoColorTween(buttonText.normalColor , time:0.6f, type: EaseType.EaseInCubic);
        buttonImage.DoColorTween(buttonImage.normalColor, time: 0.6f, type: EaseType.EaseInCubic);
    }
}

