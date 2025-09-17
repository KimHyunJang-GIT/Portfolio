using System;

using GameCore.Pattern;

namespace GameLogic
{
    using Extension;

    // 유저 정보 관련 캐싱 데이타
    public partial class CachingManager : MonoSingleton<CachingManager>
    {
        /// <summary>
        /// 계정 생성시 데이타 초기화 값 
        /// </summary>
        public void UserDataInitialize()
        {
            // 계정 생성 시간
            GameCache.userCache.user.created = DateTime.UtcNow.GetElapsedSecondsSinceEpoch();                        
        }
       
        /// <summary>
        /// 유저 닉네임 셋팅
        /// </summary>
        /// <param name="userName"></param>
        public void SetUserName(string userName)
        {
            if (false == userName.IsNullOrEmpty())
            {
                GameCache.userCache.user.name = userName;
            }
        }

        /// <summary>
        /// 유저 닉네임 가져오는 함수
        /// </summary>
        /// <returns></returns>
        public string GetUserName()
        {
            return GameCache.userCache.user.name;
        }        

        /// 유저 pid 데이타 셋팅
        /// </summary>
        /// <param name="userKey"></param>
        public void SetUserPID(string id)
        {
            GameCache.userCache.user.pid = id;
        }
    }
}