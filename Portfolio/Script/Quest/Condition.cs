using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class ConditionData
{
    public ConditionType type;
    public long mProgress;
    public long mRequired;
    public int mRequirement;
}

// 기본 조건 클래스
public abstract class Condition
{
    protected ConditionData mData;

    public virtual void Initialize(ConditionData data)
    {
        mData = data;
    }

    public abstract void Update(int requirement, long count);
    public bool IsComplete()
    {
        return mData.mProgress >= mData.mRequired;
    }

    public long GetProgressCount()
    {
        return mData.mProgress >= mData.mRequired ? mData.mRequired : mData.mProgress;
    }

}

// 더해지는 타입의 조건들
public class AddCondition : Condition
{
    public override void Update(int requirement, long count)
    {
        if (mData.mRequirement != 0 && mData.mRequirement != requirement)
            return;

        mData.mProgress += count;
    }
}

// 비교 하는 타입의 조건들
public class CompareCondition : Condition
{
    public override void Initialize(ConditionData data)
    {
        base.Initialize(data);
        mData.mProgress = FindProgressValue();
    }

    public override void Update(int requirement, long count)
    {
        if (mData.mRequirement != 0 && mData.mRequirement != requirement)
            return;

        // requirement 조건을 찾아 찾기 
        mData.mProgress = FindProgressValue();
    }

    /// <summary>
    /// 조건값으로 (건물의 레벨, 계정 레벨등 값 찾아서 업데이트)
    /// </summary>
    /// <returns></returns>
    public virtual long FindProgressValue()
    {
        return 0;
    }
}
