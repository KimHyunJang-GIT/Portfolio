using UnityEngine;
using System.Collections;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 듀얼 총기류 무기 클래스
/// </summary>
public class DualFirearmWeapon : NormalWeapon
{
    [SerializeField] protected Transform[] weaponDummys = null;

    protected override void onInit()
    {
        base.onInit();

        mMaxComboCount = 2;
        initWeaponDummys(mActor.GetWeaponController(), weaponDummys);
    }

    public override void InitLobby(WeaponController weaponController)
    {
        base.InitLobby(weaponController);

        initWeaponDummys(weaponController, weaponDummys);
    }


}
