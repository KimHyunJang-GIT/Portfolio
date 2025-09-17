using Portfolio.Datas;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class WeaponEffect : MonoBehaviour
{
    protected Weapon mWeapon = null;
    protected GameActor mActor = null;

    protected abstract void onInitAwake(Weapon weapon);
    protected abstract void onInit(GameActor actor, bool isLobby);


    public void InitAwake(Weapon weapon)
    {
        mWeapon = weapon;
        onInitAwake(weapon);
    }

    public void Init(GameActor actor, bool isLobby)
    {
        mActor = mWeapon.weaponOwner;
        onInit(actor, isLobby);
    }

}
