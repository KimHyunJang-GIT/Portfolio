using GameLogic;
using GameLogic.Datas;
using GameLogic.Define;
using GameLogic.Extension;
using GameLogic.Management;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// [GridEntity] : 그리드 위에 설치 가능한 모든 엔티티(건물/식물 등)의 공통 베이스 클래스.
/// - 역할별 컴포넌트(비주얼/배치/상호작용)로 분업화
/// - 데이터 세팅, 이동/회전/선택 등 주요 인터페이스 제공
/// </summary>
public class GridEntity : MonoBehaviour
{
    #region === [필드/프로퍼티] ===

    protected PlaceableData mEntityData;                   // 엔티티 설치 정보
    protected PlaceablesTable? mEntityTable;               // 엔티티 테이블 정보

    // 역할별 컴포넌트 참조 (필수)
    [HideInInspector] public GridEntityVisual mVisual;
    [HideInInspector] public GridEntityPlacement mPlacement;
    [HideInInspector] public GridEntityInteraction mInteraction;

    #endregion

    #region === [데이터 적용 및 연동] ===

    /// <summary>
    /// 엔티티 데이터 적용 (모든 역할별 컴포넌트에 데이터 전달)
    /// </summary>
    public virtual void SetData(PlaceableData newData)
    {
        mEntityData = newData;
        mEntityTable = TableManager.Instance.FindNullableData<PlaceablesTable>(newData.tid);
        GetOrAddComponents();

        if (mPlacement != null)
            mPlacement.OnInit(this);

        if (mVisual != null)
            mVisual.OnInit(this);

        if(mInteraction != null)
            mInteraction.OnInit(this);
    }

    protected virtual void GetOrAddComponents()
    {
        mVisual = transform.GetOrAddComponent<GridEntityVisual>();
        mPlacement = transform.GetOrAddComponent<GridEntityPlacement>();
        mInteraction = transform.GetOrAddComponent<GridEntityInteraction>();
    }

    /// <summary>
    /// 엔티티 데이터 반환
    /// </summary>
    public PlaceableData GetData() => mEntityData;

    /// <summary>
    /// 엔티티 테이블 반환
    /// </summary>
    public PlaceablesTable? GetTable() => mEntityTable;

    #endregion

    #region === [임시 상태/좌표/이동 처리] ===

    /// <summary>
    /// 현재 데이터 기준으로 임시 위치/회전값 복사
    /// </summary>
    public void CopyTempValuesFromData()
    {
        mPlacement?.SetPlacementData(mEntityData);
    }

    /// <summary>
    /// 마우스/터치 위치에 임시 배치 미리보기
    /// </summary>
    public void PreviewTempMove()
    {
        mPlacement?.PreviewTempMove();
    }

    /// <summary>
    /// 실제 이동 확정 (서버/캐싱 반영)
    /// </summary>
    public void ConfirmMove()
    {
        mPlacement?.ConfirmMove(GetData());
    }

    /// <summary>
    /// 임시 회전값 적용
    /// </summary>
    public void PreviewTempRotate()
    {
        mPlacement?.PreviewTempRotate();
    }

    /// <summary>
    /// 임시 좌표/회전값 초기화
    /// </summary>
    public void ResetTempValues()
    {
        mPlacement?.ResetTempValues();
    }

    /// <summary>
    /// 설치(배치) 완료 시 실제 데이터 반환 (캐싱/테이블 갱신)
    /// </summary>
    public virtual void OnBuildPlaced()
    {
        mEntityData = OnBuildPlacement();
        mEntityTable = TableManager.Instance.FindNullableData<PlaceablesTable>(mEntityData.tid);
        ResetTempValues();
    }

    /// <summary>
    /// 실제 배치(서버 반영)
    /// </summary>
    public WorkPlaceData OnBuildPlacement()
    {
        if (mPlacement != null)
            return mPlacement.OnBuildPlaced(mEntityData.tid);
        return null;
    }

    /// <summary>
    /// 셀 중심 위치로 이동
    /// </summary>
    public void SnapToCellCenter()
    {
        if (mPlacement != null && mEntityData != null)
            mPlacement.SnapToCellCenter(mEntityData.cellX, mEntityData.cellY);
    }

    /// <summary>
    /// 에디터 모드일때 선택 되었을때
    /// </summary>
    public void EditorModeSelect()
    {
        GridPlacementManager.Instance.SelectBuildingToMoveComplete();
        GridPlacementManager.Instance.SetGridEntity(this);
        GridPlacementManager.Instance.SetGridInstallation(mEntityData.cellX, mEntityData.cellY, false);
        CopyTempValuesFromData();
    }

    /// <summary>
    /// 임시 이동 취소 (원래 위치로 복구)
    /// </summary>
    public void CancelMove()
    {
        GridPlacementManager.Instance.SetGridInstallation(mEntityData.cellX, mEntityData.cellY, true);
        SnapToCellCenter();
        ResetTempValues();
    }

    #endregion

    #region === [상태/비주얼/선택] ===

    /// <summary>
    /// 선택 상태가 변경될 때 비주얼 업데이트
    /// </summary>
    public void OnSelectionChanged()
    {
        mVisual?.OnSelectionChanged();
    }

    /// <summary>
    /// 편집 모드 진입
    /// </summary>
    public virtual void SetEditMode()
    {
        GridPlacementManager.Instance.ChangeState(GridPlacementState.Edit);
        GridPlacementManager.Instance.SetGridEntity(this);
        GridPlacementManager.Instance.SetGridInstallation(mEntityData.cellX, mEntityData.cellY, false);
        CopyTempValuesFromData();
    }

    /// <summary>
    /// 설치(건설) 완료 처리 (서버/캐싱)
    /// </summary>
    public void OnBuildComplete()
    {
        if (mEntityData != null)
            CachingManager.Instance.BuildComplete(mEntityData.uid);
    }

    /// <summary>
    /// 현재 엔티티가 선택 상태인지 판별
    /// </summary>
    public bool IsSelected() => GridPlacementManager.Instance.GetGridEntity() == this;

    /// <summary>
    /// 오브젝트 삭제
    /// </summary>
    public void DestroyEntity()
    {
        Destroy(this.gameObject);
    }

    #endregion
}
