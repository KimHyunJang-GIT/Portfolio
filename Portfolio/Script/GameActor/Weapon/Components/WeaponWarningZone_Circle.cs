using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using Portfolio.Management;

public class WeaponWarningZone_Circle : BaseWeaponWarningZone
{
    public MeshRenderer redZone;

    float mAlpha = 0.1f;

    public override WARNING_TYPE WarningType => WARNING_TYPE.JUMP;

    protected override void onInitAwake(Weapon weapon)
    {
        mAlpha = redZone.material.GetColor("_Color").a;
    }

    protected override void onInit(GameActor actor, bool isLobby)
    {
        gameObject.SetActive(false);
    }

    bool onSkill_Begin(object[] args)
    {
        if (mActor.Team == ActorManager.Instance.MainPlayer.Team)
        {
            return false;
        }

        transform.SetParent(null, false);
        transform.position = mWeapon.TargetPos + new Vector3(0, offsetHeight, 0);
        gameObject.SetActive(true);
        return false;
    }

    bool onSkill_End(object[] args)
    {
        if (mActor.Team == ActorManager.Instance.MainPlayer.Team)
        {
            return false;
        }

        transform.SetParent(mWeapon.transform, false);
        gameObject.SetActive(false);
        return false;
    }
}
