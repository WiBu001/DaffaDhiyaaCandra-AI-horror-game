using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetCanSeeTarget", story: "Set [CanSeeTarget] from [AI]", category: "Action", id: "7d56ac363bd6b373a10a9f8547d0a029")]
public partial class SetCanSeeTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> CanSeeTarget; // Variabel blackboard untuk status melihat target
    [SerializeReference] public BlackboardVariable<GhostAIController> AI; // Referensi ke AI hantu pada blackboard

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null && AI.Value.SightPerception == null) // Cek apakah referensi AI dan penglihatan valid
        {
            return Status.Failure;
        }

        CanSeeTarget.Value = AI.Value.SightPerception.CanSeePlayer; // Mengatur nilai CanSeeTarget dari status penglihatan hantu
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
