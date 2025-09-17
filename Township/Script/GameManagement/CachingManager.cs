using GameCore.Pattern;
using GameCore.Utils;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;


namespace GameLogic
{
    using Message;

    /// <summary>
    /// 게임 캐시 데이터 관리 매니저
    /// </summary>
    public partial class CachingManager : MonoSingleton<CachingManager>
    {
        public CachingMessage mMessage = new CachingMessage();
        public GameTableFile TableCache { get; private set; } = new GameTableFile();      // 서버로 부터 동기화된 테이블 
        public GamePlayFile GameCache { get; private set; } = new GamePlayFile();         // 게임 플레이 캐시 데이터

        /// <summary>
        /// 캐싱 매니저 초기화 이벤트
        /// </summary>
        public void Initialize()
        {                
            // 캐싱 데이터 로드
            if (ReadCaching() == false)
            {
                // 로컬에 저장된 캐시 데이터가 없으면
                // 계정 기본 지급 재화 설정 
                SetNewAccountDatas();
            }

            GetOrAddEvent<WriteCacingEvent>().AddListener(WriteDirtyCaching);
        }
        
        /// <summary>
        /// 캐싱 매니저 종료 이벤트
        /// </summary>
        public void Terminate()
        {
            mMessage.RemoveAllListeners();
        }

        public T GetOrAddEvent<T>() where T : UnityEventBase, new()
        {
            T events = mMessage.GetEvent<T>();
            if (events == null)
                events = mMessage.AddEvent<T>();

            return events;
        }

        /// <summary>
        /// 로컬 저장소에 저장된 모든 캐시 데이터 불러오기
        /// </summary>
        public bool ReadCaching()
        {
            bool hasCaching = false;

            // 서버 테이블 캐시 데이터 불러오기
            var tableCache = GameTableFile.Read();
            if (tableCache != null)
            {
                TableCache = tableCache;
            }

            // 게임 캐시 데이타 불러오기
            var gameCache = GamePlayFile.Read();
            if (gameCache != null)
            {
                GameCache = gameCache;
                hasCaching = true;
            }           

            return hasCaching;
        }

        /// <summary>
        /// 로컬 캐싱 데이터 변환 플러그 처리
        /// </summary>
        public void DirtyCaching()
        {
            if (GameCache != null)
            {
                GameCache.SetDirty(true);
            }
        }

        /// <summary>
        /// 신규 계정 캐시 데이터 초기화
        /// </summary>
        public void SetNewAccountCaching()
        {         
            // 서버로 부터 기존 동기화된 테이블 캐시를 가지고 있는지 체크
            if (HasTableCache())
            {
                DLogger.TLog("CachingManager.SetExpireCaches() : 신규 계정 캐시 데이터 초기화 처리.");

                GameCache = new GamePlayFile();
                TableCache = new GameTableFile();

                // 로그인 유저 정보 캐싱 처리
                SetNewAccountDatas();

                // 캐싱 데이터 파일 저장
                GameCache.Write();
                TableCache.Write();
            }
        }

        /// <summary>
        /// 유저 계정이 생성시 초기값 처리
        /// </summary>
        public void SetNewAccountDatas()
        {
            // 유저 정보 관련 초기값 셋팅(아바타 관련 때문에 인벤토리 부터 설정 해야 한다)
            UserDataInitialize();            
        }        
       
        /// <summary>
        /// 캐싱 저장 가능한 상태인지 체크
        /// </summary>
        /// <returns></returns>
        public bool IsReadyCaching()
        {
            // 하드웨어 컨디션 체크 로직 추가

            // 그외 캐싱 처리를 위한 컨디션 체크 로직 추가

            return true;
        }       

        /// <summary>
        /// 서버 테이블 동기화 상태 체크
        /// </summary>
        /// <returns></returns>
        public bool IsAsyncTable(long sid)
        {
            return (sid != 0L && sid != GetTableSID());
        }

        /// <summary>
        /// 캐싱 데이터 동기화 상태 체크
        /// </summary>
        /// <returns></returns>
        public bool IsAsyncCaching()
        {
            var gid = GetGameSID();
            var tid = GetTableSID();

            // 테이블|게임 캐시간 동기화 체크
            if (tid != 0L && tid == gid)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        ///  데이터 캐싱 동기화 ID 를 가져온다.
        /// </summary>
        public long GetCachingSID()
        {
            var sid = GetTableSID();
            if (sid == 0L)
                sid = GetGameSID();

            return sid;
        }

        /// <summary>
        /// 서버 테이블 캐싱 동기화 ID 가져오기
        /// </summary>
        /// <returns></returns>
        public long GetTableSID() => (TableCache != null) ? TableCache.syncId : 0L;

        /// <summary>
        /// 게임 데이터 캐싱 동기화 ID 가져오기
        /// </summary>
        /// <returns></returns>
        public long GetGameSID() => (GameCache != null) ? GameCache.syncId : 0L;

        /// <summary>
        /// 서버로 부터 동기화된 테이블 캐시를 가지고 있는지 체크 
        /// </summary>
        /// <returns></returns>
        public bool HasTableCache() => GetTableSID() != 0L;
    }
}
