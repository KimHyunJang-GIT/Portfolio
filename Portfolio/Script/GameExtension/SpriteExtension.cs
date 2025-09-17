using UnityEngine;

namespace Portfolio.Extension
{
    /// <summary>
    /// Sprite 확장 클래스
    /// </summary>
    public static class SpriteExtensions
    {
        /// <summary>
        /// 컬러설정
        /// </summary>
        /// <param name="go"></param>
        /// <param name="color"></param>
        public static void SetSpriteColor(this GameObject go, Color color)
        {
            if (go == null)
            {
                return;
            }

            SpriteRenderer spriteRenderer = null;
            for (int i = 0; i < go.transform.childCount; ++i)
            {
                var obj = go.transform.GetChild(i);
                if (obj == null || !obj.gameObject.activeSelf)
                {
                    continue;
                }
                // 이미지 컬러 교체
                spriteRenderer = obj.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = color;
                }
            }
        }

        /// <summary>
        /// SortingOrder 설정
        /// </summary>
        /// <param name="go"></param>
        public static void SetSortingOrder(this GameObject go, int sortingOrder)
        {
            if (go == null)
            {
                return;
            }

            var spriteRenderers = go.GetComponentsInChildren<SpriteRenderer>();
            if (spriteRenderers != null)
            {
                foreach (var sprite in spriteRenderers)
                {
                    if (sprite != null)
                        sprite.sortingOrder = sortingOrder;
                }
            }
        }

        /// <summary>
        /// SortingOrder 설정
        /// </summary>
        /// <param name="go"></param>
        public static void SetSortingOrder(this Renderer[] renderer, int sortingOrder)
        {
            if (!renderer.IsNullOrEmpty())
            {
                foreach (var sprite in renderer)
                {
                    if (sprite != null)
                        sprite.sortingOrder = sortingOrder;
                }
            }

        }
        /// <summary>
        /// 기본 SortingOrder에 합산
        /// </summary>
        /// <param name="go"></param>
        public static void SetSortingOrder(this Renderer[] renderer, int[] orders, int sorting)
        {
            if (!renderer.IsNullOrEmpty())
            {
                for (int i = 0; i < renderer.Length; ++i)
                {
                    if (renderer[i] != null)
                        renderer[i].sortingOrder = orders[i] + sorting;
                }
            }
        }

        /// <summary>
        /// 렌더러 sortingLayerID 설정
        /// </summary>
        /// <param name="go"></param>
        public static void SetSortingLayer(this Renderer[] renderer, int sortingLayerID)
        {
            if (!renderer.IsNullOrEmpty())
            {
                for (int i = 0; i < renderer.Length; ++i)
                {
                    if (renderer[i] != null)
                        renderer[i].sortingLayerID = sortingLayerID;
                }
            }
        }

    }
}