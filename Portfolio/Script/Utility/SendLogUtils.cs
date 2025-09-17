using System.Collections;
using System.Collections.Generic;

using UnityEngine;

namespace Portfolio.Utils
{
    public static class SendLogUtil
    {
        //Title
        public const string TITLE_ACCOUNT = "Account";
        public const string TITLE_STAR_GET = "StarGet";
        public const string TITLE_STAR_USE = "StarUse";
        public const string TITLE_SKILLUSE = "SkillUse";
        public const string TITLE_STAGE = "Stage";
        public const string TITLE_MAIL = "Mail";
        public const string TITLE_QUEST = "Quest";
        public const string TITLE_ATTEND = "Attend";        
        public const string TITLE_GOLD_USE = "GoldUse";
        public const string TITLE_GOLD_GET = "GoldGet";
        public const string TITLE_HEART_USE = "HeartUse";
        public const string TITLE_HEART_SEND = "HeartSend";
        public const string TITLE_HEART_GET = "HeartGet";
        public const string TITLE_DIAMOND_USE = "DiamondUse";
        public const string TITLE_TURN_REMAIN = "TurnRemain";
        public const string TITLE_AD = "Ad";
        public const string TITLE_GameRestore = "GameRestore";  // 크래시난 게임 이어하기
        public const string TITLE_CACHING_WRITE_EXCEPTION = "CachingWriteException";

