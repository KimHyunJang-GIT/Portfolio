using GameLogic;
using GameLogic.Datas;
using GameLogic.Extension;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 인벤토리 전체 보기 UI
/// - 보유 아이템을 슬롯에 표시
/// - 아이템 선택 시 판매 버튼 활성화
/// </summary>
public class UIFullInventory : UIBase
{
    [SerializeField] private UIInventorySlot[] mSlots; // 인벤토리 슬롯 배열
    [SerializeField] private Image mFocus;             // 선택된 슬롯 강조 표시
    [SerializeField] private Button mSell;             // 판매 버튼

    private List<ItemData> mItems;                     // 현재 보유 중인 아이템 목록
    private UIInventorySlot mSelectSlot;               // 현재 선택된 슬롯

    /// <summary>
    /// UI 데이터 초기화 (UIBase 상속 메서드)
    /// </summary>
    public override void SetInfo(UICreateData data)
    {
        base.SetInfo(data);

        mItems = CachingManager.Instance.GetAllItems();  // 모든 아이템 로드
        DisplayInventory();                              // 슬롯에 아이템 표시

        mFocus.SetActiveSelf(false);                     // 포커스 비활성화
        mSell.interactable = false;                      // 판매 버튼 비활성화
    }

    /// <summary>
    /// 인벤토리 슬롯에 아이템 표시
    /// </summary>
    private void DisplayInventory()
    {
        if (mSlots == null) return;

        for (int i = 0; i < mSlots.Length; ++i)
        {
            if (mSlots[i] == null) continue;

            // 인덱스가 아이템 수보다 작으면 아이템 지정, 아니면 null
            mSlots[i].SetItem(mItems.Count > i ? mItems[i] : null, OnClickSlot);
        }
    }

    /// <summary>
    /// 인벤토리 슬롯 클릭 시 호출
    /// </summary>
    private void OnClickSlot(UIInventorySlot slot)
    {
        mSelectSlot = slot;

        UpdateSellButton(); // 판매 가능 여부 확인

        mFocus.transform.position = slot.transform.position;
        mFocus.SetActiveSelf(true);
    }

    /// <summary>
    /// 선택된 아이템이 판매 가능한지 여부에 따라 버튼 상태 갱신
    /// </summary>
    private void UpdateSellButton()
    {
        if (mSelectSlot?.mItemData != null)
        {
            // itemId가 3번인 경우 판매 불가
            mSell.interactable = mSelectSlot.mItemData.itemId != 3;
        }
        else
        {
            mSell.interactable = false;
        }
    }

    /// <summary>
    /// 인벤토리 데이터 갱신 및 UI 반영
    /// </summary>
    private void RefreshInventory()
    {
        mItems = CachingManager.Instance.GetAllItems(); // 최신 데이터 로드
        DisplayInventory();                             // 다시 그리기
        UpdateSellButton();                             // 버튼 상태 재확인
    }

    /// <summary>
    /// 판매 버튼 클릭 시 팝업 호출
    /// </summary>
    public void SellClick()
    {
        UISellItemPopup.Show(mSelectSlot.mItemData, RefreshInventory);
    }
}
