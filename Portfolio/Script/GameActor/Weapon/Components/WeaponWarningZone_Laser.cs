using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Datas;
using Portfolio.Management;

public class WeaponWarningZone_Laser : BaseWeaponWarningZone
{
    public MeshRenderer redZone;
    public Transform offset;

    Vector3 mLocalPos = Vector3.zero;
    float mMaxRange;
    float mAlpha = 0.1f;

    public override WARNING_TYPE WarningType => WARNING_TYPE.LASER;

    protected override void onInitAwake(Weapon weapon)
    {
        mAlpha = redZone.material.GetColor("_Color").a;
    }

    protected override void onInit(GameActor actor, bool isLobby)
    {
        mMaxRange = mWeapon.FiringDist;
        
        transform.SetParent(actor.transform);
        transform.localPosition = new Vector3(0, offsetHeight, 0);
        transform.localRotation = Quaternion.identity;

        redZone.transform.localPosition = new Vector3(0, 0, 0.5f * mMaxRange);
        redZone.transform.localScale = new Vector3(0.05f, 1f, 0.1f * mMaxRange);
        if (actor.Team == ActorManager.Instance.MainPlayer.Team)
            redZone.material.SetColor("_Color", new Color(1, 1, 0, mAlpha));
        else
            redZone.material.SetColor("_Color", new Color(1, 0, 0, mAlpha));

        gameObject.SetActive(false);
    }


    protected bool onSkillCast(object[] args)
    {
        UltimateSkill skill = args[0] as UltimateSkill;
        gameObject.SetActive(true);
        return false;
    }

    protected bool onSkillEnd(object[] args)
    {
        gameObject.SetActive(false);
        return false;
    }
}
