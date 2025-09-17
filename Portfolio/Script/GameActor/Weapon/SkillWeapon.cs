using UnityEngine;
using System.Collections;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 투척류 무기 클래스
/// </summary>
public class SkillWeapon : Weapon
{
    protected override void onInit()
    {
    }

    protected override bool onOpenFire(Vector3 targetPos)
    {
        SetMagazineCount(30f);
        return true;
    }


    protected override void onCeaseFire()
    {
        if (IsInvoking("shoot"))
            CancelInvoke("shoot");
    }

    void shoot()
    {
        if (weaponState != WeaponState.Firing)
            return;
        if (IsEmptyMagazine())
            return;

        Shoot(0);
        if (HasMagazine())
        {
            float waitTime = mFireRates[mFireIndex].ToPerTenThousand01();
            mFireIndex = ++mFireIndex % mMaxBurstCount;

            Invoke("shoot", waitTime);
        }
    }


    bool onAnimEvent(object[] args)
    {
        if (weaponState != WeaponState.Firing)
            return false;

        ANIM_EVENT animEvent = (ANIM_EVENT)args[0];
        if (animEvent == ANIM_EVENT.ATTACK)
        {
            Shoot(0);

            if (IsEmptyMagazine())
                CeaseFire();
        }
        return false;
    }

}
