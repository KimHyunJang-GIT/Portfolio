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
/// [UIPlantInfo] : 식물 정보 팝업 UI
/// - 식물 이름과 성장(남은) 시간을 표시
/// </summary>
public class UIPlantInfo : UIBase
{
    public static UIPlantInfo Instance; // 현재 팝업 인스턴스 (싱글턴처럼 사용)

    /// <summary>
    /// 식물 정보 팝업 생성 및 초기화
    /// </summary>
    /// <param name="tableId">식물 테이블 ID</param>
    /// <param name="screenPosition">UI 위치 (화면 좌표)</param>
    /// <returns>생성된 인스턴스</returns>
    public static UIPlantInfo Show(int tableId, Vector3 screenPosition)
    {
        Instance = UIManager.Instance.OpenModalWindow<UIPlantInfo>("UI/PlantInfo", SortingLayerType.Popup);

        if (Instance != null)
            Instance.Initialize(tableId, screenPosition);

        return Instance;
    }

    [Header("UI Reference")]
    [SerializeField] private Text mTimeText;  // 남은 시간 텍스트
    [SerializeField] private Text mNameText;  // 식물 이름 텍스트

    private WorkTable? workTable;             // 해당 식물의 데이터 테이블

    /// <summary>
    /// 리스너 등록: 외부 이벤트로 이 UI를 닫을 수 있도록 설정
    /// </summary>
    private void Awake()
    {
        UIManager.Instance.GetOrAddEvent<UIPlantInfoCloseMessage>()?.AddListener(Close);
    }

    /// <summary>
    /// 식물 정보 초기화 및 위치 설정
    /// </summary>
    private void Initialize(int tableId, Vector3 screenPosition)
    {
        transform.position = screenPosition;

        // 테이블에서 식물 정보 로드
        workTable = TableManager.Instance.FindNullableData<WorkTable>(tableId);

        if (!workTable.HasValue)
        {
            Close(); // 정보가 없으면 팝업 닫기
            return;
        }

        UpdateUI();
    }

    /// <summary>
    /// UI 텍스트 갱신 (이름, 시간)
    /// </summary>
    private void UpdateUI()
    {
        mNameText.SetText(workTable.Value.name); // 식물 이름
        mTimeText.SetText(TextUtils.FormatTime((int)workTable.Value.expire)); // 성장 완료까지 남은 시간
    }

    /// <summary>
    /// 리스너 해제: UI 파괴 시 이벤트 연결 해제
    /// </summary>
    private void OnDestroy()
    {
        UIManager.Instance.GetOrAddEvent<UIPlantInfoCloseMessage>()?.RemoveListener(Close);
    }
}
