using System;
using System.Linq;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

namespace Portfolio.Management
{
    using Utils;
    using Pattern;
    using Extension;

    /// <summary>
    /// 게임 장면상의 액터객체를 관리한다.
    /// </summary>
    public partial class ActorManager : Singleton<ActorManager>
    {
        // 메인 플레이어 액터
        public GameActor MainPlayer { get; set; } = null;
        // 마스터 NPC
        public GameActor MasterNPC { get; set; } = null;

        public IEnumerable<GameActor> Actors
        {
            get { return mActors.Values; }
        }
        private Dictionary<int, GameActor> mActors = new Dictionary<int, GameActor>();
        private Dictionary<ActorType, List<GameActor>> mActorGroups = new Dictionary<ActorType, List<GameActor>>();

        // UUID로 액터 인스턴스 id를 맵핑
        private Dictionary<ulong, int> mUniqIDs = new Dictionary<ulong, int>();
        // 서버 유저키로 액터 인스턴스 id를 맵핑 (로비만 사용됨)
        private Dictionary<ulong, int> mUserKeys = new Dictionary<ulong, int>();

        // 장면 중계 이벤트 리스너
        protected ActorEvent mEvents = new ActorEvent();
        protected Dictionary<Type, UnityEventBase> mBrodCasts = new Dictionary<Type, UnityEventBase>();


        // 해당 스테이지에서 사용할 몬스터 카운트
        private int mSpawnMonsterCount = 0;

        // 로컬 UID
        protected ulong mLUIDInc = 100; 

        /// <summary>
        /// 액터매니저 초기화
        /// </summary>
        public void Initialize()
        {
            Terminate();

            // 액터 그룹별 리스트 생성
            foreach (ActorType type in Enum.GetValues(typeof(ActorType)))
            {
                mActorGroups.Add(type, new List<GameActor>());
            }
            // 중계 이벤트 등록
            mEvents.AddEvent<ActorDeadBrodCast>();
            mEvents.AddEvent<PlayStateBrodCast>();
            mEvents.AddEvent<PlayerChangeBrodCast>();
            mEvents.AddEvent<VisibleStateBrodCast>();
        }

        /// <summary>
        /// 액터매니저 종료
        /// </summary>
        public void Terminate()
        {
            if (!mUniqIDs.IsNullOrEmpty())
            {
                mUniqIDs.Clear();
            }
            if (!mUserKeys.IsNullOrEmpty())
            {
                mUserKeys.Clear();
            }

            if (!mActors.IsNullOrEmpty())
            {
                mActors.Clear();
            }

            if (!mActorGroups.IsNullOrEmpty())
            {
                var actorGroup = mActorGroups.GetEnumerator();
                while (actorGroup.MoveNext())
                {
                    actorGroup.Current.Value.Clear();
                }
                mActorGroups.Clear();
            }

            mEvents.RemoveAllListeners();
        }

        /// <summary>
        /// 매니저에 액터 추가
        /// </summary>
        /// <param name="actor"></param>
        /// <returns></returns>
        public bool AddActor(GameActor actor)
        {
            if (actor == null || mActors == null)
            {
                DLogger.Error("ActorManager.Add() : Actor is null!");
                return false;
            }
            if (mActors.ContainsKey(actor.ID))
            {
                DLogger.Error("ActorManager.Add() : Already same actor exist!");
                return false;
            }
            // 액터 uuid 등록
            if (actor.UUID > 0)
                mUniqIDs.AddNotContains(actor.UUID, actor.ID);
            // 액터 유저키 등록
            //if (actor.UserKey > 0)
            //    mUserKeys.AddNotContains(actor.UserKey, actor.ID);

            mActors.Add(actor.ID, actor);
            mActorGroups[actor.ActorType].Add(actor);          

            // 몬스터 등록 시 엑터 등록 알려준다
            if (actor.ActorType == ActorType.Monster)
            {
                // TODO : 코드 리뉴얼 주석 처리
                //EventManager.Instance.SendMonsterAddToMobSpawnEvent();
            }
            return true;
        }

