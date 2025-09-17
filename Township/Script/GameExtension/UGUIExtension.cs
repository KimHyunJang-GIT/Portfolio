using System.Resources;
using UnityEngine;

using UnityEngine.UI;

/// <summary>
/// UGUI 확장 클래스
/// </summary>

namespace GameLogic.Extension
{
    using Management;

    public static class UGUIExtensions
    {
        /// <summary>
        /// Text 컴포넌트의 string 설정합니다.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="str"></param>
        public static void SetText(this Text text, string str)
        {
            if (text == null) return;

            text.text = str;
        }

        /// <summary>
        /// Text 컴포넌트의 string 설정합니다.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="str"></param>
        public static void FillAmount(this Image image, float value)
        {
            if (image == null) return;

            image.fillAmount = value;
        }

        /// <summary>
        /// Image 이미지 삽입.
        /// </summary>
        /// <param name="image">대상 Image 컴포넌트</param>
        /// <param name="alpha">설정할 알파값 (0.0 ~ 1.0)</param>
        public static void SetSprite(this Image image, string spriteName)
        {
            if (image == null) return;

            image.sprite = ResourcesManager.Load<Sprite>(spriteName);
        }

        /// <summary>
        /// Image 이미지 삽입.
        /// </summary>
        /// <param name="image">대상 Image 컴포넌트</param>
        /// <param name="alpha">설정할 알파값 (0.0 ~ 1.0)</param>
        public static void SetSprite(this Image image, Sprite sprite)
        {
            if (image == null) return;

            image.sprite = sprite;
        }

        /// <summary>
        /// Image 컴포넌트의 알파(투명도)를 설정합니다.
        /// </summary>
        /// <param name="image">대상 Image 컴포넌트</param>
        /// <param name="alpha">설정할 알파값 (0.0 ~ 1.0)</param>
        public static void SetAlpha(this Image image, float alpha)
        {
            if (image == null) return;

            var color = image.color;
            color.a = Mathf.Clamp01(alpha);
            image.color = color;
        }

        /// <summary>
        /// Image 컴포넌트의 현재 알파(투명도) 값을 반환합니다.
        /// </summary>
        /// <param name="image">대상 Image 컴포넌트</param>
        /// <returns>알파값 (0.0 ~ 1.0)</returns>
        public static float GetAlpha(this Image image)
        {
            if (image == null) return 1.0f;

            return image.color.a;
        }
    }
}
