using JetBrains.Annotations;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

// This is a Finite State Machine AI agent

public enum State { None, Wander, Land, WanderOnFoot, FindFood }

public class PigeonAI : MonoBehaviour, IAIStatsProvider
{
    [Header("Movement")]
    [SerializeField] private float speed = 2f;

    [Header("Stats")]
    private float maxHunger = 100f;
    private float maxEnergy = 70f;
    private float hungryThreshold = 40f;

    private bool reachedFood = false;

    [Header("World Values")]
    [SerializeField] private Transform foodTarget;
    [SerializeField] private GameObject ground;
    private float groundLevel = 0.5f;

    [Header("Debug")]
    [SerializeField] private State currentState;
    [SerializeField] private float hunger;
    [SerializeField] private float energy;

    [SerializeField] private bool isTired = false;
    [SerializeField] private bool isRested = true;
    private float restTimer;
    [SerializeField] private bool isGrounded = false;
    [SerializeField] private Vector3 destination;

    private float debugTimer = 1f;
    //private bool shownCurrentState = false;
    private State previousState;

    private void Start()
    {
        currentState = State.Wander;

        hunger = maxHunger;
        energy = maxEnergy;

        // Doesn't require there to be a worm, but if there is, it sets it to the food target
        if (foodTarget == null)
        {
            GameObject worm = GameObject.FindWithTag("Worm");

            if (worm != null)
            {
                foodTarget = worm.transform;
            }
        }

        // Prevents the FSM heading straight for (0, 0, 0) on game start
        destination = RandomPoint();
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case State.Wander:
                Wander();
                break;
            case State.Land:
                Land();
                break;
            case State.WanderOnFoot:
                WanderOnFoot();
                break;
            case State.FindFood:
                FindFood();
                break;
        }

        // State changes only logged when the FSM transitions to a new state
        if (currentState != previousState)
        {
            Debug.Log($"[{name}] State changed: {previousState} -> {currentState}");
            previousState = currentState;
        }

        hunger -= 1 * Time.deltaTime;

        if (!isGrounded && currentState != State.Land)
        {
            energy -= 1 * Time.deltaTime;
        }

        debugTimer += Time.deltaTime;

        if (debugTimer >= 1f)
        {
            Debug.Log($"[{this.name}] Hunger Level: {(int)hunger}");
            debugTimer = 0f;
        }

        if (energy <= 20f)
        {
            //Debug.Log($"[{this.name}]: Tired");
            isTired = true;
            isRested = false;
        }

