using GameLogic.Datas;
using GameLogic.Define;
using GameLogic.Extension;
using GameLogic.Management;
using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// FarmVisual : 농장(Farm) 엔티티의 시각화(스프라이트, 애니메이션 등) 전담 컴포넌트
/// - Farm의 상태 변화에 따른 비주얼 갱신/타이머 코루틴 등
/// - GridEntityVisual을 상속, Farm만의 연출 확장
/// </summary>
public class FarmVisual : GridEntityVisual
{
    /// <summary>
    /// Farm의 상태에 따라 스프라이트/애니메이션 등 시각 효과 갱신
    /// </summary>
    public void RefreshFarmStateVisual()
    {
        var data = mGridEntity?.GetData();
        if (data == null) return;

        PlaceablesTable? table = mGridEntity.GetTable();

        switch ((GridEntityState)data.state)
        {
            case GridEntityState.UnderConstruction:
                SetFarmSprite(table?.buildImage);
                if (table.HasValue)
                {
                    StopCoroutine("ChangeToCompleteAfter");
                    if (table.Value.expire > 0)
                        StartCoroutine(ChangeToCompleteAfter(table.Value.expire));
                    else
                    {
                        OnBuildComplete();
                        // 완료된 후 즉시 시각 갱신 (중복 콜에 주의)
                        RefreshFarmStateVisual();
                    }
                }
                break;

            case GridEntityState.Idle:
                SetFarmSprite(table?.idleImage);
                break;

            case GridEntityState.Working:
                if (mGridEntity is Farm farm)
                {
                    WorkTable? workTable = farm.GetWorkTable();
                    if (workTable.HasValue)
                    {
                        long remain = workTable.Value.expire + data.start - DateTime.UtcNow.GetElapsedSecondsSinceEpoch();
                        StopCoroutine("ChangeToHarvestableAfter");
                        if (remain > 0)
                        {
                            SetFarmSprite(workTable.Value.workingImage);
                            StartCoroutine(ChangeToHarvestableAfter(remain));
                        }
                        else
                        {
                            SetFarmSprite(workTable.Value.completeImage);
                        }
                    }
                }
                break;
        }
    }

    /// <summary>
    /// 건설 → 완료 전환: 일정 시간 후 OnBuildComplete 호출 및 상태 갱신
    /// </summary>
    private IEnumerator ChangeToCompleteAfter(float remain)
    {
        yield return new WaitForSecondsRealtime(remain);
        OnBuildComplete();
        RefreshFarmStateVisual();
    }

    /// <summary>
    /// 성장중 → 수확 가능 전환: 일정 시간 후 완료 이미지 갱신
    /// </summary>
    private IEnumerator ChangeToHarvestableAfter(float remain)
    {
        yield return new WaitForSecondsRealtime(remain);
        if (mGridEntity is Farm farm)
        {
            var workTable = farm.GetWorkTable();
            if (workTable.HasValue)
                SetFarmSprite(workTable.Value.completeImage);
        }
    }

    /// <summary>
    /// OnBuildComplete 호출(실제 설치 완료/상태 갱신)
    /// </summary>
    private void OnBuildComplete()
    {
        mGridEntity?.OnBuildComplete();
    }
}