        /// <summary>
        /// 매니저에 ID로 액터 제거
        /// </summary>
        /// <param name="id"></param>
        public void Remove(int id)
        {
            if (mActors == null || mActors.ContainsKey(id) == false)
            {
                DLogger.Error($"ActorManager.Remove : [{id}] Actor not exist!");
                return;
            }

            GameActor removeActor = mActors[id];
            removeActor.Clear();

            ulong UUID = removeActor.UUID;

            // 액터 uuid 해제
            if (mUniqIDs.ContainsKey(UUID))
                mUniqIDs.Remove(UUID);

            mActorGroups[removeActor.ActorType].Remove(removeActor);

            mActors.Remove(id);

            // 마스터 액터 리스트제거
            if (MainPlayer == removeActor)
            {
                MainPlayer = null;
            }
            else if (MasterNPC == removeActor)
            {
                MasterNPC = null;
            }
        }

        /// <summary>
        /// 매니저에 참조자로 액터 제거
        /// </summary>
        /// <param name="removeActor"></param>
        /// <param name="delayTime"></param>
        public void Remove(GameActor removeActor, float delayTime = 0.1f)
        {
            if (removeActor == null)
            {
                DLogger.Error("ActorManager.Remove : Actor is null!");
                return;
            }
            removeActor.Clear();

            // 마스터 액터 리스트제거
            if (MainPlayer == removeActor)
            {
                MainPlayer = null;
            }
            else if (MasterNPC == removeActor)
            {
                MasterNPC = null;
            }

            ulong UUID = removeActor.UUID;
            //ulong UserKey = removeActor.UserKey;

            // 액터 uuid 해제
            if (mUniqIDs.ContainsKey(UUID))
                mUniqIDs.Remove(UUID);

            // 장면에서 리스트에서 제거
            mActorGroups[removeActor.ActorType].Remove(removeActor);

            if (mActors.ContainsKey(removeActor.ID))
                mActors.Remove(removeActor.ID);

        }

        /// <summary>
        /// 매니저에 모든 액터 제거
        /// </summary>
        public void RemoveAll()
        {
            MainPlayer = null;
            MasterNPC = null;

            // 등록된 액터 소멸처리
            if (!mActors.IsNullOrEmpty())
            {
                var enumerator = new List<GameActor>(mActors.Values).GetEnumerator();
                while (enumerator.MoveNext())
                {
                    enumerator.Current.OnSceneLeave(0f);
                    enumerator.Current.Clear();
                }
                mActors.Clear();
            }
            // 액터 uuid 해제
            if (!mUniqIDs.IsNullOrEmpty())
                mUniqIDs.Clear();
            // 액터 유저키 해제
            if (!mUserKeys.IsNullOrEmpty())
                mUserKeys.Clear();

            // 액터 그룹 해제
            if (!mActorGroups.IsNullOrEmpty())
            {
                var actorGroups = mActorGroups.GetEnumerator();
                while(actorGroups.MoveNext())
                {
                    actorGroups.Current.Value.Clear();
                }                
            }
        }

        /// <summary>
        /// uuid 로 액터 얻기
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public GameActor GetActorByUniqID(ulong uid)
        {
            if (!mUniqIDs.ContainsKey(uid))
            {
                return null;
            }
            return GetActor(mUniqIDs[uid]);
        }

        /// <summary>
        /// 서버 user key로 액터 얻기
        /// </summary>
        /// <param name="userkey"></param>
        /// <returns></returns>
        public GameActor GetActorByUserKey(ulong userkey)
        {
            if (!mUserKeys.ContainsKey(userkey))
            {
                return null;
            }
            return GetActor(mUserKeys[userkey]);
        }

        /// <summary>
        /// 로컬 UID 생성
        /// </summary>
        /// <returns></returns>
        public ulong GeneateLUID()
        {
            return mLUIDInc++;
        }

        /// <summary>
        /// id로 액터 얻기
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public GameActor GetActor(int id)
        {
            if (mActors == null || !mActors.ContainsKey(id))
            {
                return null;
            }
            return mActors[id];
        }

        /// <summary>
        /// table id 로 액터 얻기
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public GameActor GetActorByTableID(int id)
        {
            var enumerator = new List<GameActor>(mActors.Values).GetEnumerator();
            while (enumerator.MoveNext())
            {
                int tableID = enumerator.Current.ID;
                if (tableID == id)
                    return enumerator.Current;
            }

            return null;
        }   

