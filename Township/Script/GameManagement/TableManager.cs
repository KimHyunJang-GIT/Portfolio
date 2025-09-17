using GameCore.Pattern;

using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// Table 관련(기획 데이터) 관리하는 매니저
/// </summary>
namespace GameLogic.Management
{
    using Datas;
    using GameCore.Utils;
    using GameLogic.Extension;

    public sealed class TableManager : Singleton<TableManager>
    {
        private Dictionary<Type, IDictionary> mTableMap = new Dictionary<Type, IDictionary>();

        /// <summary>
        /// 초기화
        /// </summary>
        public void Initialize()
        {
            CreatePlaceTable();
            CreateWorkPlaceTable();
            CreateItemTable();
        }

        public void CreatePlaceTable()
        {
            if(!mTableMap.ContainsKey(typeof(PlaceablesTable)))
            {
                Dictionary<int, PlaceablesTable> table = new Dictionary<int, PlaceablesTable>();
                table.Add(1, CreatePlaceablesTable(1, Vector2Int.one, "field_empty", "field_empty", 0));

                mTableMap.Add(typeof(PlaceablesTable), table);
            }
        }

        public void CreateWorkPlaceTable()
        {
            if (!mTableMap.ContainsKey(typeof(WorkTable)))
            {
                Dictionary<int, WorkTable> table = new Dictionary<int, WorkTable>();
                table.Add(1, CreateWorkTable("당근", 1, 60, "carrot_growing", "carrot_complete"));
                table.Add(2, CreateWorkTable("밀", 2, 60, "wheat_growing", "wheat_complete"));

                mTableMap.Add(typeof(WorkTable), table);
            }
        }

        public void CreateItemTable()
        {
            if (!mTableMap.ContainsKey(typeof(ItemTable)))
            {
                Dictionary<int, ItemTable> table = new Dictionary<int, ItemTable>();
                table.Add(1, CreateItemTable("당근", 1, 3, "icon_carrot"));
                table.Add(2, CreateItemTable("밀", 2, 7, "icon_wheat"));
                table.Add(3, CreateItemTable("골드", 3, 1, "icon_coin"));

                mTableMap.Add(typeof(ItemTable), table);
            }
        }

        private PlaceablesTable CreatePlaceablesTable(int index, Vector2Int size, string idleImage, string buildImage, int expire)
        {
            PlaceablesTable data = new PlaceablesTable();
            data.index = index;
            data.size = size;
            data.idleImage = idleImage;
            data.buildImage = buildImage;
            data.expire = expire;
            return data;
        }

        private WorkTable CreateWorkTable(string name, int index, int expire, string workingImage, string completeImage)
        {
            WorkTable data = new WorkTable();
            data.name = name;
            data.index = index;
            data.expire = expire;
            data.workingImage = workingImage;
            data.completeImage = completeImage;
            return data;
        }

        private ItemTable CreateItemTable(string name, int index, int sell, string Image)
        {
            ItemTable data = new ItemTable();
            data.name = name;
            data.index = index;
            data.sell = sell;
            data.iconImage = Image;
            return data;
        }

        /// <summary>
        /// 게임 테이블 초기화
        /// </summary>
        public void Terminate()
        {
            DLogger.Log("데이터 테이블 초기화...");

            if (!mTableMap.IsNullOrEmpty())
            {
                var enumerator = mTableMap.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    if (enumerator.Current.Value != null)
                        enumerator.Current.Value.Clear();
                }
                mTableMap.Clear();
            }

            DLogger.Log("...테이블 초기화 완료!");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <param name="gameData"></param>
        /// <returns></returns>
        public bool FindData<T>(int index, out T gameData)
        {
            if (!mTableMap.ContainsKey(typeof(T)))
            {
                DLogger.Error($"GameTableManager.FindData() : {typeof(T)} 데이터 타입 에러!");

                gameData = default(T);
                return false;
            }
            Dictionary<int, T> findTable = mTableMap[typeof(T)] as Dictionary<int, T>;
            return findTable.TryGetValue(index, out gameData);
        }
        /// <summary>
        /// 해당 인덱스의 데이터를 찾아 널연산자로 넘긴다
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <returns></returns>
        public T? FindNullableData<T>(int index) where T : struct
        {
            if (!mTableMap.ContainsKey(typeof(T)))
            {
                DLogger.Error("GameTableManager.FindData() : {0} 데이터 타입 에러!", typeof(T).ToString());
                return null;
            }
            var table = mTableMap[typeof(T)] as Dictionary<int, T>;
            if (!table.ContainsKey(index))
            {
                return null;
            }
            return table[index];
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public Dictionary<int, T> GetTable<T>()
        {
            if (!mTableMap.ContainsKey(typeof(T)))
            {
                DLogger.Error("GameTableManager.FindTable() : {0} 테이블 타입 에러!", typeof(T).ToString());
                return null;
            }
            return mTableMap[typeof(T)] as Dictionary<int, T>;
        }

        public int GetTableCount<T>()
        {
            Dictionary<int, T> keyValuePairs = GetTable<T>();
            if (keyValuePairs == null)
            {
                return 0;
            }

            return keyValuePairs.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <returns></returns>
        public bool ContainsKey<T>(int index)
        {
            if (index == 0)
            {
                return false;
            }
            if (!mTableMap.ContainsKey(typeof(T)))
            {
                return false;
            }
            Dictionary<int, T> table = mTableMap[typeof(T)] as Dictionary<int, T>;
            return table.ContainsKey(index);
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <param name="gameData"></param>
        /// <returns></returns>
        public T GetData<T>(int index) where T : class
        {
            if (!mTableMap.ContainsKey(typeof(T)))
            {
                DLogger.Error($"GameTableManager.FindData() : [{typeof(T)}] 데이터 타입 에러!");
                return null;
            }
            Dictionary<int, T> table = mTableMap[typeof(T)] as Dictionary<int, T>;
            if (!table.ContainsKey(index))
            {
                return null;
            }
            return table[index];
        }

        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<T> GetList<T>()
        {
            if (!mTableMap.ContainsKey(typeof(T)))
            {
                DLogger.Error($"GameTableManager.FindData() : [{typeof(T)}] 데이터 타입 에러!");
                return null;
            }
            Dictionary<int, T> table = mTableMap[typeof(T)] as Dictionary<int, T>;
            return table.Values;
        }

        /// <summary>
        /// 해당 인덱스로 데이터를 찾아 널연산자로 넘긴다
        /// (구조체 타입만 해당된다)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <returns></returns>
        public T? GetNullableData<T>(int index) where T : struct
        {
            if (!IsInstance())
            {
                return null;
            }
            return Instance.FindNullableData<T>(index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool IsContainsTable<T>()
        {
            if (!IsInstance())
            {
                return false;
            }
            return Instance.mTableMap.ContainsKey(typeof(T));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <returns></returns>
        public static bool IsContainsData<T>(int index)
        {
            if (!IsInstance())
            {
                return false;
            }
            return Instance.ContainsKey<T>(index);
        }
    }
}
