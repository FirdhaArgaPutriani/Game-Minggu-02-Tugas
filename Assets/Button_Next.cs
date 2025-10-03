using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button_Next : MonoBehaviour
{
    public void Menu_Action_Next (string sceneName)
    {
        Application.LoadLevel(sceneName);
    }
}