        /// <summary>
        /// 액터타입으로 액터그룹 얻기
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<GameActor> GetActorGroup(ActorType type)
        {
            if (!mActorGroups.ContainsKey(type))
            {
                DLogger.Error($"ActorManager.GetActorGroup() : [{type}] 액터 타입의 키를 찾을 수 없습니다!");
                return null;
            }
            return mActorGroups[type];
        }

        /// <summary>
        /// 팀 인덱스로 팀 플레이어 리스트 가져오는 함수
        /// </summary>
        /// <param name="team"></param>
        /// <returns></returns>
        public List<GameActor> GetTeamPlayerList(int team)
        {
            var teamPlayerList = new List<GameActor>();

            // 지정된 플레이어가 존재하지 않으면 생존한 다른 플레이어로 대체
            var players = GetActorGroup(ActorType.Player);
            if (players.IsAny())
            {
                foreach (var player in players)
                {
                    if (player is BattlePlayer battlePlayer)
                    {
                        if (battlePlayer.Team == team)
                        {
                            teamPlayerList.Add(battlePlayer);
                        }
                    }
                }
            }
            return teamPlayerList;
        }

        /// <summary>
        /// 팀 인덱스로 팀 플레이어 리스트 가져오는 함수
        /// </summary>
        /// <param name="team"></param>
        /// <returns></returns>
        public int GetTotalTeamCount()
        {
            var teamNumberList = new List<int>();

            // 지정된 플레이어가 존재하지 않으면 생존한 다른 플레이어로 대체
            var players = GetActorGroup(ActorType.Player);
            if (players.IsAny())
            {
                foreach (var player in players)
                {
                    if (player is BattlePlayer battlePlayer)
                    {
                        if(teamNumberList.Contains(battlePlayer.Team))
                        {
                            teamNumberList.Add(battlePlayer.Team);
                        }
                    }
                }
            }
            return teamNumberList.Count;
        }

        /// <summary>
        /// 현재 마을에 NPC가 있다면 리턴
        /// </summary>
        /// <param name="npcType"></param>
        /// <returns></returns>
        //public LobbyNPC GetNPCActor(NPCType npcType)
        //{
        //    // NPC 액터는 개체수가 많지않아 그냥 루프 돌림
        //    var npcActors = GetActorGroup(ActorType.Npc).GetEnumerator();
        //    while (npcActors.MoveNext())
        //    {
        //        LobbyNPC npcActor = npcActors.Current as LobbyNPC;
        //        if (npcActor.NPCType == npcType)
        //        {
        //            return npcActor;
        //        }
        //    }
        //    DLogger.Warning($"ActorManager.GetNPCActor() : [{npcType}] NPC actor scene not find!");
        //    return null;
        //}

        /// <summary>
        /// 배틀모드 옵저버 플레이어 uid 리스트 가져오기
        /// </summary>
        public List<ulong> GetAllPlayerUID()
        {
            var uids = new List<ulong>();

            // 지정된 플레이어가 존재하지 않으면 생존한 다른 플레이어로 대체
            var players = GetActorGroup(ActorType.Player);
            if (players.IsAny())
            {
                foreach (var player in players)
                {
                    if (player is BattlePlayer battlePlayer)
                    {
                        if (battlePlayer.IsActive() && battlePlayer.IsMainPlayer() == false)
                        {
                            uids.Add(battlePlayer.UUID);
                        }
                    }
                }
            }
            return uids;
        }

        /// <summary>
        /// 다음 순번 플레이어에게 메인플레이어 자동 승계처리
        /// </summary>
        /// <param name="actor"></param>
        public BattlePlayer GetObserverPlayer(ulong uid)
        {
            BattlePlayer observerPlayer = GetActorByUniqID(uid) as BattlePlayer;
            if (observerPlayer == null)
            {
                // 지정된 플레이어가 존재하지 않으면 생존한 다른 플레이어로 대체
                var players = GetActorGroup(ActorType.Player);
                if (players.IsAny())
                {
                    foreach (var player in players)
                    {
                        if (player is BattlePlayer battlePlayer)
                        {
                            if (battlePlayer.IsActive() && battlePlayer.IsMainPlayer() == false)
                            {
                                observerPlayer = battlePlayer;
                                break;
                            }
                        }
                    }
                }
            }
            return observerPlayer;

            //var enumerator = GetActorTeam(actor.Team).GetEnumerator();
            //while (enumerator.MoveNext())
            //{
            //    BattlePlayer player = enumerator.Current as BattlePlayer;
            //    if (player != null && player.IsActive())
            //    {
            //        //player.IsMainPlayer = true;
            //        BrodCastEvent<PlayerChangeBrodCast>(player);
            //        return;
            //    }
            //}
        }

