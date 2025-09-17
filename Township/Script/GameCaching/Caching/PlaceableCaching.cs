using GameCore.Pattern;
using System;
using System.Linq;

namespace GameLogic
{
    using Datas;
    using Define;
    using Extension;
    using GameLogic.Management;
    using NUnit.Framework;
    using System.Collections.Generic;
    using Unity.VisualScripting;
    using static UnityEngine.Rendering.DebugUI;

    // 배치 가능한 데이터 정보 관련 캐싱 데이타
    public partial class CachingManager : MonoSingleton<CachingManager>
    {
        public List<PlaceableData> GetPlaceableData()
        {
            return GameCache.placeableCache.placeable.Values.ToList();
        }
        /// <summary>
        /// 건물 위치 이동
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="cellX"></param>
        /// <param name="cellY"></param>
        /// <returns></returns>
        public bool MovePlace( long uid, byte rotate, byte cellX, byte cellY)
        {
            if (GameCache.placeableCache.placeable.ContainsKey(uid))
            {
                if (GameCache.placeableCache.placeable[uid] != null)
                {
                    if (!GridPlacementManager.Instance.GetGridInstallation(cellX, cellY))
                    {
                        GameCache.placeableCache.placeable[uid].cellX = cellX;
                        GameCache.placeableCache.placeable[uid].cellY = cellY;
                        GameCache.placeableCache.placeable[uid].rotate = rotate;

                        GridPlacementManager.Instance.SetGridInstallation(cellX, cellY, true);
                    }

                    DirtyCaching();
                    WriteDirtyCaching();
                    return true;
                }
            }
            return false;
        }


        /// <summary>
        /// 건물 생성 하기
        /// </summary>
        /// <param name="tableID"></param>
        /// <param name="builtCellX"></param>
        /// <param name="builtCellY"></param>
        /// <returns></returns>
        public void BuildPlace(PlaceableData data, int tableID, byte rotate, byte builtCellX, byte builtCellY)
        {
            data.uid = GameCache.placeableCache.temporaryUID;
            data.tid = tableID;
            data.cellX = builtCellX;
            data.cellY = builtCellY;
            data.rotate = rotate;
            data.state = (byte)GridEntityState.UnderConstruction;
            data.start = DateTime.UtcNow.GetElapsedSecondsSinceEpoch();

            GameCache.placeableCache.placeable.Add(data.uid, data);
            GameCache.placeableCache.temporaryUID++;

            GridPlacementManager.Instance.SetGridInstallation(builtCellX, builtCellY, true);

            DirtyCaching();
            WriteDirtyCaching();
        }

        /// <summary>
        /// 농장 생성 하기
        /// </summary>
        /// <param name="tableID"></param>
        /// <param name="builtCellX"></param>
        /// <param name="builtCellY"></param>
        /// <returns></returns>
        public WorkPlaceData WorkBuildPlace(int tableID, byte rotate, byte builtCellX, byte builtCellY)
        {
            if (!GridPlacementManager.Instance.GetGridInstallation(builtCellX, builtCellY))
            {
                WorkPlaceData farmData = new WorkPlaceData();
                farmData.workingTid = 0;
                BuildPlace(farmData, tableID, rotate, builtCellX, builtCellY);

                return farmData;
            }

            return null;
        }


        /// <summary>
        /// 건물 짓기 완료 처리
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool BuildComplete(long uid)
        {
            if (GameCache.placeableCache.placeable.ContainsKey(uid))
            {
                if (GameCache.placeableCache.placeable[uid] is WorkPlaceData farmData)
                {
                    farmData.state = (byte)GridEntityState.Idle;

                    DirtyCaching();
                    WriteDirtyCaching();

                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 일 하기 처리 (농장에서는 심기)
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool Working(long uid, int workingTid)
        {
            if (GameCache.placeableCache.placeable.ContainsKey(uid))
            {
                if (GameCache.placeableCache.placeable[uid] is WorkPlaceData farmData)
                {
                    farmData.workingTid = workingTid;
                    farmData.state = (byte)GridEntityState.Working;
                    farmData.start = DateTime.UtcNow.GetElapsedSecondsSinceEpoch();

                    DirtyCaching();
                    WriteDirtyCaching();

                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 식물 즉시 완료
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="workingTid"></param>
        /// <returns></returns>
        public bool CompleteWorkInstantly(long uid)
        {
            if (GameCache.placeableCache.placeable.ContainsKey(uid))
            {
                if (GameCache.placeableCache.placeable[uid] is WorkPlaceData farmData)
                {
                    WorkTable? workTable = TableManager.Instance.FindNullableData<WorkTable>(farmData.workingTid);
                    if (workTable.HasValue)
                    {
                        farmData.start = DateTime.UtcNow.GetElapsedSecondsSinceEpoch() - workTable.Value.expire - 1;

                        DirtyCaching();
                        WriteDirtyCaching();

                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 일 완료 했을때 처리 (농장에서는 수확)
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool WorkCompleted(long uid)
        {
            if(GameCache.placeableCache.placeable.ContainsKey(uid))
            {
                if(GameCache.placeableCache.placeable[uid] is WorkPlaceData farmData)
                {
                    // 아이템 추가
                    AddItem(farmData.workingTid, 1);

                    farmData.workingTid = 0;
                    farmData.state = (byte)GridEntityState.Idle;

                    DirtyCaching();
                    WriteDirtyCaching();

                    return true;
                }
            }
            return false;
        }
    }
}
