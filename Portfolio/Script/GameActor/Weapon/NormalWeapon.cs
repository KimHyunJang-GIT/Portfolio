using UnityEngine;
using System.Collections.Generic;

using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;
using Portfolio.Utils;

public enum WeaponSubState
{
    INIT,
    FIRING,
    FIRE_REMAIN_BULLETS,
    COMPLETED,
}

public abstract class NormalWeapon : Weapon
{
    public WeaponSubState SubState
    {
        get { return mSubState; }
    }
    protected WeaponSubState mSubState = WeaponSubState.INIT;

    protected int mMaxComboCount = 1;
    int mComboIndex = 0;
    float mLastDelayTime = 0f;
    float mReloadTickTime = 0f;
    NormalSkill mNormalSkill = null;

    protected override void onInit()
    {
        base.onInit();

        mNormalSkill = mSkill as NormalSkill;
        mComboIndex = 0;
        mMaxComboCount = 1;
        mFireIndex = 0;
    }


    public void CloseFire()
    {
        if (weaponState != WeaponState.Firing)
            return;
        mSubState = WeaponSubState.FIRE_REMAIN_BULLETS;
    }


    /// <summary>
    /// 무기 재장전
    /// </summary> 
    public void StartReload()
    {
        switch (weaponState)
        {
            case WeaponState.Firing:
                CeaseFire();
                break;
            case WeaponState.Reloading:
                return;
            default:
                break;
        }

        _SetWeaponState(WeaponState.Reloading);
        mFireEffectController.StopFireLight();
    }

    public void CancelReload(bool cooltimeReset)
    {
        CancelInvoke("reload_one");
        CancelInvoke("reload_full");
        reload_complted();
    }


    void reload_one()
    {
        if (weaponState != WeaponState.Reloading)
            return;

        SetMagazineCount(magazineCount + 1);
    }


    void reload_full()
    {
        SetMagazineCount(30f);
        reload_complted();
    }


    void reload_complted()
    {
        _SetWeaponState(WeaponState.Idle);
    }


    protected override bool onOpenFire(Vector3 targetPos)
    {
        if (IsInvoking("reload_one"))
            CancelInvoke("reload_one");
        if (IsInvoking("reload_full"))
            CancelInvoke("reload_full");

        mSubState = WeaponSubState.FIRING;
        mFireIndex = 0;
        mShootCount = 0;

        mActionController.SetFireParameter(true);
        float waitTime = mFireRates[0].ToPerTenThousand01();
        if (waitTime > 0)
            mActionController.SetAttackSpeedParameter(mBaseAnimSpeed / waitTime);
        else
            mActionController.SetAttackSpeedParameter(mBaseAnimSpeed);

        return true;
    }


    protected override void onCeaseFire()
    {
        mSubState = WeaponSubState.INIT;
        mFireIndex = 0;
        mShootCount = 0;
        mActionController.SetAttackSpeedParameter(1f);

        if (IsInvoking("next"))
            CancelInvoke("next");
        if (IsInvoking("shoot"))
            CancelInvoke("shoot");
        if (IsInvoking("resume"))
            CancelInvoke("resume");
        if (IsInvoking("complete"))
            CancelInvoke("complete");
    }


    protected void initWeaponDummys(WeaponController weaponController, Transform[] dummyList)
    {
        if (weaponController == null)
            return;

        dummyList[0].SetParent(weaponController.GetEquipAttachNode(ActorNodeType.LHand));
        dummyList[1].SetParent(weaponController.GetEquipAttachNode(ActorNodeType.RHand));

        dummyList[0].localPosition = Vector3.zero;
        dummyList[0].localRotation = Quaternion.identity;
        dummyList[1].localPosition = Vector3.zero;
        dummyList[1].localRotation = Quaternion.identity;
    }


    void invokeComplete(float waitTime)
    {
        mSubState = WeaponSubState.COMPLETED;
        if (IsInvoking("complete") == false)
        {
            Invoke("complete", waitTime);
        }
    }


    bool onAnimEvent(object[] args)
    {
        if (weaponState != WeaponState.Firing)
            return false;

        ANIM_EVENT animEvent = (ANIM_EVENT)args[0];
        if (animEvent >= ANIM_EVENT.ATTACK && animEvent < ANIM_EVENT.ATTACK_END)
        {
            Shoot(0);
            if (IsEmptyMagazine())
            {
                mActionController.SetAttackSpeedParameter(0f);
                invokeComplete(mFireRates[mFireRates.Length - 1].ToPerTenThousand01());
            }
            else
            {
                mFireIndex = ++mFireIndex % mFireRates.Length;

                if (mFireIndex == 0)
                {
                    float waitTime = mFireRates[mFireRates.Length - 1].ToPerTenThousand01() - mFireRates[0].ToPerTenThousand01();
                    mActionController.SetAttackSpeedParameter(0f);
                    Invoke("resume", waitTime);
                }
            }
        }
        return false;
    }


    protected void shoot()
    {
        if (weaponState != WeaponState.Firing)
            return;

        if (mShootCount > 0 && mFireIndex == 0 && IsAutoFire == false)
        {
            CeaseFire();
            return;
        }

        switch (mSubState)
        {
            case WeaponSubState.FIRING:
                if (HasMagazine())
                {
                    int triggerNum = mComboIndex++ % mMaxComboCount;
                    Shoot(triggerNum);
                }
                break;
            case WeaponSubState.FIRE_REMAIN_BULLETS:
                if (mShootCount == 0 || mFireIndex != 0)
                {
                    if (HasMagazine())
                    {
                        int triggerNum = mComboIndex++ % mMaxComboCount;
                        Shoot(triggerNum);
                    }
                }
                else
                {
                    invokeComplete(mLastDelayTime);
                    return;
                }
                break;
            case WeaponSubState.COMPLETED:
                return;
        }


        if (IsEmptyMagazine())
        {
            invokeComplete(mLastDelayTime);
        }
        else
        {
            mActionController.SetFireParameter(true);
        }
    }


    void next()
    {
        float waitTime = Mathf.Max(0f, mFireRates[mFireIndex].ToPerTenThousand01());
        mFireIndex = ++mFireIndex % mMaxBurstCount;
        Invoke("shoot", waitTime);
    }


    void resume()
    {
        if (mSubState != WeaponSubState.FIRING)
        {
            CeaseFire();
            return;
        }

        if (IsEmptyMagazine())
        {
            CeaseFire();
            return;
        }

        if (mShootCount > 0 && mFireIndex == 0 && IsAutoFire == false)
        {
            CeaseFire();
            return;
        }

        float waitTime = mFireRates[0].ToPerTenThousand01();
        mActionController.SetAttackSpeedParameter(mBaseAnimSpeed / waitTime);
        //mActionController.SetFireParameter(true);
    }

    void complete()
    {
        CeaseFire();
    }
}
