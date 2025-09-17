using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

namespace Portfolio.Define
{

    #region 카메라 액션 관련 이벤트 선언   

    public class CameraAnimationEndEvent : UnityEvent<bool> { }
    /// <summary>
    /// 카메라 줌 인 아웃 이벤트
    /// </summary>
    public class EndDisplayCameraEvent : UnityEvent { }
    /// <summary>
    ///  쉐이크 이벤트
    /// </summary>
    #endregion
}