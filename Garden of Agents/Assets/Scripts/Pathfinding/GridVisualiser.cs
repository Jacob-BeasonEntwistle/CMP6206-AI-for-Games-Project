using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GridVisualiser : MonoBehaviour
{
    [SerializeField] private PathfindingGrid grid;
    private Node[,] array;
    [SerializeField] private GameObject nodePrefab;

    private List<GameObject> visibleNodes = new();
    private bool refreshNodes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (grid == null)
        {
            grid = GameObject.FindGameObjectWithTag("Grid").GetComponent<PathfindingGrid>();
        }

        array = grid.GetGridArray();

        refreshNodes = true;

        foreach (Node n in array)
        {
            // Create the visual node
            GameObject node = Instantiate(nodePrefab, n.worldPosition, Quaternion.identity, this.transform);

            if (refreshNodes)
            {
                RefreshNodes(n, node);
            }

            // Add the node to a list
            visibleNodes.Add(node);
        }
    }

    void Update()
    {
        // If the nodes need refreshing
        if (refreshNodes)
        {
            // Create an index counter
            int index = 0;

            // Check each of the array's x coordinate
            for (int x = 0; x < array.GetLength(0); x++)
            {
                // Check each of the array's y coordinate
                for (int y = 0; y < array.GetLength(1); y++)
                {
                    // Use the node at that x/y coordinate to update the corresponding visible node
                    RefreshNodes(array[x, y], visibleNodes[index]);
                    // Increment the current index
                    index++;
                }
            }
        }
    }

    public void RefreshVisuals()
    {
        refreshNodes = true;
    }

    private void RefreshNodes(Node n, GameObject node)
    {
        float scentPercent = n.scentLevel / (float)grid.maxScentLevel;

        // Change the colour of the node based on the percentage of the scent (should create a gradient)
        Color nodeColour = Color.Lerp(
            Color.white,
            Color.green,
            scentPercent
        );

        // If the node isn't walkable
        if (!n.walkable)
        {
            // Set the colour of the node to red
            nodeColour = Color.red;
        }

        // If the node is the next node to move to
        if (n.isNextNode)
        {
            // Set the colour to blue
            nodeColour = Color.blue;
        }

        // If the node contains food
        if (n.food)
        {
            // Set the exact food node to yellow
            nodeColour = Color.yellow;
        }

        // Set the transparency to 50%
        nodeColour = new Color(nodeColour.r, nodeColour.g, nodeColour.b, 0.50f);

        node.GetComponent<Renderer>().material.color = nodeColour;
    }
}
