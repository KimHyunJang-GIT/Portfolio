using Portfolio.Pattern;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class QuestManager : Singleton<QuestManager>
{
    private Dictionary<QuestType, List<Quest>> mDicQuests;
    private Dictionary<ConditionType, List<Condition>> mDicConditions;

    public QuestManager()
    {
        mDicQuests = new Dictionary<QuestType, List<Quest>>();
        mDicConditions = new Dictionary<ConditionType, List<Condition>>();
    }

    // 퀘스트 생성
    public void CreateQuest(QuestType type, QuestData[] datas)
    {
        if(datas != null && datas.Length > 0)
        {
            for(int i = 0; i < datas.Length; i++)
            {
                Quest quest = new Quest();
                quest.Initialize(datas[i], CreateCondtions(datas[i].mConditionDatas));

                if (!mDicQuests.ContainsKey(type))
                    mDicQuests.Add(type, new List<Quest>());

                mDicQuests[type].Add(quest);
            }
        }
    }

    // 퀘스트에 있는 컨디션들 생성
    public List<Condition> CreateCondtions(ConditionData[] datas)
    {
        List<Condition> conditions = new List<Condition>();

        if (datas != null && datas.Length > 0)
        {
            for (int i = 0; i < datas.Length; ++i)
            {
                conditions.Add(CreateCondition(datas[i]));
            }
        }

        return conditions;
    }

    // 컨디션 생성
    public Condition CreateCondition(ConditionData data)
    {
        Condition condition;
        switch (data.type)
        {
            case ConditionType.CompareLevel:
                condition = new CompareCondition();
                break;
            default:
                condition = new AddCondition();
                break;
        }

        condition.Initialize(data);
        if (!mDicConditions.ContainsKey(data.type))
            mDicConditions.Add(data.type, new List<Condition>());

        mDicConditions[data.type].Add(condition);

        return condition;
    }

    // 타입에 맞는 퀘스트들 가져오기
    public List<Quest> GetQuests(QuestType questType)
    {
        if(mDicQuests.ContainsKey(questType))
            return mDicQuests[questType];

        return default;
    }

    // 컨디션 조건들 업데이트
    public void UpdateCondition(ConditionType conditionType, int requirement, long count)
    {
        if(mDicConditions.ContainsKey(conditionType))
            mDicConditions[conditionType].ForEach(x => x.Update(requirement, count));
    }
}
