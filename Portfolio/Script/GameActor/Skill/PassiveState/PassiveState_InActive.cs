using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassiveState_InActive : PassiveState
{
    public override PassiveStateType GetStateType() => PassiveStateType.InActive;

    public PassiveState_InActive(PassiveSkill passive) : base(passive)
    {
    }
}
