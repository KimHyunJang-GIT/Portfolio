using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassiveState_Active : PassiveState
{
    public override PassiveStateType GetStateType() => PassiveStateType.Active;

    public PassiveState_Active(PassiveSkill passive) : base(passive)
    {
    }
}
