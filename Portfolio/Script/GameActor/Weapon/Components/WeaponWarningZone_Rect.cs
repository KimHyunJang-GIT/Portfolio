using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Datas;
using Portfolio.Management;

public class WeaponWarningZone_Rect : BaseWeaponWarningZone
{
    public MeshRenderer redZone;

    float mLocalHeight;
    float mMaxRange;
    float mAlpha = 0.1f;

    public override WARNING_TYPE WarningType => WARNING_TYPE.RECT;

    protected override void onInitAwake(Weapon weapon)
    {
        mAlpha = redZone.material.GetColor("_Color").a;
    }

    protected override void onInit(GameActor actor, bool isLobby)
    {
        mMaxRange = mWeapon.FiringDist;
        redZone.transform.localPosition = new Vector3(0f, offsetHeight, 0.5f * mMaxRange);
        redZone.transform.localScale = new Vector3(0.05f, 1f, 0.1f * mMaxRange);
        if (actor.Team == ActorManager.Instance.MainPlayer.Team)
            redZone.material.SetColor("_Color", new Color(1, 1, 0, mAlpha));
        else
            redZone.material.SetColor("_Color", new Color(1, 0, 0, mAlpha));

        gameObject.SetActive(false);
    }


    protected bool onSkill_Begin(object[] args)
    {
        if (mActor.Team != ActorManager.Instance.MainPlayer.Team)
        {
            return false;
        }

        transform.SetParent(mWeapon.weaponOwner.transform, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        gameObject.SetActive(true);

        updateRange();
        return false;
    }


    protected bool onSkill_End(object[] args)
    {
        if (mActor.Team != ActorManager.Instance.MainPlayer.Team)
        {
            return false;
        }

        gameObject.SetActive(false);

        transform.SetParent(mWeapon.transform, false);
        transform.localPosition = Vector3.zero;
        return false;
    }


    float getRange()
    {
        int layerMask = (1 << LayerMask.NameToLayer("Wall"));
        RaycastHit hit;
        if (Physics.Raycast(transform.position + new Vector3(0, 0.5f, 0), mWeapon.TargetDir, out hit, mMaxRange, layerMask))
        {
            return hit.distance;
        }
        else
        {
            return mMaxRange;
        }
    }

    void updateRange()
    {
        var range = getRange();
        redZone.transform.localPosition = new Vector3(0f, mLocalHeight + offsetHeight, 0.5f * range);
        redZone.transform.localScale = new Vector3(0.05f, 1f, 0.1f * range);
    }

    private void Update()
    {
        updateRange();
    }
}
