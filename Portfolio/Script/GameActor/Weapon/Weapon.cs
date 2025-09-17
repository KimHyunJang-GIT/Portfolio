using UnityEngine;
using UnityEngine.AI;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Extension;


/// <summary>
/// 무기 베이스 클래스
/// </summary>
public abstract partial class Weapon : MonoBehaviour
{
    protected abstract bool onOpenFire(Vector3 targetPos);
    protected virtual void onCreateBullet() { }
    protected abstract void onCeaseFire();

    public int Level { get; protected set; } = 1;
    public float FiringDist { get; protected set; } = 5f;
    public float magazineCount
    {
        get { return mMagazinCount; }
    }
    protected float mMagazinCount = 1;

    protected enum WeaponState
    {
        Idle,
        Firing,
        Reloading,
    }
    protected WeaponState weaponState = WeaponState.Idle;

    public bool isReloading
    {
        get { return weaponState == WeaponState.Reloading; }
    }

    public Transform[] shellTriggers = null;
    public Transform[] fireLight = null;
    public Transform[] laserScope = null;

    public GameActor weaponOwner => mActor;
    protected GameActor mActor = null;
    protected BattlePlayer mBattlePlayer = null;

    public Vector3 TargetPos => mSkill.TargetPos;
    public Vector3 TargetDir => mSkill.TargetDir;


    public int bulletCount => mBulletCount;
    int mBulletCount = 0;

    protected ActorSkill mSkill = null;

    bool mAwaked = false;
    protected bool isEquipment = false;
    protected WeaponNodes[] mWeaponNodes = null;

    protected ActionController mActionController = null;
    protected WeaponEffect_LaserScope mLaserScopeController = null;
    protected WeaponEffect_FireLight mFireEffectController = null;
    List<WeaponEffect> mWeaponComponents = new List<WeaponEffect>();

    public bool IsAutoFire => mAutoFire;
    protected bool mAutoFire = false;
    protected int mFireIndex = 0;
    protected int mMaxBurstCount = 0;
    protected int[] mFireRates;
    protected int mShootCount = 0;
    protected float mBaseAnimSpeed = 1f;


    private void Awake()
    {
        if (mAwaked)
            return;

        mAwaked = true;

        var components = GetComponentsInChildren<WeaponEffect>();
        mWeaponComponents.AddRange(components);

        mLaserScopeController = gameObject.GetOrAddComponent<WeaponEffect_LaserScope>();
        mWeaponComponents.Add(mLaserScopeController);

        mFireEffectController = gameObject.GetOrAddComponent<WeaponEffect_FireLight>();
        mWeaponComponents.Add(mFireEffectController);

        foreach (var compo in mWeaponComponents)
        {
            compo.InitAwake(this);
        }
        onAwake();
    }

    protected virtual void onAwake()
    {
    }


    /// <summary>
    /// 무기 초기화
    /// </summary>
    /// <param name="baseData"></param>
    public void Init(GameActor actor, ActorSkill skill)
    {
        Awake();
        _SetWeaponState(WeaponState.Idle);

        mActor = actor;
        mActionController = actor.GetActionController();
        mBattlePlayer = actor as BattlePlayer;
        mSkill = skill;

        // 탄창 갯수 전달
        SetMagazineCount(30f);


        mFireIndex = 0;
        mBaseAnimSpeed = 1f;

        onInit();
    }

    protected virtual void onInit()
    {
    }


    /// <summary>
    /// 로비장면에서 초기화 루틴
    /// </summary>
    /// <param name="baseData"></param>
    public virtual void InitLobby(WeaponController weaponController)
    {
        Awake();
        mActor = weaponController.Actor;
        mBattlePlayer = weaponController.Actor as BattlePlayer;
        foreach (var compo in mWeaponComponents)
        {
            compo.Init(null, true);
        }
        mFireEffectController.StopFireLight();
    }


    /// <summary>
    /// 무기 발포 호출
    /// </summary>
    /// <returns></returns>
    public bool OpenFire(Vector3 targetPos)
    {
        DLogger.Log($"Weapon.OpenFire : magazineCount [{magazineCount}]");

        _SetWeaponState(WeaponState.Firing);
        mShootCount = 0;

        bool result =  onOpenFire(targetPos);

        return result;
    }

    public void Shoot(int fireTriggerIndex)
    {
    }

    /// <summary>
    /// 무기 발포 중단
    /// </summary>
    public void CeaseFire()
    {
        if (weaponState != WeaponState.Firing)
        {
            return;
        }

        DLogger.Log($"Weapon.CeaseFire : magazineCount [{magazineCount}]");

        _SetWeaponState(WeaponState.Idle);
        mActionController.SetFireParameter(false);
        mFireEffectController.StopFireLight();
        onCeaseFire();
    }


    public void SetMagazineCount(float value)
    {
        mMagazinCount = value;
    }

    public bool IsEmptyMagazine()
    {
        return mMagazinCount < 1f;
    }

    public bool HasMagazine()
    {
        return mMagazinCount >= 1f;
    }


    public void ShowLaserScope(bool value)
    {
        mLaserScopeController?.ShowLaserScope(value);
    }

    
    protected void _SetWeaponState(WeaponState state)
    {
        weaponState = state;
    }


    public Transform GetFireTrigger(int fireTriggerIndex)
    {
        if (fireTriggerIndex >= 0 && fireTriggerIndex < mWeaponNodes.Length)
        {
            return mWeaponNodes[fireTriggerIndex].GetNode(WeaponNodeType.FireTrigger);
        }
        return mActor.GetTransform();
    }


    protected virtual void Update()
    {
    }
}

