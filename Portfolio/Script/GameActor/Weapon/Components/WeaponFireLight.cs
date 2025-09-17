using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 무기 라이트 데이터
/// </summary>
public class WeaponFireLight
{
    public Transform mLightTr = null;
    public bool mEnabled = false;
    public int mTickCount = 0;

    public WeaponFireLight(Transform light)
    {
        mLightTr = light;
        mEnabled = false;
        mTickCount = 0;
    }       

    /// <summary>
    /// 발포 시작 호출
    /// </summary>
    public void PlayFire()
    {
        mEnabled = true;
        mTickCount = 0;
        mLightTr.SetActiveSelf(true);
    }

    /// <summary>
    /// 발포 중단 호출
    /// </summary>
    public void StopFire()
    {
        mEnabled = false;
        mTickCount = 0;
        mLightTr.SetActiveSelf(false);
    }

    /// <summary>
    /// 발포상태 업데이트
    /// </summary>
    public void FireLightTick()
    {
        if (mLightTr != null)
        {
            mLightTr.SetActiveSelf(mEnabled);
        }
        // 발포 틱 업데이트
        if (mEnabled)
        {
            mTickCount++;
            if (mTickCount >= 2)
                mEnabled = false;
        }
    }
}
