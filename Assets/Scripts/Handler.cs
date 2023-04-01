using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Handler : MonoBehaviour
{
    public MenuManager menuManager;
    void Start()
    {
        menuManager = GameObject.Find("MainManager").GetComponent<MenuManager>();
    }

    public void OnStartLearningButtonClicked()
    {
        menuManager.OnStartLearning();
    }
}
