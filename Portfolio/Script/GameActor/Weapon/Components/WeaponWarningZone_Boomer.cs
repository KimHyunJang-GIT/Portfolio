using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using Portfolio.Management;

public class WeaponWarningZone_Boomer : BaseWeaponWarningZone
{
    public MeshRenderer redZone;
    public float delayTime = 1f;

    float mAlpha = 0.1f;

    public override WARNING_TYPE WarningType => WARNING_TYPE.BOOMER;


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
        if (mActor.Team != ActorManager.Instance.MainPlayer.Team)
        {
            return false;
        }

        transform.SetParent(null, false);
        transform.position = mWeapon.TargetPos + new Vector3(0, offsetHeight, 0);
        gameObject.SetActive(true);

        Invoke("onSkill_End", delayTime);
        return false;
    }

    void onSkill_End()
    {
        transform.SetParent(mWeapon.transform, false);
        gameObject.SetActive(false);
    }
}
