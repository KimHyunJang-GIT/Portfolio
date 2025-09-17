using GameLogic.Define;
using GameLogic.Management;
using GameLogic.Message;
using UnityEngine;

public class Field : MonoBehaviour
{
    public static Transform mTransform;
    private void Awake()
    {
        mTransform = this.transform;
    }

    protected void OnClick()
    {
        var manager = GridPlacementManager.Instance;
        switch (manager.mState)
        {
            case GridPlacementState.Build:
            case GridPlacementState.Edit:
                manager.SelectBuildingToMove();
                break;
            default:
                UIManager.Instance.GetOrAddEvent<UIFarmInfoCloseMessage>()?.Invoke();
                GridPlacementManager.Instance.ChangeState(GridPlacementState.Default);
                break;
                
        }
    }
}
