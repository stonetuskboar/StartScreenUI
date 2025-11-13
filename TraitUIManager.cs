using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TraitUIManager : MonoBehaviour
{
    public List<PressableButton> traitButton;
    public float ShowTime = 0.6f;
    public float HideTime = 0.5f;
    public void Awake()
    {
        foreach (var button in traitButton)
        {
            Vector3 p = button.transform.localPosition;
            p.y = -1200;
            button.SetLocalPosition(p);
            button.PointerDowned.AddListener(HideTraitUI);
        }
    }


    public void ShowTraitUI()
    {
        float time = 0;
        foreach (var button in traitButton)
        {
            time += Random.Range(0.05f, 0.1f);
            Vector3 p = button.transform.localPosition;
            p.y = 0;
            button.ChangeStateToIdle();
            button.DoDelay(time, () =>
                {
                button.DoLocalPositionTween(p, ShowTime, type: EaseType.M3Spring);
                }
                );
        }
    }
    public void HideTraitUI()
    {
        float time = 0;
        foreach (var button in traitButton)
        {
            Vector3 p = button.transform.localPosition;
            p.y = -1200;
            button.ChangeStateToDisable();
            button.DoDelay(time, () => { button.DoLocalPositionTween(p, HideTime, type: EaseType.EaseInBack); });
            time += Random.Range(0.05f, 0.1f);
        }
    }
}
