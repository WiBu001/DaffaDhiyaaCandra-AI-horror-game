using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetTargetIsHiding", story: "Set [TargetIsHiding] from [AI]", category: "Action", id: "fa704a8bd9512af4682fb03b32094f2a")]
public partial class SetTargetIsHidingAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> TargetIsHiding; // Variabel blackboard untuk status bersembunyi target
    [SerializeReference] public BlackboardVariable<GhostAIController> AI; // Referensi ke AI hantu pada blackboard

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null && AI.Value.Target == null) // Cek apakah referensi AI dan target valid
        {
            return Status.Failure;
        }

        TargetIsHiding.Value = AI.Value.Target.IsHiding; // Mengatur nilai TargetIsHiding dari status bersembunyi target
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