        // 장애 로그
        public const string TITLE_C_START = "A00_Start";                    // 시작하자마자 무조건 발사
        public const string TITLE_C_CHECKONLINE = "A10_CheckOnline";        // 통신체크해서 온라인 판단되면 발사.
        public const string TITLE_C_CHECKOFFFLINE = "A11_CheckOffline";     // 통신 체크해서 오프라인 판단되면 발사.
        public const string TITLE_C_PUSH_INIT = "A12_PushInit";             // 푸시 매니저 초기화
        public const string TITLE_C_APPSFLYER_INIT = "A13_AppsflyerInit";   // 앱스플라이어 초기화
        public const string TITLE_C_CSV_LOAD = "A14_csvLoad";               // 테이블 로드
        public const string TITLE_C_FONT_LOAD = "A15_FontLoad";             // 폰트 로드
        public const string TITLE_C_LOCAL_SAVE_INIT = " A16_LocalSaveInit"; // 로컬 세이브파일 초기화, 로드
        public const string TITLE_C_ACCOUNTMANAGER_INIT = "A17_AccountManagerInit";  // 게임 어카운트 매니저 초기화
        public const string TITLE_C_ADCALL = "A20_AdCall";                  // 기동시 모펍 호출
        public const string TITLE_C_GP = "A30_Gp";                          // 지프레스토 호출 후 발사
        public const string TITLE_C_LOGINSCENE = "A38_LoginScene";          // 로그인 씬
        public const string TITLE_C_LOADINGSCENE = "A39_LoadingScene0";     // 잠깐동안 로딩화면을 출력
        public const string TITLE_C_LOGINVIEW = "A40_LoginView";            // 로그인 화면 출력시
        public const string TITLE_C_LOGINTAB = "A41_LoginTab";              // 플레이 버튼 누를 때 (게임 시작 시)
        public const string TITLE_C_LOGINTABSNS = "A42_LoginTabSNS";        // SNS 로그인 버튼 누를 때 (게임 시작 시)
        public const string TITLE_C_CHECKAWS = "A50_CheckAWS";              // Aws응답 받으면 발사.
        public const string TITLE_C_DOWNLOAD = "A51_Download";              // 추가 다운로드 체크 시 발사
        public const string TITLE_C_LOADINGSTART = "A52_LoadingStart";      // 리소스 로딩 시작 시
        public const string TITLE_C_LOADINGEND = "A53_LoadingEnd";          // 리소스 로딩 끝날 때
        public const string TITLE_C_LOBBYVIEW = "A58_LobbyView";            // 로비화면 출력시(기동 후 게임 대기상태 들어갈 때)
        public const string TITLE_C_ADLOADING = "A59_AdLoading";            // 기동 중 광고 로딩 시작 (최초 로딩 1건만)
        public const string TITLE_RETURNCHK = "A591_ReturnChk";             // 휴면복귀 체크
        public const string TITLE_ATTENDANCECHK = "A592_AttendanceChk";     // 출석보상 체크
        public const string TITLE_NOTICECHK = "A593_NoticeChk";             // 알림판 체크
        public const string TITLE_CHALLENGECHK = "A596_ChallengeChk";       // 챌린지모드 시작안내 체크
        public const string TITLE_DISKCHK = "A597_DiskChk";                 // 디스크용량 체크
        public const string TITLE_UNLIMITEDHEARTCHK = "A598_UnlimitedHeartChk"; // 무제한하트 바로적용 체크 (v1.10.0~)
        public const string TITLE_CONTINUECHK = "A599_ContinueChk";         // 크래시이어하기 체크
        public const string TITLE_C_T_START = "A60_T_Start";                // 첫 튜토리얼 시작시
        public const string TITLE_C_EXP0_STARTTAB = "A70_Exp0StartTab";     // Exp=0인 상태에서 게임 시작 버튼 누를 때
        public const string TITLE_C_STAGE_DATA = "A711_stage";              // 스테이지 정보 가져오기
        public const string TITLE_C_STAGEMAP_DATA = "A712_stageMap";        // 스테이지 맵 정보 가져오기
        public const string TITLE_C_PUZZLE_UI = "A713_puzzleUi";            // 퍼즐 스크린 UI 가져오기
        public const string TITLE_C_PHASE_SCROLLER = "A714_phaseScroll";    // 페이즈 스크롤러 가져오기
        public const string TITLE_C_PUZZLE_CAMERA = "A715_cam";             // 퍼즐 카메라 이벤트 호출
        public const string TITLE_C_CONTINUE_INIT = "A716_continue";        // 계속하기 횟수 초기화
        public const string TITLE_C_LIMIT_SET = "A717_limitSet";            // 제한 카운트 설정
        public const string TITLE_C_PHASEBOARD_SCORE = "A718_phaseBoardScore";// 페이즈 보드 스코어점수에 등록
        public const string TITLE_C_PHASEBOARD_GEN = "A719_phaseBoardGen";  // 페이즈 보드 생성 및 등록
        public const string TITLE_C_PHASEBOARD_ADJUST = "A720_phaseBoardAdjust";// 페이즈 보드 위지 조정
        public const string TITLE_C_GAMESTATE_INIT = "A721_gameInfoInit";   // 게임 정보 초기화
        public const string TITLE_C_PHASE_SET = "A722_phaseSet";            // 페이즈 정보 갱신
        public const string TITLE_C_MISSIONBLOCK_INIT = "A723_missionInit";// 미션 블록 초기화
        public const string TITLE_C_PUZZLESCREEN_INIT = "A724_puzzleScreen";// 퍼즐 스크린 초기화
        public const string TITLE_C_MISSIONALARM_POPUP = "A725_missionPopup";// 미션 알람 팝업 출력
        public const string TITLE_C_EXP1_GAMEREADY = "A731_Exp1GameReady";  // Exp=1인 상태에서 게임 준비
        public const string TITLE_C_EXP1_WIN = "A732_Exp1Win";              // Exp=1인 상태에서 게임 승리/패배
        public const string TITLE_C_EXP1_RESULT = "A733_Exp1Result";        // Exp=1인 상태에서 게임 결과창 출력 (서버 응답 수신 시점)
        public const string TITLE_C_EXP1_STARTTAB = "A80_Exp1StartTab";     // Exp=1인 상태에서 게임 시작
        public const string TITLE_C_EXP2_GAMEREADY = "A831_Exp2GameReady";  // Exp=1인 상태에서 게임 준비
        public const string TITLE_C_EXP2_WIN = "A832_Exp2Win";              // Exp=1인 상태에서 게임 승리/패배
        public const string TITLE_C_EXP2_RESULT = "A833_Exp2Result";        // Exp=1인 상태에서 게임 결과창 출력 (서버 응답 수신 시점)
        public const string TITLE_C_STAGE3_START = "A840_Stage3Start";      // Stage3 시작
        public const string TITLE_C_STAGE5_START = "A841_Stage5Start";      // Stage5 시작
        public const string TITLE_C_CRASHREPORT = "C01_crash_report";       // 크래시 발생시 씬 이름을 파람 네임으로 해서 발송
        public const string TITLE_C_STARTCRASHREPORT = "C02_startcrash_report";// 크래시 발생시 씬 이름을 파람 네임으로 해서 발송
        public const string TITLE_C_STAGEREADYCRASH = "C03_StageReadyCrash";// 스테이지 스타트시 크래시
        public const string TITLE_C_IOS_AD_PERMIT = "C11_IOS_AdPermit";     // 스테이지 스타트시 크래시
        public const string TITLE_C_IOS_AD_PERMIT_YES = "C12_IOS_AdPermit_yes";// 스테이지 스타트시 크래시
        public const string TITLE_C_IOS_AD_PERMIT_NO = "C13_IOS_AdPermit_no";  // 스테이지 스타트시 크래시
        public const string TITLE_AD_BOMB = "Ad_Bomb";                      // 광고 시청 후 사전 아이템 불 폭탄 획득
        public const string TITLE_AD_HEART = "Ad_Heart";                    //  광고 시청 후 하트 획득
        public const string TITLE_AD_CONTINUE = "Ad_Continue";              // 광고 시청 후 이어하기 5회 추가
        public const string TITLE_AD_TRADE = "Ad_Trade";                    // 광고 시청 후 무역 보상 획득(보글보글만)
        public const string TITLE_AD_EVENT = "Ad_Event";                    // 이벤트 창에서 광고 시청 후 보상 획득
        public const string TITLE_AD_DEBUFF = "Ad_Debuff";                  // 광고 시청 후 미니룬 상태이상 회복
        public const string TITLE_AD_RESULTX2 = "Ad_ResultX2";              // 레츠코, 페코, 샤쿠레루만 적용(보글없음)

