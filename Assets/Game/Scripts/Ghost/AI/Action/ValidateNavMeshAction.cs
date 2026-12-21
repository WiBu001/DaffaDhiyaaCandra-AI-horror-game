using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Validate NavMesh", story: "Validate NavMesh from [AI]", category: "Action", id: "1f273f396726038544e62dc242f510c3")]
public partial class ValidateNavMeshAction : Action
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

        if (AI.Value.NavMeshAgent == null) // Cek apakah komponen NavMesh ada
        {
            return Status.Failure;
        }

        if (AI.Value.NavMeshAgent.isActiveAndEnabled == false) // Cek apakah NavMesh aktif
        {
            return Status.Failure;
        }
        if (AI.Value.NavMeshAgent.isOnNavMesh == false) // Cek apakah hantu berada di atas NavMesh
        {
            return Status.Failure;
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
