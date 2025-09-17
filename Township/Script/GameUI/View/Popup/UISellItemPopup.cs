using GameLogic;
using GameLogic.Datas;
using GameLogic.Extension;
using GameLogic.Management;
using GameLogic.Types;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 아이템 판매 팝업 UI
/// </summary>
public class UISellItemPopup : UIBase
{
    public static UISellItemPopup Instance; // 현재 표시 중인 팝업 인스턴스

    /// <summary>
    /// 팝업 UI 생성 및 초기화
    /// </summary>
    /// <param name="item">판매할 아이템 정보</param>
    /// <param name="closeCallBack">팝업 종료 시 콜백</param>
    /// <returns>표시된 팝업 인스턴스</returns>
    public static UISellItemPopup Show(ItemData item, UnityAction closeCallBack)
    {
        if (item == null)
            return null;

        Instance = UIManager.Instance.OpenModalWindow<UISellItemPopup>("UI/SellItem", SortingLayerType.Popup);

        if (Instance != null)
        {
            Instance.Initialize(item);
            Instance.SetCloseCallBack(closeCallBack);
        }

        return Instance;
    }

    [Header("UI Reference")]
    [SerializeField] private Slider mSlider;              // 수량 조절 슬라이더
    [SerializeField] private Text mTitle;                 // 아이템 이름 표시
    [SerializeField] private Text mItemCountText;         // 판매 수량 텍스트
    [SerializeField] private Text mGoldCountText;         // 판매 예상 골드 텍스트

    private const float mDefaultValue = 0.14f;            // 슬라이더 기본 최소값 보정치

    private ItemData mItemData;                           // 실제 아이템 데이터
    private ItemTable? mTable;                            // 테이블 정보 (이름, 가격 등)
    private int mCount;                                   // 현재 선택된 판매 수량

    /// <summary>
    /// 아이템 데이터 설정 및 초기화
    /// </summary>
    private void Initialize(ItemData item)
    {
        mItemData = item;
        mTable = TableManager.Instance.FindNullableData<ItemTable>(mItemData.itemId);

        if (!mTable.HasValue)
        {
            Close();
            return;
        }

        SetupUI();
    }

    /// <summary>
    /// UI 구성 요소 초기 세팅
    /// </summary>
    private void SetupUI()
    {
        mSlider.value = mDefaultValue;
        mTitle.SetText(mTable.Value.name);
        UpdateTexts(1); // 최소 1개부터 시작
    }

    /// <summary>
    /// 수량 및 골드 텍스트 업데이트
    /// </summary>
    private void UpdateTexts(int count)
    {
        mCount = count;
        mItemCountText.SetText($"x{count}");
        mGoldCountText.SetText($"x{count * mTable.Value.sell}");
    }

    /// <summary>
    /// 슬라이더 값 변경 시 호출되는 함수
    /// </summary>
    public void OnSliderChanged()
    {
        float sliderMax = 1.0f - mDefaultValue;
        float current = Mathf.Max(0f, mSlider.value - mDefaultValue + 0.001f);
        float normalizedValue = current / sliderMax;

        int maxQuantity = Mathf.RoundToInt(Mathf.Max(1, mItemData.quantity)); // 최소 1개
        int count = Mathf.FloorToInt((maxQuantity - 1) * normalizedValue) + 1;

        // 슬라이더 값이 최소값 이하로 내려가면 강제로 조정
        if (mSlider.value <= mDefaultValue)
            mSlider.value = mDefaultValue + 0.001f;

        UpdateTexts(count);
    }

    /// <summary>
    /// 판매 버튼 클릭 시 호출
    /// </summary>
    public void OnSellClick()
    {
        CachingManager.Instance.ItemSell(mItemData.itemId, mCount);
        Close();
    }
}
