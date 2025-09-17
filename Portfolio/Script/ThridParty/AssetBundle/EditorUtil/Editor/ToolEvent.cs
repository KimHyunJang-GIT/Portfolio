using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace EditorTools
{
    public static class ToolEvent
    {
        public static bool IsMouseOn(Rect rect)
        {
            return rect.Contains(Event.current.mousePosition);
        }

        public static bool IsClick(Rect rect)
        {
            return Event.current.type == EventType.MouseDown && IsMouseOn(rect);
        }

        public static bool IsEnterPressed()
        {
            if (Event.current.isKey && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter))
                return true;
            else
                return false;
        }

        public static bool IsInputUnsignedNumber()
        {
            if(Event.current.isKey)
            {
                char inputChar = Event.current.character;
                if (inputChar < '0' || inputChar > '9')
                    return false;
            }

            return false;
        }

    }
}