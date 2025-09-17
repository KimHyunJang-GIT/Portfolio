using GameLogic.Datas;
using GameLogic.Extension;
using GameLogic.Management;

using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 모든 UI의 부모 클래스.
/// UI 열기/닫기/비활성화 흐름을 통합 관리합니다.
/// </summary>
public class UIBase : MonoBehaviour
{
    [SerializeField]
    protected bool mCloseDestory = false;    // 닫을 때 파괴 여부. false일 경우 SetActive(false)만 수행.

    [SerializeField]
    protected Animator mEnableAni = null;    // 열릴 때/닫힐 때 사용할 애니메이터 (옵션)

    protected UICreateData mData;            // UI 생성 시 전달된 데이터

    protected UnityAction mCloseCallback;    // Close 시 호출되는 콜백
    protected UnityAction mInactiveCallback; // InActive 시 호출되는 콜백

    public bool isSelfDestroy { get; protected set; } = true;  // 외부에서 파괴 시 true 유지
    public bool mIsClose = false;                              // UI가 닫힌 상태 여부

    /// <summary>
    /// 외부에서 UI에 데이터 전달 시 호출
    /// </summary>
    /// <param name="data">생성 시 전달받은 UI 데이터</param>
    public virtual void SetInfo(UICreateData data)
    {
        mData = data;
    }

    protected virtual void OnEnable()
    {
        mIsClose = false;
        PlayShowAni(true);
    }

    /// <summary>
    /// 활성화 애니메이션 재생 (있으면)
    /// </summary>
    private bool PlayShowAni(bool isShow)
    {
        if (mEnableAni != null)
        {
            mEnableAni.SetBoolEvent("on", isShow);
            return true;
        }
        return false;
    }

    /// <summary>
    /// SetInfo로 넘겨받은 생성 데이터 반환
    /// </summary>
    public UICreateData GetInfoData() => mData;

    /// <summary>
    /// 오픈 애니메이션 끝에 호출될 수 있는 함수 (옵션)
    /// </summary>
    public virtual void OnEndOpenAni() { }

    /// <summary>
    /// ESC 키 입력 시 동작 정의 (실행)
    /// </summary>
    public virtual bool OnKeyEscapeExcute() => false;

    /// <summary>
    /// ESC 키 입력이 가능한 상태인지 여부
    /// </summary>
    public virtual bool IsKeyEscapeExcute() => false;

    /// <summary>
    /// UI 닫기 시도
    /// </summary>
    public virtual void Close()
    {
        if (!PlayShowAni(false))
        {
            InActive(); // 애니메이션 없으면 바로 비활성화
        }

        mCloseCallback?.Invoke();
        mCloseCallback = null;

        mIsClose = true;
    }

    /// <summary>
    /// Close 시 수행할 콜백 등록
    /// </summary>
    public void SetCloseCallBack(UnityAction cloasecallback)
    {
        mCloseCallback = cloasecallback;
    }

    /// <summary>
    /// InActive 시 수행할 콜백 등록
    /// </summary>
    public void SetInActiveCallBack(UnityAction inactiveCallback)
    {
        mInactiveCallback = inactiveCallback;
    }

    /// <summary>
    /// UI를 비활성화하고 필요 시 제거
    /// </summary>
    public virtual void InActive()
    {
        UIManager.Instance.InActiveWindow(this);

        if (mCloseDestory)
        {
            UIManager.Instance.RemoveUI(this);
        }

        mInactiveCallback?.Invoke();
        mInactiveCallback = null;
    }

    protected virtual void OnDisable() { }
}
