using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class BillboardUI : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text typeText;

    public GameObject uiPanel;

    [SerializeField] private PigeonAI pigeon;

    [SerializeField] private float moveSpeed;
    [SerializeField] private Transform foodTarget;
    [SerializeField] private GameObject ground;
    [SerializeField] private State currentState;
    [SerializeField] private float hunger;
    [SerializeField] private bool isTired;
    [SerializeField] private bool isRested;
    [SerializeField] private bool isGrounded;
    [SerializeField] private Vector3 destination;

    [SerializeField] private SnailAI snail;

    [SerializeField] private bool isEating;
    [SerializeField] private float eatingTimer;
    [SerializeField] private float moveTimer;

    private Camera mainCamera;

    public enum ObjectType
    {
        FSM,
        BehaviourTree,
        Pathfinding,
        Hive
    }

    public ObjectType objectType;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;

        //uiPanel.SetActive(false);

        name = gameObject.name;
        typeText.text = objectType.ToString();

        switch (objectType)
        {
            case ObjectType.FSM:
                moveSpeed = pigeon.GetMovementSpeed();
                ground = pigeon.GetGround();
                break;
            
            case ObjectType.BehaviourTree:
                break;

            case ObjectType.Hive:
                break;
        }
    }

    private void Update()
    {
        switch (objectType)
        {
            case ObjectType.FSM:
                foodTarget = pigeon.GetFoodTarget();
                currentState = pigeon.GetCurrentState();
                hunger = pigeon.GetHunger();
                isTired = pigeon.GetIsTired();
                isRested = pigeon.GetIsRested();
                isGrounded = pigeon.GetIsGrounded();
                break;
            case ObjectType.Pathfinding:
                isEating = snail.GetIsEating();
                eatingTimer = snail.GetEatingTimer();
                moveTimer = snail.GetMoveTimer();
                break;
        }
    }

    private void LateUpdate()
    {
        if (mainCamera == null) return;

        transform.rotation = Quaternion.LookRotation(
            transform.position - mainCamera.transform.position);
    }
}