        /// <summary>
        /// 이 액터가 적군인지 체크 함수
        /// </summary>
        /// <param name="actor"></param>
        /// <returns></returns>
        public bool IsEnemy(int teamIndex)
        {
            if(MainPlayer == null)
            {
                return true;
            }

            return MainPlayer.Team != teamIndex;
        }

        /// <summary>
        /// 장면에 등록된 모든액터에 액터 이벤트를 중계
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public void BrodcastActorEvent<T>() where T : UnityEvent
        {
            foreach (var pair in mActors)
            {
                if (pair.Value != null && pair.Value.GetEvent<T>() != null)
                {
                    pair.Value.GetEvent<T>().Invoke();
                }
            } 
        }

        /// <summary>
        /// 장면 이벤트 리스너 얻기
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T GetBrodCast<T>() where T : UnityEventBase
        {
            if (!mBrodCasts.ContainsKey(typeof(T)))
            {
                return null;
            }
            return mBrodCasts[typeof(T)] as T;
        }

        /// <summary>
        /// 장면 액터중 리스너에 등록된 액터에게 이벤트를 중계한다
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="actor"></param>
        /// <param name="args"></param>
        public static void BrodCastEvent<T>(GameActor actor, params object[] args) where T : UnityEventBase
        {
            if (Instance == null || 
                Instance.mActorGroups == null ||
                Instance.mEvents == null)
            {
                return;
            }
            // 액터 사망 중계 이벤트

            T evt = Instance.mEvents.GetEvent<T>();
            var method = evt.GetType().GetMethod("Invoke");
            object[] parameters = new object[] { actor }.Concat(args).ToArray();
            method?.Invoke(evt, parameters);
        }

        /// <summary>
        /// 장면 액터중 리스너에 등록된 액터에게 이벤트를 중계한다
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="actorID"></param>
        public static void BrodCastEventActorID<T>(int actorID) where T : UnityEventBase
        {
            if (Instance == null ||
                Instance.mActorGroups == null)
            {
                return;
            }
            GameActor actor = Instance.GetActor(actorID);
            if (actor != null)
            {
                BrodCastEvent<T>(actor);
            }
        }

        /// <summary>
        /// 스폰 시킬 몬스터 카운트 리셋
        /// </summary>
        public void ResetMonsterCount()
        {
            mSpawnMonsterCount = 0;
        }

        /// <summary>
        /// 스폰 시킬 몬스터 갯수 설정
        /// </summary>
        /// <param name="count"></param>
        public void SetMonsterCount(int count)
        {
            mSpawnMonsterCount += count;
        }

        /// <summary>
        /// 몬스터 죽었을 경우 카운트 감소
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="actor"></param>
        public void RemoveMonsterCount(int groupID, GameActor actor)
        {
            // 그룹ID 유효성 검사
            if (groupID > 0)
            {
                // TODO : 코드 리뉴얼 주석 처리 (중요)

                mSpawnMonsterCount -= 1;
                //// MobSpawnEvent 에 몬스터 사망 정보 보내기
                //EventManager.Instance.SendMonsterDeadToMobSpawnEvent();
                //// Count Dead Trigger 를 위한 몬스터 사망 정보 보내기
                //EventManager.Instance.ReduceMonsterCount(groupID);

                //// 클리어 타입 비교해서 보스 클리어 타입이면 체크
                //if (LevelManager.Instance.mCurrentClearType == GameClearType.BossClear)
                //{
                //    if (actor.Index == LevelManager.Instance.mStageBossID)
                //    {
                //        LevelManager.Instance.KillAllMonster();
                //        LevelManager.Instance.SetGameEnd();
                //    }
                //}
                //else
                {
                    if (mSpawnMonsterCount <= 0)
                    {
                        //LevelManager.Instance.SetGameEnd();
                    }
                }
            }
        }
    }
}