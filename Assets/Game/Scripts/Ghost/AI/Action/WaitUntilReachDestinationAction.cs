using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait Until Reach Destination", story: "[AI] wait until reach destination", category: "Action", id: "55b05c5a456b923fa33b1d6671267c41")]
public partial class WaitUntilReachDestinationAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI; // Referensi ke AI hantu pada blackboard

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null) // Cek apakah referensi AI valid
        {
            return Status.Failure;
        }

        NavMeshAgent agent = AI.Value.NavMeshAgent; // Mengambil komponen NavMesh dari AI
 
        if (agent == null) // Cek apakah komponen NavMesh ada
        {
            return Status.Failure;
        }
 
        if (agent.pathPending == true) // Cek apakah jalur masih dihitung
        {
            return Status.Running;
        }

        if (agent.remainingDistance > agent.stoppingDistance + 0.5) // Cek apakah hantu belum mencapai tujuan
        {
            return Status.Running;
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
