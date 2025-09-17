using GameCore.Utils;
using GameCore.Pattern;

namespace GameLogic
{
    public partial class CachingManager : MonoSingleton<CachingManager>
    {
        /// <summary>
        /// 주어진 동기화 아이디로 게임 캐싱데이터 동기화
        /// </summary>
        /// <returns></returns>
        public void UpdateGameCache(long sid)
        {
            // 동기화 데이터 테이블 캐싱 업데이트
            if (TableCache.IsAnsync(sid))
            {
                var newTable = new GameTableFile(sid, GameCache);

                // 동기화된 테이블 캐시 파일 저장 후 캐싱 복제
                // (로컬 캐싱 데이터 멤버 참조 디펜던시 이슈로 별도 객체로 복제 처리)
                var writingCache = newTable.Overwrite();
                if (writingCache != null)
                {
                    TableCache = writingCache;

                    // 게임 데이터 캐싱 저장
                    GameCache.syncId = sid;
                    GameCache.Write();
                }
                else
                {
                    DLogger.TError("CachingManager.OnGameCachingSync() : 동기화 테이블 로컬 캐싱 처리 실패!");
                }
            }
        }

        /// <summary>
        /// 캐싱 데이터를 서버에 동기화 완료시 호출되는 이벤트
        /// </summary>
        /// <returns></returns>
        public bool UpdateTableCache(GameTableFile newCache)
        {
            if (newCache == null)
            {
                DLogger.Error("CachingManager.OnGameCachingSync() : 저장 대상 캐시데이터가 널참조라 업데이트 실패!");
                return false;
            }

            // 동기화된 테이블 캐시 파일 저장 후 캐싱 복제
            // (로컬 캐싱 데이터 멤버 참조 디펜던시 이슈로 별도 객체로 복제 처리)
            var writingCache = newCache.Overwrite();
            if (writingCache != null)
            {
                TableCache = writingCache;
            }
            else
            {
                DLogger.TError("CachingManager.OnGameCachingSync() : 동기화 테이블 로컬 캐싱 처리 실패!");
            }

            return (writingCache != null);
        }
    }
}
