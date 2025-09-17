using System.Collections.Generic;

// Desc : 게임 데이터 열거체 선언

namespace Portfolio.Enumerate {

	// 게임 state 타입 (기존게임모드타입)
	public enum GameSceneType
	{
		None,
		SplashScene,	// 스플래쉬 씬  
		LoginScene,		// 로그인 씬
		PatchScene,     // 패치 씬
        LobbyScene,		// 로비 씬
	};
}
