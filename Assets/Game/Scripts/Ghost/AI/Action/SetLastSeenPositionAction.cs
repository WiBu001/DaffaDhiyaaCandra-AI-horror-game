using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetLastSeenPosition", story: "Set [LastSeenPosition] from [AIController]", category: "Action", id: "521595461635b6b750510ed3dbc7075a")]
public partial class SetLastSeenPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> LastSeenPosition; // Variabel blackboard untuk posisi terakhir target yang terlihat
    [SerializeReference] public BlackboardVariable<GhostAIController> AIController; // Referensi ke AI hantu pada blackboard

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (LastSeenPosition == null || AIController?.Value == null) // Cek apakah referensi valid
        {
            return Status.Failure;
        }

        if (AIController.Value.SightPerception.CanSeePlayer == true) // Hanya update saat ghost melihat player
        {
            LastSeenPosition.Value = AIController.Value.SightPerception.LastSeenPosition;
        }

        // Replace LastSeenPosition with the actual property/field name on GhostAIController.
        // LastSeenPosition.Value = AIController.Value.SightPerception.LastSeenPosition; // Mengatur posisi terakhir target dari komponen penglihatan hantu
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
