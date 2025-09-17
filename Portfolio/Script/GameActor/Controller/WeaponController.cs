using UnityEngine;
using System.Collections.Generic;

using Portfolio.Extension;


/// <summary>
/// 무기슬롯
/// </summary>
public enum WeaponSlotType
{
    None = 0,
    Exclusive,              // 전용슬롯
    Skill,                  // 스킬슬롯
    Tumbling,
}

/// <summary>
/// 무기 컨트롤러
/// </summary>
public class WeaponController : ActorController
{
    public NormalWeapon weaponNormal
    {
        get { return mWeaponNormal; }
    }
    NormalWeapon mWeaponNormal = null;

    public Weapon weaponSkill
    {
        get { return mWeaponSkill; }
    }
    Weapon mWeaponSkill = null;

    protected List<Weapon> mEquipWeapons = new List<Weapon>();
    private Dictionary<ActorNodeType, Transform> mEquipAttachNodes = new Dictionary<ActorNodeType, Transform>();


    /// <summary>
    /// 무기 컨트롤러 초기화
    /// </summary>
    /// <param name="actor"></param>
    public override void Init(GameActor actor)
    {
        base.Init(actor);
    }

    /// <summary>
    /// 장면에서 제거 될때 호출되는 이벤트
    /// </summary>
    protected override void OnSceneLeaveActor()
    {
        if (mEquipAttachNodes.IsAny())
        {
            mEquipAttachNodes.Clear();
        }

        base.OnSceneLeaveActor();
    }


    /// <summary>
    /// 장착 중인 무기 스코프 활성
    /// </summary>
    public void ShowLaserScope(bool active)
    {
        weaponNormal?.ShowLaserScope(active);
    }

    /// <summary>
    /// 장착 무기 탄수 설정
    /// </summary>
    /// <param name="magazineCount"></param>
    public void SetMagazineCount(int magazineCount)
    {
        weaponNormal?.SetMagazineCount(magazineCount);
    }

    /// <summary>
    /// 무기 슬롯에 주어진 무기를 등록한다.
    /// </summary>
    public Weapon AddWeapon(ActorSkill skill)
    {
        return null;
    }


    public Weapon GetWeapon(int weaponIndex)
    {
        return null;
    }


    // <summary>
    /// 장착 무기의 사거리를 넘긴다.
    /// </summary>
    /// <returns></returns>
    public float GetAttackDist()
    {
        if (weaponNormal == null)
        {
            return 0f;
        }
        return weaponNormal.FiringDist;
    }



    /// <summary>
    ///  무기 장착 노드 가져오기
    /// </summary>
    /// <returns></returns>
    public Transform GetEquipAttachNode(ActorNodeType attachNode)
    {
        if (mEquipAttachNodes.ContainsKey(attachNode) == false)
        {
            return null;
        }
        return mEquipAttachNodes[attachNode];
    }


    public Vector3 GetCenterPos()
    {
        return mActor.DummyNodes.GetNode(ActorNodeType.Center).position;
    }


    /// <summary>
    /// 액터 사망 이벤트
    /// </summary>
    /// <param name="deadData"></param>
    void OnDeadEvent()
    {
        weaponNormal?.CeaseFire();
    }
}
