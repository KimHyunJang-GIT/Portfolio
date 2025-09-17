
public enum UILayerType
{
    Back,                   // 오브젝트에 붙는 UI(HP바, 대미지)
    Middle,                 // 팝업 및 전체 UI
    MiddleOfFront,          // 팝업 및 전체 UI보다 앞에 있어야 하는 UI(재화 표시 UI)
    Front,                  // 효과 UI(페이드 인, 아웃) 
    FrontOfFront,           // 시스템 에러 관련 표시 UI(효과 UI 중에서도 앞에 나오야 할 UI)
}