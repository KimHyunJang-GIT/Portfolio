using GameCore.Pattern;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameLogic
{    
    using Extension;
    using GameLogic.Datas;
    using Management;
    using System.Linq;
    using static UnityEngine.Rendering.DebugUI;

    public partial class CachingManager : MonoSingleton<CachingManager>
    {

        /// <summary>
        /// 계정 생성시 아이템 세팅
        /// </summary>
        private void SetInitializeItem(int itemid, long setCount)
        {
            if (0 == itemid || 0 == setCount)
            {
                return;
            }

            if (null == GameCache.inventoryCache.items)
            {
                GameCache.inventoryCache.items = new Dictionary<int, ItemData>();
            }                

            ItemData item = GetInventoryInfo(itemid);
            if (item != null)
            {
                GameCache.inventoryCache.items.Remove(item.itemId);
            }

            item = new ItemData();
            item.itemId = itemid;
            item.quantity = setCount;
            GameCache.inventoryCache.items.Add(item.itemId, item);
        }

        public List<ItemData> GetAllItems()
        {
            return GameCache.inventoryCache.items.Values.ToList();
        }



        #region 아이템 관련
        /// <summary>
        /// 아이템 관련 복사
        /// </summary>
        /// <returns></returns>
        public ItemData GetCopyItems(int index)
        {
            ItemData itemData = null;
            if (false == GameCache.inventoryCache.items.IsNullOrEmpty())
            {
                if (GameCache.inventoryCache.items.ContainsKey(index))
                {
                    ItemData cacheItem = GameCache.inventoryCache.items[index];
                    if (cacheItem != null)
                    {
                        itemData = new ItemData();
                        itemData.CopyTo(cacheItem);
                    }
                }
            }

            return itemData;
        }

        public bool ItemSell(int itemid, int count)
        {
            ItemTable? table = TableManager.Instance.FindNullableData<ItemTable>(itemid);
            if (false == table.HasValue)
            {
                return false;
            }

            if (GameCache.inventoryCache.items.IsNullOrEmpty())
            {
                return false;
            }

            AddItem(itemid, -count);
            // 현재 골드 인덱스가 3이어서 하드 코딩
            AddItem(3, count * table.Value.sell);

            DirtyCaching();
            WriteDirtyCaching();

            return true;
        }

        /// <summary>
        /// 인벤에 아이템 갯수를 업데이트 해준다.
        /// </summary>
        /// <param name="itemid"></param> 아이템 인덱스
        /// <param name="count"></param> 더해주는 값 (음수, 양수 둘다 가능)
        public void AddItem(int itemId, long count)
        {
            if (itemId == 0 || count == 0)
            {
                return;
            }

            AddBaseItem(itemId, count);
        }

        /// <summary>
        /// 이아템을 사용할수 있는지 함수
        /// </summary>
        /// <param name="itemIndex"></param> 아이템 인덱스
        /// <param name="useCount"></param> 아이템 갯수
        /// <returns></returns>
        public bool IsUseItem(int itemIndex, long useCount)
        {
            long count = GetItemCount(itemIndex);
            return count >= useCount;
        }

        /// <summary>
        /// 아이템 수량 가져오는 함수
        /// </summary>
        /// <param name="itemIndex"></param>
        /// <returns></returns>
        public long GetItemCount(int itemIndex)
        {
            ItemData item = GetInventoryInfo(itemIndex);
            if (item != null)
            {
                return item.quantity;
            }

            return 0;
        }

        /// <summary>
        /// 아이템을 가지고 있는지 함수 
        /// </summary>
        /// <param name="itemIndex"></param>
        /// <returns></returns>
        public bool IsHaveItem(int itemIndex)
        {
            ItemData item = GetInventoryInfo(itemIndex);
            if (item != null)
            {
                return item.quantity > 0;
            }

            return false;
        }

        /// <summary>
        /// 인벤에 아이템 갯수를 업데이트 해준다.
        /// </summary>
        /// <param name="itemid"></param> 아이템 인덱스
        /// <param name="addCount"></param> 더해주는 값 (음수, 양수 둘다 가능)
        private void AddBaseItem(int itemid, long addCount)
        {
            ItemData item = GetInventoryInfo(itemid);
            if (null == item)
            {
                CreatAndAddItem(itemid, (int)addCount);
            }
            else
            {
                ItemQuantityAdd(item, itemid, addCount);
                if (item.quantity <= 0)
                    ItemRemove(itemid);
            }            
        }

        /// <summary>
        /// 아이템 갯수 추가 및 기간제 아이템 시간 늘려주는 함수
        /// </summary>
        /// <param name="item"></param>
        /// <param name="itemid"></param>
        /// <param name="addCount"></param>
        private void ItemQuantityAdd(ItemData item, int itemid, long addCount)
        {
            if (item != null)
            {
                item.quantity += (int)addCount;
            }
        }

		/// <summary>
        /// 아이템 클래스 정보 생성 해주는 함수
        /// </summary>
        /// <param name="itemid"></param>
        /// <param name="addCount"></param>
        /// <returns></returns>
        public ItemData CreateItemData(int itemid, int addCount)
        {
            ItemTable? table = TableManager.Instance.FindNullableData<ItemTable>(itemid);
            ItemData item = null;

            if (table.HasValue)
            {
                item = new ItemData();
                item.itemId = table.Value.index;
                item.quantity = addCount;
            }

            return item;
        }

        /// <summary>
        /// 아이템 생성후 아이템 값 처리
        /// </summary>
        /// <param name="itemid"></param>
        /// <param name="addCount"></param>
        private void CreatAndAddItem(int itemid, int addCount)
        {
            ItemData item = CreateItemData(itemid, addCount);
            if (item != null)
            {
                if (null == GameCache.inventoryCache.items)
                {
                    GameCache.inventoryCache.items = new Dictionary<int, ItemData>();
                }

                GameCache.inventoryCache.items.Add(item.itemId, item);
            }
        }

        /// <summary>
        /// 아이템 정보 가져오는 함수
        /// </summary>
        /// <param name="type"></param>
        /// <param name="index"></param>
        /// <param name="inven"></param>
        private ItemData GetInventoryInfo(int itemid)
        {
            ItemTable? table = TableManager.Instance.FindNullableData<ItemTable>(itemid);
            if (false == table.HasValue)
            {
                return null;
            }

            if (GameCache.inventoryCache.items.IsNullOrEmpty())
            {
                return null;
            }

            ItemData item = null;
            if (GameCache.inventoryCache.items.ContainsKey(table.Value.index))
            {
                item = GameCache.inventoryCache.items[table.Value.index];
                if (item == null)
                    ItemRemove(table.Value.index);
            }

            return item;
        }

        private void ItemRemove(int index)
        {
            GameCache.inventoryCache.items.Remove(index);
        }
        #endregion
    }
}
