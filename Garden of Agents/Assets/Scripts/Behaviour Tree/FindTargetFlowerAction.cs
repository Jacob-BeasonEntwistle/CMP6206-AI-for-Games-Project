using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections.Generic;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FindTargetFlower", story: "[Bee] find [flower] in [FlowerMemory]", category: "Action", id: "7e5898800f43286d85db96201d72d818")]
public partial class FindTargetFlowerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Bee;
    [SerializeReference] public BlackboardVariable<GameObject> Flower;
    [SerializeReference] public BlackboardVariable<List<GameObject>> FlowerMemory;

    protected override Status OnStart()
    {
        if (Bee == null) return Status.Failure;

        if (FlowerMemory.Value == null)
        {
            FlowerMemory.Value = new();
        }

        if (FlowerMemory.Value.Count <= 0)
        {
            foreach (GameObject flower in GameObject.FindGameObjectsWithTag("FlowerBed"))
            {
                FlowerMemory.Value.Add(flower);
            }
        }

        int bestFlower = 0;
        int highestResources = 0;

        // For the number of flowers
        for (int i = 0; i < FlowerMemory.Value.Count; i++)
        {
            int sum = 0;

            sum = FlowerMemory.Value[i].GetComponent<FlowerBed>().GetNectar() + FlowerMemory.Value[i].GetComponent<FlowerBed>().GetPollen();

            // If the sum of the nectar and pollen of the current flower is greater than the highest sum of previous flowers
            if (sum > highestResources)
            {
                // Select that one as the best flower and update the flower with the highest resources
                bestFlower = i;
                highestResources = sum;
            }
        }

        // Set the best flower as the target flower
        Flower.Value = FlowerMemory.Value[bestFlower];

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

