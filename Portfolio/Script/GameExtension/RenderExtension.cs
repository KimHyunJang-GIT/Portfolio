using UnityEngine;
using System.Collections.Generic;

using Portfolio.Utils;

/// <summary>
/// 게임 렌더링 확장 클래스
/// </summary>

namespace Portfolio.Extension
{
    /// <summary>
    /// 렌더링 확장 클래스
    /// </summary>

    #region 렌더링 확장 클래스

    public static class RenderExtensions
    {
        /// <summary>
        /// 게임오브젝트에 존속된 Renderer의 RenderQueue 변경
        /// </summary>
        /// <param name="go"></param>
        /// <param name="renderQueue"></param>
        public static void SetRenderQueue(this GameObject go, int renderQueue)
        {
            var renderers = go.transform.GetComponentsInChildren<Renderer>();
            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; ++i)
                {
                    var materials = renderers[i].materials;
                    if (materials == null || materials.Length == 0) continue;
                    // 인스턴스 메터리얼에 렌더큐 설정
                    for (int j = 0; j < materials.Length; ++j)
                    {
                        if (materials[j] != null)
                            materials[j].renderQueue = renderQueue;
                    }
                }
            }
        }
        /// <summary>
        /// Color32(0-255) 구조체를 Color(0~1)구조체로 변환
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static Color ToColor(this Color32 from)
        {
            return new Color(from.r / 255f, from.g / 255f, from.b / 255f, from.a / 255f);
        }
    }

    #endregion


    /// <summary>
    /// 메터리얼 확장 클래스
    /// </summary>

    #region 메터리얼 확장 클래스

    public static class MaterialExtensions
    {      
        /// <summary>
        /// 메터리얼 셰이더 설정
        /// </summary>
        /// <param name="go"></param>
        /// <param name="shader"></param>
        /// <param name="characterTableID"></param>
        public static void SetMaterialShader(this GameObject go, Shader shader, int characterTableID)
        {
            if (shader == null) {
                DLogger.Error("MaterialExtension.SetMaterialShader() : Shader parameter is null!");
                return;
            }
            var renderer = go.transform.GetComponentsInChildren<SkinnedMeshRenderer>();
            for (int i = 0; i < renderer.Length; ++i)
            {
                if (renderer[i].material != null)
                {
                    if (renderer[i].material.shader.EqualShader(shader) == false)
                        renderer[i].material.shader = shader;
                }
            }
        }
        /// <summary>
        /// 주어진 셰이더로 메터리얼 교체
        /// </summary>
        /// <param name="materials"></param>
        /// <param name="shader"></param>
        public static void SetMaterialShader(this List<Material> materials, Shader shader)
        {
            if (materials.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < materials.Count; ++i)
            {
                if (materials[i] != null && materials[i].shader.Equals(shader) == false)
                    materials[i].shader = shader;
            }
        }
        /// <summary>
        /// Property명으로 셰이더 float 파라메터 설정
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="go"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public static void SetMaterialFloat<T>(this GameObject go, string name, float value) where T : Renderer
        {
            if (go == null || string.IsNullOrEmpty(name))
            {
                return;
            }
            var renderer = go.transform.GetComponentsInChildren<T>();
            for (int i = 0; i < renderer.Length; ++i)
            {
                var materials = renderer[i].materials;
                if (materials.IsNullOrEmpty())
                {
                    continue;
                }
                for (int j = 0; j < materials.Length; ++j)
                {
                    if (materials[j] != null && materials[j].HasProperty(name))
                        materials[j].SetFloat(name, value);
                }
            }
        }
        /// <summary>
        /// Property명으로 셰이더 float 파라메터 설정
        /// </summary>
        /// <param name="materials"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public static void SetMaterialFloat(this List<Material> materials, string name, float value)
        {
            if (materials.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < materials.Count; ++i)
            {
                if (materials[i] != null && materials[i].HasProperty(name))
                    materials[i].SetFloat(name, value);
            }
        }       
        /// <summary>
        /// PropertyID로 셰이더 float 파라메터 설정
        /// </summary>
        /// <param name="materials"></param>
        /// <param name="nameID"></param>
        /// <param name="value"></param>
        public static void SetMaterialFloat(this Material[] materials, int nameID, float value)
        {
            if (materials.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < materials.Length; ++i)
            {
                if (materials[i] != null && materials[i].HasProperty(nameID))
                    materials[i].SetFloat(nameID, value);
            }
        }
        /// <summary>
        /// PropertyID로 셰이더 float 파라메터 설정
        /// </summary>
        /// <param name="materials"></param>
        /// <param name="nameID"></param>
        /// <param name="value"></param>
        public static void SetMaterialFloat(this List<Material> materials, int nameID, float value)
        {
            if (materials.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < materials.Count; ++i)
            {
                if (materials[i] != null && materials[i].HasProperty(nameID))
                    materials[i].SetFloat(nameID, value);
            }
        }
        /// <summary>
        /// 셰이더 컬러 파라메터 변경
        /// </summary>
        /// <param name="materials"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public static void SetMaterialColor(this List<Material> materials, string name, Color value)
        {
            if (materials.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < materials.Count; ++i)
            {
                if (materials[i] != null && materials[i].HasProperty(name))
                    materials[i].SetColor(name, value);
            }
        }      
        /// <summary>
        /// 셰이더 조건 키워드 활성상태 변경
        /// </summary>
        /// <param name="materials"></param>
        /// <param name="keyword"></param>
        /// <param name="enable"></param>
        public static void SetMaterialKeyword(this List<Material> materials, string keyword, bool enable)
        {
            if (materials.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < materials.Count; ++i)
            {
                if (materials[i] == null || materials[i].IsKeywordEnabled(keyword) == enable)
                    continue;

                if (enable)
                    materials[i].EnableKeyword(keyword);
                else
                    materials[i].DisableKeyword(keyword);
            }
        }
        /// <summary>
        /// 동일한 셰이더인지 비교 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public static bool EqualShader(this Shader from, Shader to)
        {
            if (from == null || to == null)
            {
                return false;
            }
            if (ReferenceEquals(from, to))
            {
                return false;
            }
            return from.name.Equals(to.name);
        }
    }

    #endregion

    /// <summary>
    /// 파티클 확장 클래스
    /// </summary>

    #region 파티클 확장 클래스

    public static class ParticleExtensions
    {
        /// <summary>
        /// 파티클 시스템 플레이
        /// </summary>
        /// <param name="go"></param>
        /// <param name="withChildren">자식노드플레이</param>
        public static void PlayParticles(this GameObject go, bool withChildren)
        {
            var particles = go.GetComponentsInChildren<ParticleSystem>();
            if (!particles.IsNullOrEmpty())
            {
                foreach (var particle in particles)
                {
                    particle?.Play(withChildren);
                }
            }
        }

        /// <summary>
        /// 파티클 시스템 중단
        /// </summary>
        /// <param name="go"></param>
        /// <param name="withChildren">자식노드중단</param>
        public static void StopParticles(this GameObject go, bool withChildren)
        {
            var particles = go.GetComponentsInChildren<ParticleSystem>();
            if (!particles.IsNullOrEmpty())
            {
                foreach (var particle in particles)
                {
                    particle?.Stop(withChildren);
                }
            }
        }
    }

    #endregion //파티클 확장 클래스
}