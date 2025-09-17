using GameLogic.Datas;
using GameLogic.Define;
using GameLogic.Management;
using GameLogic.Message;
using UnityEngine;

/// <summary>
/// [GridEntityInteraction]
/// 엔티티 상호작용 담당 컴포넌트.
/// - 상태에 따라 클릭, 드래그, 롱프레스 등 인게임 입력을 처리
/// - UI 시스템이 아닌 직접 호출 방식(InputManager 등에서 호출)
/// </summary>
public class GridEntityInteraction : MonoBehaviour
{
    /// <summary>
    /// 상호작용을 담당할 실제 엔티티(소유자)
    /// </summary>
    protected GridEntity mGridEntity;

    /// <summary>
    /// 컴포넌트 연결(엔티티에서 호출)
    /// </summary>
    public void OnInit(GridEntity gridEntity)
    {
        mGridEntity = gridEntity;
    }

    /// <summary>
    /// 엔티티가 현재 선택된 상태인지 확인
    /// </summary>
    private bool IsSelected()
    {
        return mGridEntity != null && mGridEntity.IsSelected();
    }

    // === 입력(직접 호출용) ===
    /// <summary> 클릭 시 처리(외부 InputManager 등에서 호출) </summary>
    public void OnClick() => HandleClick();

    /// <summary> 드래그 시 처리(외부 InputManager 등에서 호출) </summary>
    public void OnDrag(Vector2 dragDelta) => HandleDrag(dragDelta);

    /// <summary> 드래그 오버(겹침) 처리(외부 InputManager 등에서 호출) </summary>
    public void OnDragOver(GameObject overObject) => HandleDragOver(overObject);

    /// <summary> 롱프레스 시작(외부 InputManager 등에서 호출) </summary>
    public void OnLongPressStart() => HandleLongPressStart();

    /// <summary> 롱프레스 해제(외부 InputManager 등에서 호출) </summary>
    public void OnLongPressEnd() => HandleLongPressEnd();

    // === 내부 로직 ===

    /// <summary>
    /// 전체 상태에 따라 클릭 처리
    /// </summary>
    private void HandleClick()
    {
        var manager = GridPlacementManager.Instance;
        switch (manager.mState)
        {
            case GridPlacementState.Build:
                if (!IsSelected())
                    manager.SelectBuildingToMove();
                break;

            case GridPlacementState.Edit:
                if (!IsSelected())
                    mGridEntity?.EditorModeSelect();
                break;

            default:
                HandleDefaultStateClick();
                break;
        }
    }

    /// <summary>
    /// 드래그 처리(실제 드래그 좌표는 사용하지 않음)
    /// </summary>
    private void HandleDrag(Vector2 dragDelta)
    {
        if (IsSelected())
            mGridEntity?.PreviewTempMove();
    }

    /// <summary>
    /// 드래그 오버(겹침) 처리(확장/오버라이드 가능)
    /// </summary>
    private void HandleDragOver(GameObject overObject)
    {
        OnHandleDragOver();
    }

    /// <summary>
    /// 롱프레스 시작
    /// </summary>
    private void HandleLongPressStart()
    {
        var manager = GridPlacementManager.Instance;
        switch (manager.mState)
        {
            case GridPlacementState.Default:
            case GridPlacementState.Planting:
            case GridPlacementState.Harvest:
                UILongPressArrowGauge.Create(mGridEntity);
                break;
        }
    }

    /// <summary>
    /// 롱프레스 해제
    /// </summary>
    private void HandleLongPressEnd()
    {
        var manager = GridPlacementManager.Instance;
        switch (manager.mState)
        {
            case GridPlacementState.Default:
            case GridPlacementState.Planting:
            case GridPlacementState.Harvest:
                UIManager.Instance.GetOrAddEvent<UILongPressArrowGaugeCloseMessage>()?.Invoke();
                break;
        }
    }

    // === 상태별 기본 동작(파생/오버라이드 확장용) ===

    /// <summary>
    /// 엔티티의 상태(Idle/공사중/작업중)에 따라 클릭 처리 분기
    /// </summary>
    protected virtual void HandleDefaultStateClick()
    {
        var entityData = mGridEntity?.GetData();
        if (entityData == null) return;

        switch ((GridEntityState)entityData.state)
        {
            case GridEntityState.Idle:
                OnIdleHandleClick();
                break;
            case GridEntityState.UnderConstruction:
                OnUnderConstructionHandleClick();
                break;
            case GridEntityState.Working:
                OnWorkingHandleClick();
                break;
        }
    }

    /// <summary>
    /// Idle 상태(설치 완료, 대기 중) 클릭 시 기본 동작
    /// </summary>
    protected virtual void OnIdleHandleClick()
    {
        GridPlacementManager.Instance.SetGridEntity(mGridEntity);
    }

    /// <summary>
    /// Working 상태(작업/성장 중) 클릭 시 동작 (파생 클래스에서 확장)
    /// </summary>
    protected virtual void OnWorkingHandleClick() { }

    /// <summary>
    /// UnderConstruction(공사중) 상태 클릭 시 동작 (기본: 상태 초기화)
    /// </summary>
    protected virtual void OnUnderConstructionHandleClick()
    {
        GridPlacementManager.Instance.ChangeState(GridPlacementState.Default);
    }

    /// <summary>
    /// 드래그 오버(겹침) 처리 (파생 클래스에서 오버라이드)
    /// </summary>
    protected virtual void OnHandleDragOver() { }
}
