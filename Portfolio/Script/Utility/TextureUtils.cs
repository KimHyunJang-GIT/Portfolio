using System;
using UnityEngine;

namespace Portfolio.Utils
{
    /// <summary>
    /// 텍스쳐 유틸리티 클래스 
    /// </summary>
    public class TexturesUtils
    {
        /// <summary>
        /// 두 텍스쳐를 하나로 병합한다.
        /// </summary>
        /// <param name="src"></param>
        /// <param name="dest"></param>
        /// <param name="startX"></param>
        /// <param name="startY"></param>
        /// <returns></returns>
        public static Texture2D MergeTextures(Texture2D src, Texture2D dest, int startX, int startY)
        {
            if (src == null || dest == null)
            {
                DLogger.Error("TexturesUtils.MergeTextures() : 타겟 이미지 소스가 널입니다!");
                return null;
            }

            Texture2D newTex = new Texture2D(src.width, src.height, src.format, false);
            for (int x = 0; x < src.width; x++)
            {
                for (int y = 0; y < src.height; y++)
                {
                    if (x >= startX && y >= startY && x < dest.width && y < dest.height)
                    {
                        Color bgColor = src.GetPixel(x, y);
                        Color wmColor = dest.GetPixel(x - startX, y - startY);

                        Color final_color = Color.Lerp(bgColor, wmColor, wmColor.a / 1.0f);

                        newTex.SetPixel(x, y, final_color);
                    }
                    else
                        newTex.SetPixel(x, y, src.GetPixel(x, y));
                }
            }
            newTex.Apply();
            return newTex;
        }
    }
}
