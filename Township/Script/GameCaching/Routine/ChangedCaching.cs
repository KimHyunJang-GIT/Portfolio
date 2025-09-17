using GameCore.Pattern;
using GameCore.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLogic
{
    using Datas;
    using Define;
    using Extension;
    using static GameLogic.Datas.UserData;

    /// <summary>
    /// 변경된 아이템 선별 처리 핸들
    /// </summary>
    public partial class CachingManager : MonoSingleton<CachingManager>
    {
        public UserData GetChangedUserCache()
        {
            // 캐싱된 유저 데이터 유효성 체크
            var cacheUser = GameCache.userCache.user;
            if (cacheUser == null)
            {
                return null;
            }
            // 유저 데이터 변경 체크
            var tableUser = TableCache.userCache.user;
            if (cacheUser.Equals(tableUser))
            {
                return null;
            }
            return cacheUser;
        }

        /// <summary>
        /// 변경된 아이템 데이터 리스트 가져오기
        /// </summary>
        /// <returns></returns>
        public List<ItemData> GetChangedItems()
        {
            // 캐싱된 수집 데이터 유효성 체크
            var cacheItems = GameCache.inventoryCache.items;
            if (cacheItems.IsNullOrEmpty())
            {
                return null;
            }

            var tableItems = TableCache.inventoryCache.items;
            return SortChangedDataAll<int, ItemData>(cacheItems, tableItems);
        }

        /// <summary>
        /// 변경된 아이템 데이터 리스트 가져오기
        /// </summary>
        /// <returns></returns>
        public List<T2> SortChangedDataCaches<T1,T2>(IDictionary caches, IDictionary tables) where T2 : IEquatable<T2>, ICopyable<T2>, new()
        {
            // 캐싱된 아이템 데이터 유효성 체크
            var cacheItems = caches as Dictionary<T1, T2>;
            if (cacheItems.IsNullOrEmpty())
            {
                return null;
            }

            var changedItems = new List<T2>();

            // 테이블 데이터 유효성 체크
            var tableItems = tables as Dictionary<T1, T2>;
            if (tableItems.IsNullOrEmpty())
            {
                changedItems.AddRange(cacheItems.Values);
            }
            else
            {
                // 캐싱 -> 테이블 아이템 변경건 선별
                var cacheEnumerator = cacheItems.GetEnumerator();
                while (cacheEnumerator.MoveNext())
                {
                    // 동일 아이템 존재 유무 체크
                    var cacheData = cacheEnumerator.Current;
                    if (tableItems.ContainsKey(cacheData.Key))
                    {
                        // 동일한 정보의 아이템 데이터인지 비교
                        if (!tableItems[cacheData.Key].Equals(cacheData.Value))
                        {
                            changedItems.Add(cacheData.Value);
                        }
                    }
                    else
                    {
                        changedItems.Add(cacheData.Value);
                    }
                }
            }

            return changedItems;
        }

        /// <summary>
        /// 변경된 아이템 데이터 리스트 가져오기(캐쉬, 테이블 모두)
        /// </summary>
        /// <returns></returns>
        public List<T2> SortChangedDataAll<T1,T2>(IDictionary caches, IDictionary tables) where T2 : IEquatable<T2>, ICopyable<T2>, new()
        {
            // 캐싱된 아이템 데이터 유효성 체크
            var cacheItems = caches as Dictionary<T1, T2>;
            if (cacheItems.IsNullOrEmpty())
            {
                return null;
            }

            var changedItems = new List<T2>();

            // 테이블 데이터 유효성 체크
            var tableItems = tables as Dictionary<T1, T2>;
            if (tableItems.IsNullOrEmpty())
            {
                changedItems.AddRange(cacheItems.Values);
            }
            else
            {
                // 캐싱 -> 테이블 아이템 변경건 선별
                var cacheEnumerator = cacheItems.GetEnumerator();
                while (cacheEnumerator.MoveNext())
                {
                    // 동일 아이템 존재 유무 체크
                    var cacheData = cacheEnumerator.Current;
                    if (tableItems.ContainsKey(cacheData.Key))
                    {
                        // 동일한 정보의 아이템 데이터인지 비교
                        if (!tableItems[cacheData.Key].Equals(cacheData.Value))
                        {
                            changedItems.Add(cacheData.Value);
                        }
                    }
                    else
                    {
                        changedItems.Add(cacheData.Value);
                    }
                }

                // 테이블 -> 캐싱 아이템 변경건 선별     
                var tableEnumerator = tableItems.GetEnumerator();
                while (tableEnumerator.MoveNext())
                {
                    // 동일 아이템 존재 유무만 체크
                    var tableData = tableEnumerator.Current;
                    if (!cacheItems.ContainsKey(tableData.Key))
                    {
                        T2 newData = new T2();
                        newData.CopyTo(tableData.Value);

                        // 이미 소모된 아이템이므로 수량만 0을 설정
                        changedItems.Add(newData);
                    }
                }
            }

            return changedItems;
        }
    }
}
