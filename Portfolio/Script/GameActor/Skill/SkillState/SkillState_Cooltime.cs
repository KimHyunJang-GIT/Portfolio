using UnityEngine;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 스킬 쿨타임 상태
/// </summary>
public class SkillState_Cooltime : SkillState
{
    public override SkillStateType GetStateType()
    {
        return SkillStateType.Cooltime;
    }

    public float CoolTime { get; protected set; } = 0f;		// 쿨타임
	public float EndCoolTime { get; protected set; } = 0f;    // 쿨타임종료

    public float RemainCoolTime
    {
        get { return EndCoolTime - Time.time; }
    }
    float mCooltime = 0f;


    /// <summary>
    /// 클래스 생성자
    /// </summary>
    /// <param name="skill"></param>
    public SkillState_Cooltime(ActiveSkill skill) : base (skill)
	{
        // 기본 쿨타임 설정
        mCooltime = 1f;
    }

    public override bool OnEnter()
    {
        if (!base.OnEnter())
        {
            return false;
        }
        EndCoolTime = mCooltime + Time.time;
        return true;
    }


    /// <summary>
    /// 스킬 상태 취소
    /// </summary>
    /// <returns></returns>
    public override bool OnCancel()
	{
		if (!base.OnCancel ()) 
		{
			return false;
		}

        mSkill.ChangeState(SkillStateType.Idle);
        return true;
	}


    /// <summary>
    /// 스킬 상태 업데이트
    /// </summary>
    /// <returns></returns>
    public override bool Update()
	{
        if (base.Update() == false)
        {
            return false;
        }
		
		if (EndCoolTime <= Time.time) 
		{
			mSkill.ChangeState(SkillStateType.Idle);
		}
		return true;
	}



    /// <summary>
    /// 스킬 전환 가능한 타입 검사
    /// 스킬상태 블록킹 처리
    /// </summary>
    /// <param name="state"></param>
    /// <returns></returns>
    public override bool CanCancel()
	{
		if (base.CanCancel() == false)
		{
			return false;
		}
		return (EndCoolTime > Time.time) ? false : true;
	}


}