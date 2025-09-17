using GameLogic.Types;
using GameLogic.Datas;
using GameLogic.SceneManagement;

/// <summary>
/// 로그인 화면
/// </summary>
public class UIFullLogin : UIBase
{
    /// <summary>
    /// '플레이' 또는 '계정 로그인' 버튼 클릭 시 호출되는 이벤트
    /// </summary>
    public void OnAccountLoginClick()
    {
        LoadLobbyScene();
    }

    /// <summary>
    /// 로비 씬으로 전환 처리
    /// </summary>
    private void LoadLobbyScene()
    {
        // Scene 전환 정보 설정
        SceneData sceneData = new SceneData
        {
            sceneName = "LobbyScene"
        };

        // 씬 전환 실행 (씬 이름, 전환 데이터, 완료 시 현재 UI 닫기)
        GameSceneManager.Instance.ChangeTargetScene(GameSceneType.LobbyScene, sceneData, Close);
    }
}
