using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject[] UIObjects;
    private bool debuggingEnabled;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIObjects = GameObject.FindGameObjectsWithTag("UIObjects");
        debuggingEnabled = false;

        foreach (GameObject debugObject in UIObjects)
        {
            debugObject.SetActive(debuggingEnabled);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            debuggingEnabled = !debuggingEnabled;

            foreach (GameObject debugObject in UIObjects)
            {
                debugObject.SetActive(debuggingEnabled);
            }
        }
    }
}
