using GameLogic;
using GameLogic.Datas;
using GameLogic.Management;
using UnityEngine;

/// <summary>
/// [GridEntityPlacement]
/// - 그리드 상에서 엔티티(건물, 설치물 등)의 임시 좌표/회전값 관리
/// - 셀 이동, 회전, 설치/배치 확정 등 배치 로직 담당 컴포넌트
/// </summary>
public class GridEntityPlacement : MonoBehaviour
{
    protected GridEntity mGridEntity;

    // 현재 임시 좌표 및 회전값 (드래그/미리보기 등 이동 시 사용)
    protected byte mTempCellX = 0;
    protected byte mTempCellY = 0;
    protected byte mTempRotate = 0;

    /// <summary>
    /// 초기화: 엔티티 본체 연결 + 인디케이터 스프라이트 로드
    /// </summary>
    public void OnInit(GridEntity gridEntity)
    {
        mGridEntity = gridEntity;
    }

    /// <summary>
    /// 데이터로부터 임시 배치 정보 세팅(드래그·편집 진입시 사용)
    /// </summary>
    public void SetPlacementData(PlaceableData data)
    {
        mTempCellX = data.cellX;
        mTempCellY = data.cellY;
        mTempRotate = data.rotate;
        SnapToCellCenter(data.cellX, data.cellY);
        ApplyRotation(data.rotate);
    }

    /// <summary>
    /// 실제 위치를 해당 셀 중심으로 이동
    /// </summary>
    public void SnapToCellCenter(int cellX, int cellY)
    {
        transform.position = GridPlacementManager.Instance.GetCellCenter(cellX, cellY);
    }

    /// <summary>
    /// 데이터에서 임시값 복사(임시 이동/회전값 초기화용)
    /// </summary>
    public void CopyTempValuesFromData(PlaceableData data)
    {
        mTempCellX = data.cellX;
        mTempCellY = data.cellY;
        mTempRotate = data.rotate;
    }

    /// <summary>
    /// 임시값 리셋(초기화)
    /// </summary>
    public void ResetTempValues()
    {
        mTempCellX = mTempCellY = mTempRotate = 0;
    }

    /// <summary>
    /// 그리드 셀에 설치 여부 기록(설치 완료 시)
    /// </summary>
    public void SetGridInstallation(int cellx, int celly)
    {
        GridPlacementManager.Instance.SetGridInstallation(cellx, celly, true);
    }

    /// <summary>
    /// 임시 이동(마우스/터치 좌표로 이동 미리보기)
    /// </summary>
    public void PreviewTempMove()
    {
        GridPlacementManager.Instance.CalculateMouseCell(mTempCellX, mTempCellY, ApplyTempMove);
    }

    /// <summary>
    /// 임시 이동 적용(실제 위치/좌표 갱신)
    /// </summary>
    public void ApplyTempMove(Vector3 position, Vector2Int cell)
    {
        mTempCellX = (byte)cell.x;
        mTempCellY = (byte)cell.y;
        transform.position = position + Vector3.back;

        mGridEntity?.mVisual?.UpdateVisualIndicator(mTempCellX, mTempCellY);


    }

    /// <summary>
    /// 임시 회전값 적용(좌우 반전)
    /// </summary>
    public void PreviewTempRotate()
    {
        mTempRotate ^= 1;
        ApplyRotation(mTempRotate);
    }

    /// <summary>
    /// 회전값에 따라 실제 오브젝트 스케일 적용(0=정상, 1=좌우반전)
    /// </summary>
    public void ApplyRotation(byte rotate)
    {
        transform.localScale = (rotate == 0) ? Vector3.one : new Vector3(-1, 1, 1);
    }

    /// <summary>
    /// 설치 확정(배치 완료) - 데이터 반환(WorkPlaceData 기준)
    /// </summary>
    public virtual WorkPlaceData OnBuildPlaced(int tableID)
    {
        return CachingManager.Instance.WorkBuildPlace(tableID, mTempRotate, mTempCellX, mTempCellY);
    }

    /// <summary>
    /// 위치 이동 확정(설치물 이동 완료)
    /// </summary>
    public void ConfirmMove(PlaceableData data)
    {
        CachingManager.Instance.MovePlace(data.uid, mTempRotate, mTempCellX, mTempCellY);
        SnapToCellCenter(data.cellX, data.cellY);
        ResetTempValues();
    }
}
