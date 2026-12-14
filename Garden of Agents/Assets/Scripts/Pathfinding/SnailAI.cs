using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.TerrainTools;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SnailAI : MonoBehaviour, IAIStatsProvider
{
    public PathfindingGrid grid;
    public Node currentNode;
    public Node previousNode;
    private Node nextNode;

    public bool findScent;
    public float moveTimer;
    public float smellTimer;

    public SnailFoodManager snailFoodManager;

    public bool isEating;
    public float eatingTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (grid == null)
        {
            grid = GameObject.FindWithTag("Grid").GetComponent<PathfindingGrid>();
        }

        // Set the starting/current node to the node it currently occupies
        currentNode = grid.NodeFromWorldPoint(transform.position);

        // Snap the agent to the centre of the current node
        transform.position = currentNode.worldPosition;

        findScent = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentNode.food)
        {
            isEating = true;
            grid.RefreshFoodData();
        }

        if (!isEating)
        {
            // If need to find next scent
            if (findScent == true)
            {
                smellTimer += Time.deltaTime;

                // If the timer is greater than or equal to 1.0f
                if (smellTimer >= 1.0f)
                {
                    // Find the next node with the strongest scent
                    FindStrongestScent();

                    // Reset timer
                    smellTimer = 0;
                }
            }

            moveTimer += Time.deltaTime;

            // If the timer is greater than or equal to 2.0f
            if (moveTimer >= 2.0f)
            {
                // Call the function that moves the agent to the next node
                MoveToNextNode(nextNode);

                // Reset timer
                moveTimer = 0;
            }
        }
        else
        {
            eatingTimer += Time.deltaTime;

            if (eatingTimer >= 10.0f)
            {
                isEating = false;
                eatingTimer = 0;
            }
        }
    }

    // Finds the neighbouring node with the strongest scent
    private void FindStrongestScent()
    {
        if (nextNode != null)
        {
            nextNode.isNextNode = false;
        }
        // Set the next node to none
        nextNode = null;

        // Get the list of neighbours of the current node
        List<Node> neighbours = grid.GetNeighbours(currentNode);

        // Initiate the strongest scent as the current node's scent
        int strongestScent = currentNode.scentLevel;

        // Set the next node to the current node by default (in case there are no valid neighbours to move to)
        nextNode = currentNode;

        // For each node in the list of neighbours
        foreach (Node node in neighbours)
        {
            // If the node is unwalkable, ignore it
            if (!node.walkable) continue;

            // If the node is the previously visited node, ignore it
            if (node == previousNode) continue;

            // If the scent level is greater than the current strongest scent
            if (node.scentLevel > strongestScent)
            {
                // Set the strongest scent to that nodes scent level
                strongestScent = node.scentLevel;
                // Make the next node to move to, the node with the strongest scent level
                nextNode = node;
            }
        }

        // Strongest scent found, reset to false
        findScent = false;

        nextNode.isNextNode = true;
        // Update the visual in-game grid
        grid.visualiser.RefreshVisuals();

        //// Make the previous node the current node before moving
        //previousNode = currentNode;
        //// Call the function that moves the agent to the next node
        //MoveToNextNode(nextNode);
    }

    // Moves the agent to the next node
    private void MoveToNextNode(Node nextNode)
    {
        nextNode.isNextNode = false;

        previousNode = currentNode;

        // Get the position of the next node and work out the rotation needed to face it
        Quaternion rotation = Quaternion.LookRotation(nextNode.worldPosition - transform.position, Vector3.up);
        // Apply the rotation to the agents current rotation
        transform.rotation = rotation;
        // Set the position of the agent to the next node's position
        transform.position = nextNode.worldPosition;

        // Set the current node to the next node in order to reset the movement process
        currentNode = nextNode;
        // Need to find next strongest scent
        findScent = true;
    }

    public bool GetIsEating()
    {
        return isEating;
    }

    public BasicAIStats GetBasicAIStats()
    {
        BasicAIStats stats = new BasicAIStats();

        stats.Name = $"Name: {gameObject.name}";
        stats.Type = "Type: Pathfinding";
        stats.Action = (isEating) ? "Action: Eating" : "Action: Moving";
        stats.Position = $"Position: {transform.position.ToString()}";
        stats.Target = (nextNode == null) ? "Target: None" : $"Target: {nextNode.worldPosition.ToString()}";

        return stats;
    }
    public SpecialAIStat[] GetSpecialAIStats()
    {
        SpecialAIStat[] stats = new SpecialAIStat[5];

        stats[0].Label = "Current Node";
        stats[0].Value = currentNode.worldPosition.ToString();

        stats[1].Label = "Previous Node";
        stats[1].Value = (previousNode == null) ? "None" : previousNode.worldPosition.ToString();

        stats[2].Label = "Eating";
        stats[2].Value = isEating.ToString();

        stats[3].Label = "Move Timer";
        stats[3].Value = moveTimer.ToString("0.00");

        stats[4].Label = "Eating Timer";
        stats[4].Value = eatingTimer.ToString("0.00");

        return stats;
    }
}
