using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Credit : MonoBehaviour
{
    public PressableButton button;

    public bool IsOpen = false;
    public void Start()
    {
        button.SetLocalPosition(new Vector3(600, -1110, 0));
    }
    public void ButtonPress()
    {
        if (IsOpen == true)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }
    public void Show()
    {
        IsOpen = true;
        button.DoLocalPositionTween(new Vector3(450, -80, 0), 0.6f, type: EaseType.M3Spring);
    }

    public void Hide()
    {
        IsOpen = false;
        button.DoLocalPositionTween(new Vector3(600, -1110, 0), 0.4f, type: EaseType.EaseInBack);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
