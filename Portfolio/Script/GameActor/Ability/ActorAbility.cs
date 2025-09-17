using System.Collections.Generic;
using UnityEngine;
 
using Portfolio.Extension;

// 스탯 유형 타입
public enum StatType
{
    None = 0,

    MaxHP = 0,         // 최대 생명력
    AtkPower,          // 공격력
    AtkDef,            // 방어력
    AtkSpd,            // 공속
    CritProb,          // 치명타 데미지 발생확률
    CritDmg,           // 치명타 데미지 비율
    MoveSpd,           // 이속
    Cooldown,          // 쿨타임 보정
    RecoveryDelay,     // 회복 시간
    AffectRes,         // 상태이상 저항
}

/// <summary>
/// 액터 능력치 클래스
/// </summary>
public abstract class ActorAbility
{
    protected abstract void onInit();

    Dictionary<StatType, float> mStats = new Dictionary<StatType, float>();

    public float this[StatType statType]
    {
        get
        {
            float value = 0f;
            mStats.TryGetValue(statType, out value);
            return value;
        }

        set
        {
            float oldValue = 0f;
            mStats.TryGetValue(statType, out oldValue);
            mStats[statType] = value;
        }
    }

    public int Level
    {
        get { return mLevel; }
    }
    protected int mLevel = 1;

    
    public int Grade { get; protected set; } = 1;           // 기본등급 grade_
    
    public long Exp { get; protected set; } = 0L;           // 경험치 exp_


    public int CurHP
    {
        get { return mCurHp; }
        set
        {
            float oldValue = mCurHp;
            mCurHp = Mathf.Min(Mathf.Max(value, 0), MaxHP);
        }
    }
    protected int mCurHp = 100;


    public int MaxHP
    {
        get { return mMaxHp; }
        set
        {
            float oldValue = mMaxHp;
            mMaxHp = Mathf.Max(1, value);
        }
    }
    protected int mMaxHp = 100;

    public float SkillGauge
    {
        get { return mSkillGauge; }
        set
        {
            float oldValue = mSkillGauge;
            mSkillGauge = Mathf.Min(MaxSkillGauge, value);
        }
    }
    protected float mSkillGauge = 0f;

    public float MaxSkillGauge
    {
        get { return mMaxSkillGauge; }
    }
    protected float mMaxSkillGauge = 10000f;


    public float MoveSpeed
    {
        get { return mMoveSpeed; }
    }
    protected float mMoveSpeed = 1f;        // 이동 속도


    public float CritProb
    {
        get { return mCritProb; }
    }
    protected float mCritProb = 0f;


    public float CritDamage
    {
        get { return mCritDamage; }
    }
    protected float mCritDamage = 0f;


    public int AtkPower 
    {   
        get { return mAtkPower; }
    }
    protected int mAtkPower = 1;


    public float Defence
    {
        get { return mDefence; }
    }
    protected float mDefence = 0f;


    public float RecoveryDelay
    {
        get { return mRecoveryDelay; }
    }
    protected float mRecoveryDelay;


    public void Init()
    {
        this[StatType.MaxHP] = 100;

        onInit();
        UpdateAbilities();
        mCurHp = MaxHP;
    }

    public void AddStat(StatType statType, float value, bool update = true)
    {
        this[statType] += value;

        if (update)
        {
            UpdateAbilities();
        }
    }


    /// <summary>
    /// 액터 사망 여부
    /// </summary>
    /// <returns></returns>
    public bool IsDead() => (0 >= mCurHp) ? true : false;

    /// <summary>
    /// 액터 체력 퍼센트
    /// </summary>
    /// <returns></returns>
    public float GetHpPercentage() => ((float)mCurHp / (float)MaxHP) * 100f;


    /// <summary>
    /// 레벨 증가분 적용 스탯 리턴
    /// </summary>
    /// <param name="baseStat"></param>
    /// <param name="levelStat"></param>
    /// <returns></returns>
    public int GetAbilityLvGrowth(int baseStat, int leveling)
    {
        return baseStat + (leveling * Mathf.Max(0, Level - 1));
    }
    public float GetAbilityLvGrowth(float baseStat, float leveling)
    {
        return baseStat + (leveling * Mathf.Max(0, Level - 1));
    }

    /// <summary>
    /// 액터 능력치 스탯 갱신
    /// </summary>
    protected virtual void UpdateAbilities()
    {
    }


    /// <summary>
    /// 공격력 계산
    /// </summary>
    private float CalcAtkPowerFormula()
    {
        return 1;
    }

    /// <summary>
    /// 공격 치명타 데미지 계산
    /// </summary>
    private float CalcCritDamageFormula()
    {
        return 1;
    }


    /// <summary>
    /// 공격 파라메터 데이터로 데미지 산출
    /// </summary>
    /// <param name="atkParam"></param>
    /// <returns></returns>
    public float CalculateDamage()
    {
        return Mathf.Max(0f, CalcAtkPowerFormula()) + CalcCritDamageFormula();
    }

    /// <summary>
    /// 공격 파라메터 데이터 설정
    /// </summary>
    /// <param name="atkParam"></param>
    public float GetAtkParam()
    {
        return Mathf.Max(0f, CalcAtkPowerFormula()) + CalcCritDamageFormula();
    }


    public float GetPower(int weaponPower)
    {
        return this[StatType.AtkPower];
    }
}

