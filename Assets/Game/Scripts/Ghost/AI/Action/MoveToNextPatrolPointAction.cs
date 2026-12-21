using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move To Next Patrol Point", story: "[AI] move to next patrol point", category: "Action", id: "a3c1f2e4b5d6789012345678abcdef01")]
public partial class MoveToNextPatrolPointAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI; // Referensi ke AI hantu pada blackboard

    // Mengatur tujuan NavMesh ke waypoint saat ini dan pindah ke waypoint berikutnya
    protected override Status OnStart()
    {
        if (AI.Value == null) // Cek apakah referensi AI valid
        {
            return Status.Failure;
        }

        if (AI.Value.PatrolPath == null || AI.Value.PatrolPath.HasWaypoints() == false) // Cek apakah jalur patrol tersedia
        {
            return Status.Failure;
        }

        if (AI.Value.NavMeshAgent == null || AI.Value.NavMeshAgent.isOnNavMesh == false) // Cek apakah NavMesh valid
        {
            return Status.Failure;
        }

        AI.Value.NavMeshAgent.SetDestination(AI.Value.PatrolPath.CurrentWaypoint); // Mengatur tujuan NavMesh ke waypoint saat ini
        AI.Value.PatrolPath.MoveToNextWaypoint(); // Pindah ke waypoint berikutnya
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
