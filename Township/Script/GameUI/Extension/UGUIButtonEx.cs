using GameLogic.Management;
using GameLogic.Message;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
    public class UGUIButtonEx : Button
    {
        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            if (!IsActive() || !IsInteractable())
                return;

            base.OnPointerClick(eventData);
            UIManager.Instance.GetOrAddEvent<UIFarmInfoCloseMessage>()?.Invoke();
        }

        public override void OnSubmit(BaseEventData eventData)
        {
            if (!IsActive() || !IsInteractable())
                return;

            base.OnSubmit(eventData);
            UIManager.Instance.GetOrAddEvent<UIFarmInfoCloseMessage>()?.Invoke();
        }
    }
}
