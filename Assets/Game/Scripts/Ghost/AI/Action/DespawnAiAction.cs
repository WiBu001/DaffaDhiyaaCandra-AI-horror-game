using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Despawn AI", story: "Despawn [AI]", category: "Action", id: "d40a5ab73205203550055dc05147063e")]
public partial class DespawnAiAction : Action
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
        
        AI.Value.Despawn(); // Memanggil fungsi despawn pada AI hantu
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
