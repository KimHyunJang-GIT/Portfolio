using System;

using UnityEngine;

public class UIDisplayDataBase { }
public class UICreateData
{
    public Type mType;
    public UILayerType mLayer;
    public bool mIsResourceFolder;
}

public class UIInfoData
{
    public UIInfoData(Type type, UILayerType layer, bool isResourceFolder, UIDisplayDataBase uIDisplayDataBase)
    {
        mDisplayData = uIDisplayDataBase;

        mCreateData = new UICreateData();
        mCreateData.mType = type;
        mCreateData.mLayer = layer;
        mCreateData.mIsResourceFolder = isResourceFolder;
    }

    public UICreateData mCreateData;
    public UIDisplayDataBase mDisplayData;
}

public class UIBase : MonoBehaviour
{
    protected UIInfoData mData;
    public virtual void SetInfoData(UIInfoData data)
    {
        mData = data;
    }

    public virtual UIInfoData GetInfoData()
    {
        return mData;
    }

    public virtual void OnClose()
    {
        gameObject.SetActive(false);
        UIManager.Instance.GetEvent<UICloseEvent>()?.Invoke(this);
    }

}
