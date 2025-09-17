using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using Portfolio.Extension;
using Portfolio.Management;

public class WeaponWarningZone_Dogparm : BaseWeaponWarningZone
{
    public MeshRenderer[] redZone;

    const float lifeTime = 0.5f;
    int mCollisionLayer;
    float mAlpha = 0.1f;
    int mShowIndex = 0;
    int mHideIndex = 0;
    int mMaxExplodeCount = 0;
    Vector3[] mPositions = new Vector3[8];


    public override WARNING_TYPE WarningType => WARNING_TYPE.BOOMER;


    protected override void onInitAwake(Weapon weapon)
    {
        if (redZone != null && redZone.Length > 0)
        {
            mAlpha = redZone[0].material.GetColor("_Color").a;
        }

        mCollisionLayer = 0;
        mCollisionLayer += (1 << LayerMask.NameToLayer("Ground"));
        mCollisionLayer += (1 << LayerMask.NameToLayer("Wall"));
    }

    protected override void onInit(GameActor actor, bool isLobby)
    {
        gameObject.SetActive(false);
    }


    bool onSkillCast(object[] args)
    {
        if (mActor.Team != ActorManager.Instance.MainPlayer.Team)
        {
            return false;
        }

        var skill = args[0] as ActiveSkill;
        if (skill == null)
            return false;

        transform.SetParent(null, false);
        transform.position = new Vector3(0, offsetHeight, 0);

        var explodeDir = mWeapon.TargetDir;
        float damageCount = 3f;

        mMaxExplodeCount = Mathf.RoundToInt(damageCount);

        float atkDistance = mWeapon.FiringDist;
        float range = atkDistance / damageCount;
        var dir = mWeapon.TargetDir;

        getNext(mActor.GetPosition(), dir, 0.5f * range, out mPositions[0]);
        for (int i = 1; i < mMaxExplodeCount; i++)
        {
            if (getNext(mPositions[i - 1], dir, range, out mPositions[i]))
            {
            }
        }

        for (int i = 0; i < redZone.Length; i++)
        {
            if (i < redZone.Length && i < mPositions.Length)
            {
                redZone[i].transform.localPosition = mPositions[i].ToXZ();
            }
            redZone[i].transform.localScale = new Vector3(range, 0f, range);
            redZone[i].gameObject.SetActive(false);
        }
        gameObject.SetActive(true);

        mShowIndex = 0;
        mHideIndex = 0;

        show();
        Invoke("hide", lifeTime);

        return false;
    }

    bool getNext(Vector3 pos, Vector3 dir, float distance, out Vector3 result)
    {
        Ray ray = new Ray(pos + new Vector3(0, 0.2f, 0), dir);
        RaycastHit hit;

        result = pos;
        result += distance * dir;
        return false;
    }

    void show()
    {
        redZone[mShowIndex].gameObject.SetActive(true);
        mShowIndex++;
    }

    void hide()
    {
        redZone[mHideIndex].gameObject.SetActive(false);
        mHideIndex++;
        if (mHideIndex == mMaxExplodeCount)
        {
            transform.SetParent(mWeapon.transform, false);
            gameObject.SetActive(false);
        }
    }

}
