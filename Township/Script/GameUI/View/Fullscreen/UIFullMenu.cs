using GameLogic.Datas;
using GameLogic.Define;
using GameLogic.Extension;
using GameLogic.Management;
using GameLogic.Message;
using GameLogic.Types;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class UIFullMenu : UIBase
{
    protected static UIFullMenu Instance; // 싱글턴 인스턴스
    public static RectTransform GetInvenRect()
    {
        if (Instance != null && Instance.mInvenRectTransform != null)
            return Instance.mInvenRectTransform;

        return null;
    }

    [SerializeField]
    private GameObject[] mGroups;
    [SerializeField]
    private UIPlantDragObject[] mPlantDragObjects;
    [SerializeField]
    private UIHarvestDragObject mHarvestDragObject;
    [SerializeField]
    private Button mBuildStartBuuton;
    [SerializeField]
    private Button mOnEditEndBuuton;
    [SerializeField]
    public RectTransform mInvenRectTransform;
    private void Awake()
    {
        Instance = this;
        GridPlacementManager.Instance.GetOrAddEvent<GridPlacementStageChageMessage>()?.AddListener(ChangeMenu);
        UIManager.Instance.GetOrAddEvent<UIBuildStartButtonMessage>()?.AddListener(SetBuildStartButtonActive);
    }

    public override void SetInfo(UICreateData data)
    {
        ChangeMenu();

        mHarvestDragObject?.SetData(transform);
        for (int i = 0; i < mPlantDragObjects.Length; ++i)
            mPlantDragObjects[i]?.SetData(i + 1, transform);

        base.SetInfo(data);
    }

    private void ChangeMenu()
    {
        switch(GridPlacementManager.Instance.mState)
        {
            case GridPlacementState.Default:
                mGroups.SetOnlyOneActive(0);
                // UI 모습 변경
                break;
            case GridPlacementState.Build:
                mGroups.SetOnlyOneActive(1);
                // UI 모습 변경
                break;
            case GridPlacementState.Edit:
                mGroups.SetOnlyOneActive(2);
                // UI 모습 변경
                break;
            case GridPlacementState.Planting:
                mGroups.SetOnlyOneActive(3);
                // UI 모습 변경
                break;
            case GridPlacementState.Harvest:
                mGroups.SetOnlyOneActive(4);
                // UI 모습 변경
                break;
        }
    }
    
    public void OnBuildModeClick()
    {
        GridPlacementManager.Instance.ChangeState(GridPlacementState.Build);
        Farm.CreateTempFarm(1, 5, 5);
    }

    public void OnInventoryClick()
    {
        UIManager.Instance.OpenModalWindow<UIFullInventory>("UI/Inventory", SortingLayerType.Interface);
    }

    public void OnBuildCancelClick()
    {
        GridPlacementManager.Instance.mSelect?.DestroyEntity();
        GridPlacementManager.Instance.ChangeState(GridPlacementState.Default);
    }

    public void OnRotateClick()
    {
        GridPlacementManager.Instance.mSelect?.PreviewTempRotate();
    }

    public void OnBuildStartClick()
    {
        GridPlacementManager.Instance.mSelect?.OnBuildPlaced();
        GridPlacementManager.Instance.ChangeState(GridPlacementState.Default);
    }

    public void OnEditCancelClick()
    {
        GridPlacementManager.Instance.mSelect?.CancelMove();
        GridPlacementManager.Instance.ChangeState(GridPlacementState.Default);
    }

    public void OnEditEndClick()
    {
        GridPlacementManager.Instance.SelectBuildingToMoveComplete();
        GridPlacementManager.Instance.ChangeState(GridPlacementState.Default);
    }

    private void SetBuildStartButtonActive(bool active)
    {
        if (mBuildStartBuuton != null)
            mBuildStartBuuton.interactable = active;
        if (mOnEditEndBuuton != null)
            mOnEditEndBuuton.interactable = active;
    }

    private void OnDestroy()
    {
        GridPlacementManager.Instance.GetOrAddEvent<GridPlacementStageChageMessage>()?.RemoveListener(ChangeMenu);
        UIManager.Instance.GetOrAddEvent<UIBuildStartButtonMessage>()?.RemoveListener(SetBuildStartButtonActive);
    }

}
