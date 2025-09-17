using UnityEngine;
using UnityEngine.Events;

using System;
using System.Collections;

namespace GameCore.Pattern
{
    /// <summary>
    /// 싱글톤 클래스
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class Singleton<T> where T : class, new()
    {
        private static T instance = null;
        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new T();
                }
                return instance;
            }
        }

        public static bool IsInstance()
        {
            return instance != null;
        }
    }

    /// <summary>
    /// MonoBehaviour 클래스를 상속받은 영구적인 인스턴스를 생성
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        private static WeakReference container = null;
        private static WeakReference instance = null;

        public static T Instance
        {
            get
            {
                GameObject go;

                // 기존에 생성된 인스턴스가 있다면 반환
                if (container != null)
                {
                    go = container.Target as GameObject;
                    if (go != null)
                    {
                        return instance.Target as T;
                    }
                }

                // 현재 씬에 해당 인스턴스가 있는지 확인
                T component = FindFirstObjectByType(typeof(T)) as T;
                if (component == null)
                {
                    // 씬에 해당 인스턴스가 존재하지 않을 경우
                    go = new GameObject();
                    go.name = "_" + typeof(T).Name;
                    component = go.AddComponent(typeof(T)) as T;
                }

                go = component.gameObject;

                // 레퍼렌스 참조 설정
                container = new WeakReference(go, false);
                instance = new WeakReference(component, false);

                if (!component.IsDestroy())
                {
#if UNITY_EDITOR
                    // 에디터 상에서 플레이중이 아닐때 불리면 에러나는 현상 개선
                    if (Application.isPlaying)
                    {
                        DontDestroyOnLoad(go.transform.root.gameObject);
                    }
#else
                    DontDestroyOnLoad(go.transform.root.gameObject);
#endif
                }

                return component;
            }
        }

        public static bool IsInstance()
        {
            return instance != null;
        }

        /// <summary>
        /// 파생 클래스에서 삭제될 수 있는 상태인지 판단하는 커스텀 조건
        /// </summary>
        protected virtual bool IsDestroy()
        {
            return false;
        }

        #region 헬퍼 로직

        /// <summary>
        /// 타임 딜레이 코루틴
        /// </summary>
        /// <param name="delay"></param>
        /// <param name="callback"></param>
        public void DelayAction(float delay, UnityAction callback)
        {
            if (callback != null)
            {
                if (Mathf.Approximately(0f, delay))
                {
                    callback.Invoke();
                    return;
                }

                StartCoroutine(DelayCoroutine(new WaitForSeconds(delay), callback));
            }
        }

        /// <summary>
        /// 타임 딜레이 코루틴
        /// </summary>
        /// <param name="yieldInstruction"></param>
        /// <param name="callback"></param>
        public void DelayAction(YieldInstruction yieldInstruction, UnityAction callback)
        {
            if (callback != null)
            {
                StartCoroutine(DelayCoroutine(yieldInstruction, callback));
            }
        }

        /// <summary>
        /// 타임 딜레이 코루틴
        /// </summary>
        /// <param name="yieldInstruction"></param>
        /// <param name="callback"></param>
        /// <returns></returns>
        private IEnumerator DelayCoroutine(YieldInstruction yieldInstruction, UnityAction callback)
        {
            yield return yieldInstruction;
            callback.Invoke();
        }

        /// <summary>
        /// 타임 딜레이 코루틴
        /// </summary>
        /// <param name="delay"></param>
        /// <param name="callback"></param>
        public void RealTimeDelayAction(float delay, UnityAction callback)
        {
            if (callback != null)
            {
                if (Mathf.Approximately(0f, delay))
                {
                    callback.Invoke();
                    return;
                }

                StartCoroutine(RealTimeDelayCoroutine(new WaitForSecondsRealtime(delay), callback));
            }
        }

        /// <summary>
        /// 타임 딜레이 코루틴
        /// </summary>
        /// <param name="yieldInstruction"></param>
        /// <param name="callback"></param>
        public void RealTimeDelayAction(CustomYieldInstruction yieldInstruction, UnityAction callback)
        {
            if (callback != null)
            {
                StartCoroutine(RealTimeDelayCoroutine(yieldInstruction, callback));
            }
        }

        /// <summary>
        /// 타임 딜레이 코루틴
        /// </summary>
        /// <param name="yieldInstruction"></param>
        /// <param name="callback"></param>
        /// <returns></returns>
        private IEnumerator RealTimeDelayCoroutine(CustomYieldInstruction yieldInstruction, UnityAction callback)
        {
            yield return yieldInstruction;
            callback.Invoke();
        }

        #endregion
    }
}