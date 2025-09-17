using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Datas;

public class WeaponEffect_LaserScope : WeaponEffect
{
    Transform[] mLaserScopes;

    protected override void onInitAwake(Weapon weapon)
    {
        mLaserScopes = weapon.laserScope;
    }

    protected override void onInit(GameActor actor, bool isLobby)
    {
        ShowLaserScope(!isLobby);
    }

    bool onActionChanged(object[] args)
    {
        ActionCode code = (ActionCode)args[0];
        switch (code)
        {
            case ActionCode.Idle:
                ShowLaserScope(true);
                break;
        }
        return false;
    }

    bool onOpenFire(object[] args)
    {
        ShowLaserScope(true);
        return false;
    }

    bool onCeaseFire(object[] args)
    {
        ShowLaserScope(true);
        return false;
    }

    bool onReloading(object[] args)
    {
        ShowLaserScope(false);
        return false;
    }

    bool onReloadCompleted(object[] args)
    {
        ShowLaserScope(true);
        return false;
    }

    public void ShowLaserScope(bool value)
    {
        if (mLaserScopes == null)
            return;
        foreach (var obj in mLaserScopes)
        {
            obj.gameObject.SetActive(value);
        }
    }
}
