using GameLogic;
using GameLogic.Datas;
using GameLogic.Define;
using GameLogic.Extension;
using GameLogic.Management;
using System;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// [Farm] - 그리드 위에 올라가는 농장(설치물) 오브젝트
/// - 성장, 수확, 심기, 상태 갱신 등 Farm 고유 로직 관리
/// - 그리드 배치/비주얼/상호작용은 별도 컴포넌트에 위임
/// </summary>
public class Farm : GridEntity
{
    // 현재 성장/작업 정보 (작업 없을 시 null)
    private WorkTable? mWorkTable;

    // ==================== [팩토리/생성 관련] ====================
    /// <summary>
    /// 농장(팜) 생성: 프리팹 불러오고, 데이터 세팅
    /// </summary>
    public static void CreateFarm(WorkPlaceData data)
    {
        var prefab = ResourcesManager.Load<GameObject>("Placeable/Farm");
        if (prefab != null)
        {
            var farm = prefab.CreateAfterGetComponent<Farm>();
            farm?.SetFarmData(data);
        }
    }

    /// <summary>
    /// 임시 배치(프리뷰용 팜 생성): 미리보기, 드래그 등
    /// </summary>
    public static void CreateTempFarm(int tableId, int cellX, int cellY)
    {
        var prefab = ResourcesManager.Load<GameObject>("Placeable/Farm");
        if (prefab != null)
        {
            var farm = prefab.CreateAfterGetComponent<Farm>();
            if (farm != null)
            {
                var data = new WorkPlaceData { tid = tableId };
                farm.SetupTempPlacement(data, cellX, cellY);
            }
        }
    }

    // ==================== [데이터 세팅/설치/배치] ====================

    public override void SetData(PlaceableData newData)
    {
        base.SetData(newData);
        if(mEntityData is WorkPlaceData farmData && farmData.workingTid > 0)
            mWorkTable = TableManager.Instance.FindNullableData<WorkTable>(farmData.workingTid);
    }

    protected override void GetOrAddComponents()
    {
        mVisual = transform.GetOrAddComponent<FarmVisual>();
        mPlacement = transform.GetOrAddComponent<GridEntityPlacement>();
        mInteraction = transform.GetOrAddComponent<FarmInteraction>();
    }

    /// <summary>
    /// 설치(배치) 완료 시 실제 데이터 반환 (캐싱/테이블 갱신)
    /// </summary>
    public override void OnBuildPlaced()
    {
        base.OnBuildPlaced();
        RefreshFarmStateVisual();
    }

    /// <summary>
    /// 실제 팜 설치(설정/상태 세팅/시각화)
    /// </summary>
    public void SetFarmData(WorkPlaceData data)
    {
        SetData(data);
        if (mVisual is FarmVisual farmVisual)
        {
            farmVisual.LoadIndicatorSprites();
            mPlacement.SetGridInstallation(mEntityData.cellX, mEntityData.cellY);
            mPlacement.SnapToCellCenter(mEntityData.cellX, mEntityData.cellY);
            mPlacement.ApplyRotation(mEntityData.rotate);
            mVisual.UpdateSortingOrder(false);
            RefreshFarmStateVisual();
            OnSelectionChanged();
        }
    }

    /// <summary>
    /// 임시 건설 상태로 배치(설치 프리뷰, 임시 위치 등)
    /// </summary>
    public void SetupTempPlacement(WorkPlaceData data, int cellX, int cellY)
    {
        SetData(data);
        mVisual.LoadIndicatorSprites();
        mPlacement.ApplyTempMove(GridPlacementManager.Instance.GetCellCenter(cellX, cellY), new Vector2Int(cellX, cellY));
        GridPlacementManager.Instance.SetGridEntity(this);
    }

    // ==================== [상태 판별/작업 로직] ====================

    /// <summary>현재 작업 테이블 반환</summary>
    public WorkTable? GetWorkTable() => mWorkTable;

    /// <summary>특정 State인지 판별</summary>
    public bool IsState(GridEntityState state) => (GridEntityState)mEntityData.state == state;

    /// <summary>Idle + 현재 심을 작물 있음</summary>
    public bool IsIdleAndPlantable() =>
        IsState(GridEntityState.Idle) && GridPlacementManager.Instance.mPlantingTable > 0;

    /// <summary>Idle + 자신이 선택됨</summary>
    public bool IsIdleAndSelfSelected() =>
        IsState(GridEntityState.Idle) && GridPlacementManager.Instance.SelectedGameobject() == this.gameObject;

    /// <summary>Harvest 가능 + 자신 선택됨</summary>
    public bool IsCanHarvestAndSelfSelected() =>
        CanHarvest() && GridPlacementManager.Instance.SelectedGameobject() == this.gameObject;

    /// <summary>아직 작업(성장/생산) 진행 중인지</summary>
    public bool IsWorkOngoing() =>
        mWorkTable.HasValue && mWorkTable.Value.expire + mEntityData.start > DateTime.UtcNow.GetElapsedSecondsSinceEpoch();

    /// <summary>Harvest 가능한 상태인지</summary>
    public bool CanHarvest() =>
        mWorkTable.HasValue && IsState(GridEntityState.Working) && !IsWorkOngoing();

    /// <summary>즉시 성장 완료</summary>
    public void CompleteGrowthInstantly()
    {
        if (CachingManager.Instance.CompleteWorkInstantly(mEntityData.uid))
        {
            RefreshFarmStateVisual();
        }
    }

    /// <summary>
    /// 수확 시도 (성공시 true)
    /// </summary>
    public bool TryHarvest()
    {
        if (mWorkTable.HasValue && CachingManager.Instance.WorkCompleted(mEntityData.uid))
        {
            UIHarvestItem.Show(mWorkTable.Value.index, transform.position);
            RefreshFarmStateVisual();
            mWorkTable = null;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 성장/작업 시작 시도 (Planting 테이블 기준)
    /// </summary>
    public void TryStartWork()
    {
        var tableId = GridPlacementManager.Instance.mPlantingTable;
        if (tableId > 0)
        {
            mWorkTable = TableManager.Instance.FindNullableData<WorkTable>(tableId);
            if (mWorkTable.HasValue && CachingManager.Instance.Working(mEntityData.uid, tableId))
                RefreshFarmStateVisual();
        }
    }

    // ==================== [상태/비주얼 연동] ====================

    /// <summary>
    /// 팜 상태 변화에 따른 비주얼 갱신 요청
    /// </summary>
    public void RefreshFarmStateVisual()
    {
        if (mVisual is FarmVisual farmVisual)
            farmVisual.RefreshFarmStateVisual();
    }

    // ----------------------- (필요시 추가: 파생 FarmInteraction 등에서 override/확장) ----------------------
}
