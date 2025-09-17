using System;
using System.Collections.Generic;

using UnityEngine;
using SimpleJSONUtil;


// 상태효과 데이터 선언부

namespace Portfolio.Datas
{
    // 버프타입
    public enum BuffType
    {
        Buff = 0,       // 버프형
        Debuff,         // 디버프형
    }

    // 상태이상 적용 타입
    public enum AffectValRefType
    {
        None = 0,           // 액티브
        ABaseMaxHP,         // 액터의 캐릭터 baseHP
        TBaseMaxHP,         // 타겟의 캐릭터 baseHP
        ABasePowerTotal,    // 액터의 캐릭터 baseAtk + 액터가 장착 중인 무기의 baseAtk
        TBasePowerTotal,    // 타겟의 캐릭터 baseAtk + 타겟이 장착 중인 무기의 baseAtk
        AMaxHP,             // 레벨/스킬 등에 의한 증가치가 모두 반영된, 액터의 MaxHP
        TMaxHP,             // 레벨/스킬 등에 의한 증가치가 모두 반영된, 타겟의 MaxHP
        APowerTotal,        // 레벨/스킬 등에 의한 증가치가 모두 반영된, 액터의 Atk
        TPowerTotal,        // 레벨/스킬 등에 의한 증가치가 모두 반영된, 타겟의 Atk
        ABaseMovingSpd,     // 액터의 캐릭터 baseMovingSpd
        ABaseAtkDist,       // 액터가 장착 중인 무기의 baseAtkDist
    };

    /// <summary>
    /// 상태효과 옵션 데이터
    /// </summary>
    [System.Serializable]
    public struct AffectOption
    {
        public int index;
        public StatType affectName;
        public BuffType buffType;
    }
    
    /// <summary>
    /// 상태효과 테이블 데이터
    /// </summary>
    [System.Serializable]
    public struct AffectData
    {
        public int index;
        public StatType affectName;

        public string targetType;
        public int castRange;
        public byte overlap;
        public byte restore;

        public AffectValRefType valueRef;

        public float baseValue;        
        public float levelValue;

        public float baseDuration;
        public float levelDuration;

        public int tick;

        public string iconFile;
        public int castSound;
        public int castEffect;
        public int dotEffect;
    }

    /// <summary>
    /// 상태효과 시전 데이터
    /// </summary>
    public struct AffCastData
    {
        public int level;               // 시전레벨
        public float conditionProb;     // 발동확률

        public Vector3 centerPos;
        
        public AffCastData(float prob)
        {
            level = 1;
            conditionProb = prob;

            centerPos = Vector3.zero;
        }
    }
}