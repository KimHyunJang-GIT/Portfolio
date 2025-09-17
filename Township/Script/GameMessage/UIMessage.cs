using UnityEngine;
using UnityEngine.Events;

namespace GameLogic.Message
{
    public class UIEscapeMessage : UnityEvent { }
    public class UIBuildStartButtonMessage : UnityEvent<bool> { }
    public class UIFarmInfoCloseMessage : UnityEvent { }
    public class UIPlantInfoCloseMessage : UnityEvent { }
    public class UILongPressArrowGaugeCloseMessage : UnityEvent { }

    public class UIMessage : MessageBase
    {

    }
}
