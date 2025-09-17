using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class QuestData
{
    public bool mIsRewarded;
    public int mRewardIndex;
    public int mRewardCount;
    public ConditionData[] mConditionDatas;
}

// 퀘스트(미션, 업적 등등) 클래스
public class Quest 
{
    protected List<Condition> mConditions;
    protected QuestData mData;

    public void Initialize(QuestData data, List<Condition> conditions)
    {
        mConditions = conditions;
        mData = data;
    }

    public int GetState()
    {
        if (mData.mIsRewarded)
            return 2;

        for(int i = 0; i < mConditions.Count; ++i)
        {
            if (!mConditions[i].IsComplete())
                return 0;
        }
        return 1;
    }

    public List<Condition> GetConditions()
    {
        return mConditions;
    }
}