        //Param
        public const string PARAM_NEW = "New";
        public const string PARAM_GOOGLE_LOGIN = "GoogleLogin";
        public const string PARAM_IOS_LOGIN = "IosLogin";
        public const string PARAM_FACEBOOK_LOGIN = "FacebookLogin";
        public const string PARAM_RETSUKOID_LOGIN = "RetsukoIdLogin";
        public const string PARAM_QUEST = "Quest";
        public const string PARAM_MAIL = "Mail";
        public const string PARAM_CONTINUE = "Continue";
        public const string PARAM_MAIN = "Main";
        public const string PARAM_SPECIAL = "Special";
        public const string PARAM_PACKAGE = "Package";
        public const string PARAM_ADREMOVE = "AdRemove";
        public const string PARAM_BOOSTERITEM = "BoosterItem";
        public const string PARAM_THEME_PURCHASE = "ThemePurchase";
        public const string PARAM_THEME_CHANGE = "ThemeChange";
        public const string PARAM_GACHA = "Gacha";
        public const string PARAM_GET = "Get";
        public const string PARAM_USE = "Use ";
        public const string PARAM_VIEW = "View";
        public const string PARAM_HEART = "Heart";
        public const string PARAM_GOLD = "Gold";
        public const string PARAM_ONCE_COMPLETE = "OnceComplete";
        public const string PARAM_DAILY_COMPLETE = "DailyComplete";
        public const string PARAM_CHANGE = "Change";
        public const string PARAM_STAGEID = "StageID";
        public const string PARAM_ATTEND = "Attend";
        public const string PARAM_DAY = "Day";
        public const string PARAM_SHOP = "Shop";
        public const string PARAM_SHOPID = "ShopID";
        public const string PARAM_SEND = "Send";
        public const string PARAM_FRIEND = "Friend";
        public const string PARAM_STAGE = "Stage";
        public const string PARAM_CONTINUE_COUNT = "ContinueCount";
        public const string PARAM_WIN = "Win";
        public const string PARAM_LOSE = "Lose";
        public const string PARAM_QUESTID = "QuestID";
        public const string PARAM_EVENT = "Event";
        public const string PARAM_TURN_REMAIN = "Turn_Remain";
        public const string PARAM_COUPON = "Coupon";
        public const string PARAM_SKILLITEM_USE = "SkillItem_Index";
        public const string PARAM_AD_STATE = "AdState";
        public const string PARAM_AD_TYPE = "AdType";
        public const string PARAM_AD_ID = "AdID";
        public const string PARAM_COUNT = "Count";
        public const string PARAM_START = "Start";
        public const string PARAM_REQUIRE = "require";
        public const string PARAM_ACQUIRE = "acquire";
        public const string PARAM_LEVELUP = "levelup";
        public const string PARAM_IMMEDIATELY = "immediately";
        public const string PARAM_BUILD = "build";
        public const string PARAM_SCENE = "Scene";
        public const string PARAM_MSG = "Msg";
        public const string PARAM_RAID = "Raid";

        // Appsflyer Log
        public const string AF_AD_R = "AD_R_";
        public const string AF_STAGE = "Stage_";
        public const string AF_PURCHASE_YES = "Purchase_yes";
        public const string AF_ATTEND_D = "Attend_D";
    }
}
