using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Title : MonoBehaviour, IPointerClickHandler
{
    public TextColorTweenObj text;

    public void OnPointerClick(PointerEventData eventData)
    {
        VibrationCustomData data = new VibrationCustomData(2,6f, IsRandomSeed:true, isRandom:true);
        text.SetLocalRotation(Vector3.zero);
        text.DoLocalRotationTween(new Vector3(-60, -40, 4), 0.6f, type: EaseType.VibrationCustom);
    }
}
