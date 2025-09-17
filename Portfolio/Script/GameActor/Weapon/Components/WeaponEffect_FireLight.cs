using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Portfolio.Datas;
using Portfolio.Extension;
using Portfolio.Utils;


public class WeaponEffect_FireLight : WeaponEffect
{
    Transform[] shellTriggers = null;
    List<WeaponFireLight> weaponLights = new List<WeaponFireLight>();


    protected override void onInitAwake(Weapon weapon)
    {
        shellTriggers = weapon.shellTriggers;
        if (weapon.fireLight != null)
        {
            foreach (var light in weapon.fireLight)
            {
                weaponLights.Add(new WeaponFireLight(light));
            }
        }
    }

    protected override void onInit(GameActor actor, bool isLobby)
    {
    }

    bool onCreateBullet(object[] args)
    {
        int triggerIndex = (int)args[1];
        PlayFireEffect(triggerIndex);
        return false;
    }

    private void Update()
    {
        if (weaponLights.IsAny())
        {
            foreach (var weaponLight in weaponLights)
            {
                weaponLight.FireLightTick();
            }
        }
    }

    public void PlayFireEffect(int triggerIndex)
    {
        // ���� ����Ʈ Ȱ��
        if (weaponLights.IsInOfRange(triggerIndex))
        {
            if (weaponLights[triggerIndex] != null)
            {
                weaponLights[triggerIndex].PlayFire();
            }
        }
    }


    public void StopFireLight()
    {
        if (weaponLights.IsAny())
        {
            foreach (var weaponLight in weaponLights)
            {
                weaponLight.StopFire();
            }
        }
    }
}
