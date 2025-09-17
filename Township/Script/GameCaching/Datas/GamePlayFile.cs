using System.Collections.Generic;
using System.IO;

using GameCore.Utils;



namespace GameLogic
{
    /// <summary>
    /// 로컬에 저장되는 게임 캐시 파일
    /// </summary>
    public class GamePlayFile : GameTableFile
    {
        private const string GAME_CACHE_FILE_NAME = "pinfo.json";                       // 게임 캐싱 파일명 

        public bool IsDirty { get; private set; } = false;
        
        /// <summary>
        /// 생성자 선언
        /// </summary>       
        public GamePlayFile() : base()
        {
            
        }

        /// <summary>
        /// 생성자 선언
        /// </summary>       
        public GamePlayFile(long sid) : base(sid)
        {

        }

        /// <summary>
        /// 데이터 무효성(만료) 체크
        /// </summary>
        /// <param name="sid"></param>
        /// <returns></returns>
        public override bool Invalide()
        {
            return base.Invalide();
        }

        /// <summary>
        /// 로컬 데이터 파일 저장
        /// </summary>
        /// <returns></returns>
        new public bool Write()
        {
            SetDirty(false);
            return WriteFile(this);
        }

        /// <summary>
        /// 로컬 데이터 파일 중첩 저장
        /// </summary>
        /// <returns></returns>
        new public GamePlayFile Overwrite()
        {
            SetDirty(false);
            return OverwriteFile(this);
        }

        /// <summary>
        /// 로컬 데이터 변환 플러그 처리
        /// </summary>
        public void SetDirty(bool dirty)
        {
            IsDirty = dirty;
        }

        /// <summary>
        /// 로컬 데이터 파일 불러오기
        /// </summary>
        /// <returns></returns>
        public static GamePlayFile Read()
        {
            return ReadFile<GamePlayFile>(GAME_CACHE_FILE_NAME);
        }
        
        /// <summary>
        /// 로컬 데이터 파일이 있는지 체크
        /// </summary>
        /// <returns></returns>
        public static bool IsExistCache()
        {
            return IsExistCache<GamePlayFile>(GAME_CACHE_FILE_NAME);
        }

        /// <summary>
        /// 파일명
        /// </summary>
        protected override string GetFileName() => GAME_CACHE_FILE_NAME;
    }
}
