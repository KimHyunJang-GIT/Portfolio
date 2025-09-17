using GameLogic.Datas;
using GameLogic.Extension;
using GameLogic.Management;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIInventorySlot : MonoBehaviour
{
    [SerializeField]
    private Image mIcon;
    [SerializeField]
    private Text mCount;

    [HideInInspector]
    public ItemData mItemData;
    private UnityAction<UIInventorySlot> mClickBoxCallBack;

    public void SetItem(ItemData itemData, UnityAction<UIInventorySlot> clickBoxCallBack)
    {
        mItemData = itemData;
        mClickBoxCallBack = clickBoxCallBack;
        if (itemData == null)
            mIcon.SetActiveSelf(false);
        else if (mItemData.quantity <= 0)
            mIcon.SetActiveSelf(false);
        else
        {
            mCount.SetText($"x{mItemData.quantity}");
            ItemTable? itemTable = TableManager.Instance.FindNullableData<ItemTable>(mItemData.itemId);
            if (!itemTable.HasValue)
            {
                mIcon.SetActiveSelf(false);
            }
            else
            {
                mIcon.SetActiveSelf(true);
                mIcon.SetSprite(itemTable.Value.iconImage);
            }
        }
    }

    public void OnClickBox()
    {
        mClickBoxCallBack?.Invoke(this);
    }
}
