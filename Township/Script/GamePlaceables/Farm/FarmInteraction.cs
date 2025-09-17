using GameLogic;
using GameLogic.Datas;
using GameLogic.Define;
using GameLogic.Management;
using System;
using UnityEngine;

/// <summary>
/// FarmInteraction : 농장(Farm) 엔티티의 고유 상호작용 담당 컴포넌트
/// - Farm의 입력/클릭/드래그/수확 등, 인터랙션 로직만 집중
/// - GridEntityInteraction을 상속, Farm에만 특화된 오버라이드/확장
/// </summary>
public class FarmInteraction : GridEntityInteraction
{
    /// <summary>
    /// Idle 상태에서 클릭: 모드를 Planting으로 전환 후, 기본 Idle 동작도 실행
    /// </summary>
    protected override void OnIdleHandleClick()
    {
        GridPlacementManager.Instance.ChangeState(GridPlacementState.Planting);
        base.OnIdleHandleClick();
    }

    /// <summary>
    /// Working 상태에서 클릭: 수확/정보 표시/상태 전환 등 Farm 특유의 동작 처리
    /// </summary>
    protected override void OnWorkingHandleClick()
    {
        if (mGridEntity is Farm farm)
        {
            var manager = GridPlacementManager.Instance;
            if (!farm.IsWorkOngoing())
            {
                if (farm.IsSelected())
                {
                    if (farm.TryHarvest())
                    {
                        farm.RefreshFarmStateVisual();
                        // (선택) 수확 이펙트 등 추가 가능
                    }
                    manager.ChangeState(GridPlacementState.Default);
                }
                else
                {
                    manager.ChangeState(GridPlacementState.Harvest);
                    manager.SetGridEntity(farm);
                }
            }
            else
            {
                UIFarmInfo.Create(farm); // (UI 시스템 연동 필요 시만)
                manager.ChangeState(GridPlacementState.Default);
            }
        }
    }

    /// <summary>
    /// 드래그 오버(겹침) 시 처리: 심기/수확 등 각 모드별 Farm만의 로직 수행
    /// </summary>
    protected override void OnHandleDragOver()
    {
        if (mGridEntity is Farm farm)
        {
            var manager = GridPlacementManager.Instance;
            switch (manager.mState)
            {
                case GridPlacementState.Default:
                    if (farm.IsIdleAndPlantable()) farm.TryStartWork();
                    if (farm.CanHarvest() && manager.mHarvest) farm.TryHarvest();
                    break;
                case GridPlacementState.Planting:
                    if (farm.IsIdleAndSelfSelected())
                    {
                        farm.TryStartWork();
                        manager.ChangeState(GridPlacementState.Default);
                    }
                    break;
                case GridPlacementState.Harvest:
                    if (farm.IsCanHarvestAndSelfSelected())
                    {
                        farm.TryHarvest();
                        manager.ChangeState(GridPlacementState.Default);
                    }
                    break;
            }
        }
    }
}
