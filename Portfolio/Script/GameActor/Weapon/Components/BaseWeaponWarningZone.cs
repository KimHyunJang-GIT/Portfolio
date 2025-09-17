using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using Portfolio.Datas;

public abstract class BaseWeaponWarningZone : WeaponEffect
{
    public enum WARNING_TYPE
    {
        NONE,
        ARC,
        BOOMER,
        HOOK,
        JUMP,
        LASER,
        RECT,
    }
    public abstract WARNING_TYPE WarningType { get; }
    protected const float offsetHeight = 0.25f;
}
