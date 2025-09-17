using UnityEngine;
#if UNITY_EDITOR
    using UnityEditor;
#endif

namespace Portfolio.Utils
{
    public class DrawGizmos
    {
        /// <summary>
        /// 화면에 문자열을 출력한다
        /// </summary>
        /// <param name="worldPos"></param>
        /// <param name="text"></param>
        /// <param name="color"></param>
        //[System.Diagnostics.Conditional("UNITY_EDITOR")]
		public static void DrawString(Vector3 worldPos, string text, Color? color = null)
        {

#if UNITY_EDITOR

            UnityEditor.Handles.BeginGUI();

            var restoreColor = GUI.color;
            GUI.color = (color.HasValue) ? color.Value : Color.cyan;

            var view = UnityEditor.SceneView.currentDrawingSceneView;
            if (view == null)
                return;

            Vector3 screenPos = view.camera.WorldToScreenPoint(worldPos);

            if (screenPos.y < 0 || screenPos.y > Screen.height || screenPos.x < 0 || screenPos.x > Screen.width || screenPos.z < 0)
            {
                GUI.color = restoreColor;
                UnityEditor.Handles.EndGUI();
                return;
            }

            Vector2 size = GUI.skin.label.CalcSize(new GUIContent(text));
            GUI.Label(new Rect(screenPos.x - (size.x / 2), -screenPos.y + view.position.height + 4, size.x, size.y), text);
            GUI.color = restoreColor;
            UnityEditor.Handles.EndGUI();

#endif

        }
        /// <summary>
        /// 지정된 위치에 라인을 그린다
        /// </summary>
        /// <param name="position"></param>
        /// <param name="text"></param>
        /// <param name="outColor"></param>
        /// <param name="inColor"></param>
        /// <param name="thickness"></param>
        /// <param name="style"></param>
        //[System.Diagnostics.Conditional("UNITY_EDITOR")]
        public static void DrawOutline(Rect position, string text, Color outColor, Color inColor, float thickness = 1, GUIStyle style = null)
        {
#if UNITY_EDITOR

            GUIStyle backupStyle = style;
            if (style == null) style = new GUIStyle();
            style.normal.textColor = outColor;
            position.x -= thickness;
            GUI.Label(position, text, style);
            position.x += 2 * thickness;
            GUI.Label(position, text, style);
            position.x -= thickness;
            position.y -= thickness;
            GUI.Label(position, text, style);
            position.y += 2 * thickness;
            GUI.Label(position, text, style);
            position.y -= thickness;
            style.normal.textColor = inColor;
            GUI.Label(position, text, style);
            style = backupStyle;

#endif
        }
        /// <summary>
        /// 지정된 위치에 원형을 그린다
        /// </summary>
        /// <param name="center"></param>
        /// <param name="radius"></param>
        //[System.Diagnostics.Conditional("UNITY_EDITOR")]
		public static void DrawCircle(Vector3 center, float radius)
        {
#if UNITY_EDITOR

            Vector3 prevPos = center + new Vector3(radius, 0, 0);
			for (int i = 0; i < 30; i++) {
				float angle = (float)(i+1) / 30.0f * Mathf.PI * 2.0f;
				Vector3 newPos = center + new Vector3(Mathf.Cos(angle)*radius, 0, Mathf.Sin(angle)*radius);
				Gizmos.DrawLine(prevPos, newPos);
				prevPos = newPos;
			}

#endif
        }
	}
}
