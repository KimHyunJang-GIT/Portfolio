using System.Collections.Generic;

namespace GameLogic
{
    using Datas;
    using Define;
    using Extension;
    using static GameLogic.Datas.UserData;

    /// <summary>
    /// 서버로 부터 동기화된 테이블 파일
    /// </summary>
    public class GameTableFile : GameCacheFile
    {
        private const string GAME_TABLE_FILE_NAME = "ptable.json";       // 서버 테이블 파일명 

        public long userKey = 0L;

        public UserCache userCache = new UserCache();
        public PlaceableCache placeableCache = new PlaceableCache();
        public InventoryCache inventoryCache = new InventoryCache();

        /// <summary>
        /// 생성자 선언
        /// </summary>       
        public GameTableFile()
        {

        }

        /// <summary>
        /// 생성자 선언
        /// </summary>       
        public GameTableFile(long sid) : base(sid)
        {
        }

        /// <summary>
        /// 생성자 선언
        /// </summary>
        /// <param name="sId"></param>
        /// <param name="otherCache">복사에 참조될 게임 캐시 데이터</param>
        public GameTableFile(long sid, GameTableFile otherCache)
        {
            // 인자로 주어진 캐싱데이터를 참조만 한다. 
            // (참조된 데이터가 변경되면 같이 변경됨)
            this.syncId = sid;
            this.userCache = otherCache.userCache;
            this.inventoryCache = otherCache.inventoryCache;
        }

        /// <summary>
        /// 로컬 데이터 파일 저장
        /// </summary>
        /// <returns></returns>
        public bool Write()
        {
            return WriteFile(this);
        }

        /// <summary>
        /// 로컬 데이터 파일 중첩 저장
        /// </summary>
        /// <returns></returns>
        public GameTableFile Overwrite()
        {
            return OverwriteFile(this);
        }

        /// <summary>
        /// 로컬 데이터 파일 불러오기
        /// </summary>
        /// <returns></returns>
        public static GameTableFile Read()
        {
            return ReadFile<GameTableFile>(GAME_TABLE_FILE_NAME);
        }

        /// <summary>
        /// 파일명
        /// </summary>
        protected override string GetFileName() => GAME_TABLE_FILE_NAME;           
        
        /// <summary>
        /// 동일한 유저키인지 체크
        /// </summary>
        /// <param name="otherKey"></param>
        /// <returns></returns>
        public bool IsEqualUser(long otherKey) => (userKey == otherKey);
    }
}