        if (isTired && isGrounded)
        {
            restTimer += Time.deltaTime;
            if (restTimer >= 20f)
            {
                Debug.Log($"[{this.name}]: Rested and ready");

                isTired = false;
                isRested = true;
                restTimer = 0f;

                energy = maxEnergy;
            }
        }
    }

    private Vector3 RandomPoint()
    {
        Debug.Log($"[{this.name}]: Random point selected");

        // Set the destination to a random point in a zone
        return new Vector3(
            Random.Range(-12.5f, 12.5f), 
            Random.Range(groundLevel, 20.0f), 
            Random.Range(-18f, 19f)
        );
    }

    // Turns the FSM to face the direction it's flying in
    private void TurnToFace(Vector3 target)
    {
        // Get the required rotation needed to face the target position
        Quaternion rotation = Quaternion.LookRotation(target - transform.position, Vector3.up);
        // Apply the rotation to the object
        transform.rotation = rotation;
        
        // Use this to slowly turn towards location - might be useful for realistic turning
        // transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime);
    }

    public void Wander()
    {
        if (isGrounded)
        {
            isGrounded = false;
        }

        // If the distance between the current position and the destination position is less that 0.1
        if (Vector3.Distance(transform.position, destination) < 0.1f)
        {
            Debug.Log($"[{this.name}]: Reached location");

            // Pick a new random destination
            destination = RandomPoint();
        }

        TurnToFace(destination);

        // Move the FSM towards the chosen destination at the set speed
        transform.position = Vector3.MoveTowards(
            transform.position,
            destination,
            speed * Time.deltaTime
        );

        // If the hunger level is below the "hungry" threshold
        if (hunger <= hungryThreshold)
        {
            // Change the state to FindFood
            currentState = State.FindFood;
        }

        // If becomes tired
        if (isTired)
        {
            // Change current state to Land
            currentState = State.Land;
        }
    }

    public void Land()
    {
        Debug.Log($"[{this.name}]: landing");

        if (Vector3.Distance(transform.position, ground.transform.position) > 0.1f)
        {
            TurnToFace(ground.transform.position);

            transform.position = Vector3.MoveTowards(
                transform.position,
                ground.transform.position,
                speed * Time.deltaTime
            );
        }
        else
        {
            Debug.Log($"[{this.name}]: landed");
            currentState = State.WanderOnFoot;
        }
    }

    public void WanderOnFoot()
    {
        if (!isGrounded)
        {
            transform.position = new Vector3(transform.position.x, 0.5f, transform.position.z);
            isGrounded = true;
        }

        // If the distance between the current position and the destination position is less that 0.1
        if (Vector3.Distance(transform.position, destination) < 0.1f)
        {
            destination = RandomPoint();
        }

        TurnToFace(destination);

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(destination.x, groundLevel, destination.z),
            speed * Time.deltaTime
        );

        if (hunger <= hungryThreshold)
        {
            currentState = State.FindFood;
        }

        else if (isRested)
        {
            currentState = State.Wander;
        }
    }

    // "Hunger" is a value that ticks down and gives FSM a reason to land
    // Worm spotted -> FSM hunger bar a certain threshold? -> reach worm and eat
    public void FindFood()
    {
        // Looks for worm but doesn't crash if there is none
        if (foodTarget == null)
        {
            GameObject worm = GameObject.FindWithTag("Worm");

            if (worm != null)
            {
                foodTarget = worm.transform;
            }
        }

        if (isGrounded)
        {
            TurnToFace(foodTarget.position);

            transform.position = Vector3.MoveTowards(
                transform.position,
                new Vector3(foodTarget.transform.position.x, groundLevel, foodTarget.transform.position.z),
                speed * Time.deltaTime
            );
        }
        else
        {
            currentState = State.Land;
        }

        if (reachedFood)
        {
            Eat();
        }

        if (hunger >= hungryThreshold)
        {
            currentState = State.Wander;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Worm"))
        {
            Debug.Log($"[{this.name}]: is close enough to worm to eat");
            reachedFood = true;
        }
    }

    private void Eat()
    {
        reachedFood = false;

        hunger += 50f;

        Destroy(foodTarget.gameObject);

        foodTarget = null;

        Debug.Log($"[{this.name}]: ate a worm");

        if (hunger >= maxHunger)
        {
            hunger = maxHunger;
        }
    }

    public BasicAIStats GetBasicAIStats()
    {
        BasicAIStats stats = new BasicAIStats();

        stats.Name = $"Name: {gameObject.name}";
        stats.Type = "Type: FSM";
        stats.Action = $"Action: {currentState.ToString()}";
        stats.Position = $"Position: {transform.position.ToString()}";
        stats.Target = (foodTarget == null) ? "Target: None" : $"Target: Worm {foodTarget.position.ToString("0.00")}";

        return stats;
    }
    public SpecialAIStat[] GetSpecialAIStats()
    {
        SpecialAIStat[] stats = new SpecialAIStat[6];

        stats[0].Label = "Current State";
        stats[0].Value = currentState.ToString();

        stats[1].Label = "Hunger";
        stats[1].Value = hunger.ToString("0.00");

        stats[2].Label = "Energy";
        stats[2].Value = energy.ToString("0.00");

        stats[3].Label = "Grounded";
        stats[3].Value = isGrounded.ToString();

        stats[4].Label = "Tired";
        stats[4].Value = isTired.ToString();

        stats[5].Label = "Rested";
        stats[5].Value = isRested.ToString();

        return stats;
    }
}
