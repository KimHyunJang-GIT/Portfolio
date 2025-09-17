using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Management;

public class WeaponWarningZone_Hook : BaseWeaponWarningZone
{
    public MeshRenderer redZone;

    float mMaxRange;
    float mAlpha = 0.1f;


    public override WARNING_TYPE WarningType => WARNING_TYPE.HOOK;

    protected override void onInitAwake(Weapon weapon)
    {
        mAlpha = redZone.material.GetColor("_Color").a;
    }

    protected override void onInit(GameActor actor, bool isLobby)
    {
        mMaxRange = mWeapon.FiringDist;

        redZone.transform.localPosition = new Vector3(0f, offsetHeight, 0.5f * mMaxRange);
        if (actor.Team == ActorManager.Instance.MainPlayer.Team)
            redZone.material.SetColor("_Color", new Color(1, 1, 0, mAlpha));
        else
            redZone.material.SetColor("_Color", new Color(1, 0, 0, mAlpha));

        gameObject.SetActive(false);
    }



    protected bool onHookBegin(object[] args)
    {
        transform.SetParent(mWeapon.weaponOwner.transform, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        gameObject.SetActive(true);

        updateRange();
        return false;
    }

    protected bool onHookTarget(object[] args)
    {
        gameObject.SetActive(false);

        transform.SetParent(mWeapon.transform, false);
        transform.localPosition = Vector3.zero;
        return false;
    }


    protected bool onHookEnd(object[] args)
    {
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
        redZone.transform.localPosition = new Vector3(0f, offsetHeight, 0.5f * range);
    }

    private void Update()
    {
        updateRange();
    }
}
