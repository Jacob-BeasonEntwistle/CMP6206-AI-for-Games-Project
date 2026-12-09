using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject[] UIObjects;
    private bool debuggingEnabled;

    [SerializeField] private GameObject[] PathfindingUI;
    private bool pathfindingToggle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIObjects = GameObject.FindGameObjectsWithTag("UIObjects");
        PathfindingUI = GameObject.FindGameObjectsWithTag("PathfindingUI");
        debuggingEnabled = false;
        pathfindingToggle = false;

        foreach (GameObject debugObject in UIObjects)
        {
            debugObject.SetActive(debuggingEnabled);
        }
        foreach (GameObject pathfindingObject in PathfindingUI)
        {
            pathfindingObject.SetActive(pathfindingToggle);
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
        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            pathfindingToggle = !pathfindingToggle;

            foreach (GameObject pathfindingObject in PathfindingUI)
            {
                pathfindingObject.SetActive(pathfindingToggle);
            }
        }
    }
}
