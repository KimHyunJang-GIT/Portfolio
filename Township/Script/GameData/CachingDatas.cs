using System;
using UnityEngine.Events;

/// <summary>
/// user 데이터 정의
/// </summary>
namespace GameLogic.Datas
{
    using Extension;
    using System.Collections.Generic;

    #region 데이터 선언   

    /// <summary>
    /// 유저 동기화 데이터
    /// </summary>
    public class UserData : IEquatable<UserData>, ICopyable<UserData>
    {
        public long created = 0L;                  // 계정 생성 시간
        public string pid = string.Empty;
        public string name = string.Empty;          // 유저 이름

        /// <summary>
        /// 동일한 정보의 데이터인지 비교
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(UserData other)
        {
            if (other == null)
            {
                return false;
            }

            if (pid != other.pid ||
                name != other.name)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 데이터 복사 루틴
        /// </summary>
        /// <param name="other"></param>
        public void CopyTo(UserData other)
        {
            if (other != null)
            {
                pid = other.pid;
                name = other.name;
            }
        }
    }

    /// <summary>
    /// 배치 가능한 데이터 (농장, 나무, 건물)
    /// </summary>
    public class PlaceableData : IEquatable<PlaceableData>, ICopyable<PlaceableData>
    {
        public byte cellX = 0;                  // 건설된 셀 X 좌표
        public byte cellY = 0;                  // 건설된 셀 Y 좌표
        public byte state = 0;                  // 상태(건설, 대기, 생산)
        public byte rotate = 0;                 // 회전 값
        public int tid = 0;                     // 테이블 id
        public long uid = 0;                    // 고유 id
        public long start = 0L;                 // 시작 시간(건물 완료 종료, 생산 완료 종료)

        /// <summary>
        /// 동일한 정보의 아이템 데이터인지 비교
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(PlaceableData other)
        {
            if (other == null)
            {
                return false;
            }

            if ( tid != other.tid ||
                 uid != other.uid ||
                 state != other.state ||
                 start != other.start ||
                 cellX != other.cellX ||
                 cellY != other.cellY )
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 아이템 데이터 복사
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public void CopyTo(PlaceableData other)
        {
            state = other.state;                    // 상태(건설, 대기, 생산)
            tid = other.tid;                        // 테이블 id
            uid = other.uid;                        // 고유 id
            start = other.start;                    // 종료 시간(건물 완료 종료, 생산 완료 종료)
            cellX = other.cellX;          // 건설된 X 좌표
            cellY = other.cellY;          // 건설된 Y 좌표
        }
    }

    /// <summary>
    /// 배치 가능한 데이터 (농장, 나무, 건물)
    /// </summary>
    public class WorkPlaceData : PlaceableData
    {
        public int workingTid;

        /// <summary>
        /// 동일한 정보의 아이템 데이터인지 비교
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(WorkPlaceData other)
        {
            if (other == null)
            {
                return false;
            }

            if ( base.Equals(other) ||
                 workingTid != other.workingTid )
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 아이템 데이터 복사
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public void CopyTo(WorkPlaceData other)
        {
            other.workingTid = workingTid;
            base.CopyTo(other);
        }
    }

    /// <summary>
    /// 아이템 변동 목록 데이터
    /// </summary>
    public class ItemData : IEquatable<ItemData>, ICopyable<ItemData>
    {
        public int itemId = 0;                  // 아이템 ID
        public long quantity = 0L;              // 수량
        public long expire = 0L;                // 보유 종료 시간
        public long created = 0L;               // 생성 일시

        /// <summary>
        /// 동일한 정보의 아이템 데이터인지 비교
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(ItemData other)
        {
            if (other == null)
            {
                return false;
            }

            if (itemId != other.itemId ||
                quantity != other.quantity ||
                expire != other.expire ||
                created != other.created)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 아이템 데이터 복사
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public void CopyTo(ItemData other)
        {
            itemId = other.itemId;
            created = other.created;
            expire = other.expire;
            quantity = other.quantity;
        }
    }

    #endregion

    #region 로컬 캐시 데이터 선언   

    /// <summary>
    /// 캐시 데이터 베이스
    /// </summary>
    public class GameCacheBase : ICopyable<GameCacheBase>
    {
        public long time;                           // 캐싱 시간
        public string sig;                          // HMAC 패킷 SIG 검증 

        public GameCacheBase()
        {
            time = 0L;
            sig = string.Empty;
        }

        /// <summary>
        /// 데이터 복사
        /// </summary>
        /// <param name="other"></param>
        public virtual void CopyTo(GameCacheBase other)
        {
            if (other != null)
            {
                sig = other.sig;
                time = other.time;
            }
        }
    }

    public class UserCache : GameCacheBase
    {
        public UserData user = new UserData();                    // 유저 동기화 데이터                

        /// <summary>
        /// 데이터 복사
        /// </summary>
        /// <param name="other"></param>
        public override void CopyTo(GameCacheBase other)
        {
            var otherUser = other as UserCache;
            if (otherUser != null)
            {
                base.CopyTo(otherUser);
                user.CopyTo(otherUser.user);
            }
        }
    }

    /// <summary>
    /// 건물 데이터 정보
    /// </summary>
    public class PlaceableCache : GameCacheBase
    {
        public long temporaryUID = 0L;
        public Dictionary<long, PlaceableData> placeable = new Dictionary<long, PlaceableData>();
    }

    /// <summary>
    /// 재화 인벤토리 캐시 데이터
    /// </summary>
    public class InventoryCache : GameCacheBase
    {
        public Dictionary<int, ItemData> items = new Dictionary<int, ItemData>();             // 보유 아이템 데이타
    }

    #endregion 로컬 캐시 데이터 선언
}
