using GameCore.Utils;
using GameLogic.Datas;
using GameLogic.Extension;
using GameLogic.Management;
using GameLogic.Message;
using GameLogic.Types;
using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 농장 정보 UI를 관리하는 클래스 (팝업 형태)
/// </summary>
public class UIFarmInfo : UIBase
{
    // 싱글턴 인스턴스 (팝업이 중복 생성되지 않게 관리)
    public static UIFarmInfo mFarmInfo;

    /// <summary>
    /// UIFarmInfo UI를 생성하고, 데이터 적용
    /// </summary>
    /// <param name="transform">UI를 붙일 위치(월드 오브젝트 Transform)</param>
    /// <param name="data">작업장 정보 데이터</param>
    /// <returns>생성된 UIFarmInfo 인스턴스</returns>
    public static UIFarmInfo Create(Farm farm)
    {
        if (farm == null)
            return null;

        mFarmInfo = UIManager.Instance.OpenModalWindow<UIFarmInfo>("UI/FarmInfo", SortingLayerType.Attachment);

        // 데이터 갱신 및 위치 적용
        if (mFarmInfo != null)
        {
            mFarmInfo.SetDataInfo(farm);
        }

        return mFarmInfo;
    }

    // 진행도 이미지(프로그레스 바)
    [SerializeField]
    private Image mProgress;
    // 남은 시간 표시 텍스트
    [SerializeField]
    private Text mTime;
    // 농장 이름 등 표시용 텍스트
    [SerializeField]
    private Text mName;

    private Farm mFarm;
    // UI가 따라붙을 대상(월드 오브젝트의 Transform)
    private Transform mAttach;
    // 현재 표시 중인 작업장 데이터
    private WorkPlaceData mWorkPlaceData;
    // 작업장 테이블 정보(Nullable)
    private WorkTable? mWorkTable;

    /// <summary>
    /// UI 초기화: 닫기 이벤트 리스너 등록
    /// </summary>
    private void Awake()
    {
        UIManager.Instance.GetOrAddEvent<UIFarmInfoCloseMessage>()?.AddListener(Close);
    }

    /// <summary>
    /// UI에 데이터 적용 (월드 오브젝트 위치, 테이블 정보 등)
    /// </summary>
    public void SetDataInfo(Farm farm)
    {
        if (farm == null || farm.GetData() == null)
            Close(); // 데이터 없으면 UI 닫기
        if (farm.GetData() is WorkPlaceData workData)
        {
            mFarm = farm;
            mWorkPlaceData = workData;
            mAttach = farm.transform;
            mWorkTable = TableManager.Instance.FindNullableData<WorkTable>(mWorkPlaceData.workingTid);
            if (!mWorkTable.HasValue)
                Close(); // 데이터 없으면 UI 닫기
            else
                SettingUI(); // UI 갱신
        }
        else
            Close();
    }

    /// <summary>
    /// 실제 UI 갱신(이름 등)
    /// </summary>
    private void SettingUI()
    {
        mName.SetText(mWorkTable.Value.name); // 이름 표시
        AttachMove(); // UI 위치를 월드 오브젝트에 맞게 이동
        SetTimeProgress(); // 시간 표시 
    }

    public void ImmediatelyClick()
    {
        mFarm.CompleteGrowthInstantly();
        Close();
    }

    /// <summary>
    /// 매 프레임마다 UI 갱신 (시간, 진행도 등)
    /// </summary>
    void Update()
    {
        // 남은 시간 계산: 시작시간 + 만료시간 - 현재 UTC
        long remain = mWorkPlaceData.start + mWorkTable.Value.expire - DateTime.UtcNow.GetElapsedSecondsSinceEpoch();
        if (remain > 0)
        {
            // 진행도 채우기 (0~1 사이)
            mProgress.FillAmount((mWorkTable.Value.expire - remain) / (float)mWorkTable.Value.expire);
            // 남은 시간을 포맷해서 이름칸에 표시 (필요시 mTime에 표시해도 됨)
            mTime.SetText(TextUtils.FormatTime((int)remain));

            AttachMove();
        }
        else
            Close(); // 시간 끝나면 UI 닫기
    }

    private void SetTimeProgress()
    {
        // 남은 시간 계산: 시작시간 + 만료시간 - 현재 UTC
        long remain = mWorkPlaceData.start + mWorkTable.Value.expire - DateTime.UtcNow.GetElapsedSecondsSinceEpoch();
        // 진행도 채우기 (0~1 사이)
        mProgress.FillAmount((mWorkTable.Value.expire - remain) / (float)mWorkTable.Value.expire);
        mTime.SetText(TextUtils.FormatTime((int)remain));
    }

    /// <summary>
    /// UI 위치를 월드 오브젝트(농장 등) 위치에 맞춰 이동
    /// </summary>
    private void AttachMove()
    {
        Camera mainCamera = CameraManager.Instance.GetMainCamera();
        if (mainCamera != null)
        {
            // 월드 -> 스크린 좌표 변환
            Vector3 pos = mainCamera.WorldToScreenPoint(mAttach.position);
            pos.z = 0;
            transform.position = pos; // UI 위치 적용
        }
    }

    /// <summary>
    /// UI가 파괴될 때 닫기 이벤트 리스너 해제
    /// </summary>
    private void OnDestroy()
    {
        UIManager.Instance.GetOrAddEvent<UIFarmInfoCloseMessage>()?.RemoveListener(Close);
    }
}