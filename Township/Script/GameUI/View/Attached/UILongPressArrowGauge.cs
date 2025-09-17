using GameLogic.Datas;
using GameLogic.Extension;
using GameLogic.Management;
using GameLogic.Message;
using GameLogic.Types;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// [UILongPressArrowGauge]
/// - 롱프레스 진행 시 화살표 게이지가 점점 채워지다가
///   최대치 도달 시 자동으로 게임 상태(모드) 전환 및 자기 자신 UI 제거
/// </summary>
public class UILongPressArrowGauge : UIBase
{
    // 싱글턴 인스턴스 (동일 UI 중복 방지)
    public static UILongPressArrowGauge mLongPressArrowGauge;

    /// <summary>
    /// 롱프레스 화살표 게이지 UI 생성 (특정 농장 오브젝트에 붙음)
    /// </summary>
    /// <param name="gridEntity">대상 Farm 오브젝트</param>
    public static UILongPressArrowGauge Create(GridEntity gridEntity)
    {
        if (gridEntity == null)
            return null;

        mLongPressArrowGauge = UIManager.Instance.OpenModalWindow<UILongPressArrowGauge>("UI/LongPressArrowGauge", SortingLayerType.Attachment);

        if (mLongPressArrowGauge != null)
        {
            mLongPressArrowGauge.SetFarmTarget(gridEntity);
        }

        return mLongPressArrowGauge;
    }

    [Header("UI 참조")]
    [SerializeField] private Image mProgressBar;           // 채워지는 프로그레스 이미지

    [Header("진행 시간(초)")]
    [SerializeField] private float mMaxWaitTime = 0.5f;    // 롱프레스 최대 대기 시간

    private float mCurrentElapsed;         // 현재 경과 시간
    private GridEntity mGridEntity;              // 롱프레스 대상 Farm
    private Transform mAttachTarget;       // UI가 따라붙을 Transform(농장)

    /// <summary>
    /// UI 초기화 : 닫기 리스너 등록
    /// </summary>
    private void Awake()
    {
        UIManager.Instance.GetOrAddEvent<UILongPressArrowGaugeCloseMessage>()?.AddListener(Close);
    }

    /// <summary>
    /// UI에 대상 농장 및 위치 데이터 적용
    /// </summary>
    public void SetFarmTarget(GridEntity gridEntity)
    {
        if (gridEntity == null)
        {
            Close();
            return;
        }

        mGridEntity = gridEntity;
        mAttachTarget = gridEntity.transform;
        mCurrentElapsed = 0;
        mProgressBar.FillAmount(mCurrentElapsed);
        UpdatePositionToTarget();
        UIManager.Instance.GetOrAddEvent<UIFarmInfoCloseMessage>()?.Invoke();
    }

    /// <summary>
    /// 매 프레임마다 게이지 및 위치, 상태 체크
    /// </summary>
    private void Update()
    {
        if (mCurrentElapsed >= mMaxWaitTime)
        {
            // 게이지가 끝까지 차면 대상 Farm의 편집 모드 진입
            mGridEntity.SetEditMode();
            Close();
        }
        else
        {
            // 진행도(0~1)로 프로그레스 채우기
            mProgressBar.FillAmount(mCurrentElapsed / mMaxWaitTime);
            mCurrentElapsed += Time.unscaledDeltaTime;
            UpdatePositionToTarget();
        }
    }

    /// <summary>
    /// UI 위치를 대상 농장 오브젝트 위치에 맞춰 이동
    /// </summary>
    private void UpdatePositionToTarget()
    {
        Camera mMainCamera = CameraManager.Instance.GetMainCamera();
        if (mMainCamera != null && mAttachTarget != null)
        {
            Vector3 mScreenPos = mMainCamera.WorldToScreenPoint(mAttachTarget.position);
            mScreenPos.z = 0;
            transform.position = mScreenPos;
        }
    }

    /// <summary>
    /// UI가 파괴될 때 닫기 이벤트 리스너 해제
    /// </summary>
    private void OnDestroy()
    {
        UIManager.Instance.GetOrAddEvent<UILongPressArrowGaugeCloseMessage>()?.RemoveListener(Close);
    }

    /// <summary>
    /// UI 닫기(종료 시 진행도 초기화)
    /// </summary>
    public override void Close()
    {
        mProgressBar.FillAmount(0);
        base.Close();
    }
}
