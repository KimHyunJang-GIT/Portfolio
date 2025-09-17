using System.Linq;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

using Portfolio.Utils;

/// <summary>
/// 게임로직 확장 클래스
/// </summary>

namespace Portfolio.Extension
{
    using Define;
    using Datas;

    #region Component 확장 클래스

    public static class ComponentExtensions
    {
        /// <summary>
        /// 주어진 컴포넌트 타입을 찾아(없으면 추가후) 건낸다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="go"></param>
        /// <returns></returns>
        public static T GetOrAddComponent<T>(this GameObject go) where T : Component
        {
            T component = go.GetComponent<T>();
            if (component == null)
            {
                component = go.AddComponent<T>();
            }
            return component;
        }

        /// <summary>
        /// 주어진 컴포넌트 타입을 찾고 만약 없으면 자식에서 찾는다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="go"></param>
        /// <returns></returns>
        public static T GetOrChildrenComponent<T>(this GameObject go) where T : Component
        {
            T component = go.GetComponent<T>();
            if (component == null)
            {
                component = go.GetComponentInChildren<T>();
            }
            return component;
        }

        /// <summary>
        /// 주어진 컴포넌트 타입을 찾아 소멸한다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="go"></param>
        /// <returns></returns>
        public static bool RemoveComponent<T>(this GameObject go) where T : Component
        {
            T component = go.GetComponent<T>();
            if (component == null)
            {
                return false;
            }
            MonoBehaviour.Destroy(component);
            return true;
        }

        /// <summary>
        /// 주어진 컴포넌트를 소멸한다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="go"></param>
        /// <returns></returns>
        public static bool RemoveComponent(this GameObject go, Component component)
        {
            if (component == null)
            {
                return false;
            }
            MonoBehaviour.Destroy(component);
            return true;
        }

        /// <summary>
        /// 주어진 컴포넌트 타입을 찾아(없으면 추가후) 건낸다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="go"></param>
        /// <returns></returns>
        public static bool RemoveComponentInChildren<T>(this GameObject go) where T : Component
        {
            T component = go.GetComponentInChildren<T>();
            if (component == null)
            {
                return false;
            }
            MonoBehaviour.Destroy(component);
            return true;
        }

        /// <summary>
        /// Component를 가진 자식 오브젝트 소멸처리
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="go"></param>
        public static void DestroyIncludeChildren<T>(this GameObject go) where T : Component
        {
            if (go == null)
            {
                return;
            }

            var components = go.GetComponentsInChildren<T>();
            if (components != null)
            {
                for (int i = 0; i < components.Length; ++i)
                {
                    if (components[i] != null)
                        GameObject.Destroy(components[i].gameObject);
                }
            }
        }

        /// <summary>
        /// 컴포넌트의 게임 오브젝트를 활성,비활성화 한다.
        /// </summary>
        /// <param name="com"></param>
        /// <param name="active"></param>
        public static void SetActiveSelf(this Component com, bool active)
        {
            if (com != null && com.gameObject != null)
            {
                com.gameObject.SetActiveSelf(active);
            }
        }

        /// <summary>
        /// 자기 자신 컴포넌트를 대상 오브젝트에 복사한다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="original"></param>
        /// <param name="destination"></param>
        /// <returns></returns>
        public static T CopyComponent<T>(this T original, GameObject destination) where T : Component
        {
            System.Type type = original.GetType();
            Component copy = destination.AddComponent(type);
            System.Reflection.FieldInfo[] fields = type.GetFields();
            foreach (System.Reflection.FieldInfo field in fields)
            {
                field.SetValue(copy, field.GetValue(original));
            }
            return copy as T;
        }
    }

    #endregion Component 확장 클래스

    /// <summary>
    /// Behaviour 확장 클래스
    /// </summary>

    #region Behaviour 확장 클래스

    public static class BehaviourExtensions
    {
        /// <summary>
        /// Behaviour 스크립트를 활성,비활성화 한다.
        /// </summary>
        /// <param name="behaviour"></param>
        /// <param name="enabled"></param>
        public static void SetEnableSelf(this Behaviour behaviour, bool enabled)
        {
            if (behaviour != null && behaviour.enabled != enabled)
            {
                behaviour.enabled = enabled;
            }
        }
    }

    #endregion Behaviour 확장 클래스

    /// <summary>
    /// 액터 상태효과 확장 클래스
    /// </summary>

    #region 상태효과 확장 클래스

    public static class AffectExtensions //StatusExtensions
    {
        /// <summary>
        /// 상태효과 레벨에 따른 밸류값 계산
        /// </summary>
        /// <param name="affectData"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        static public float GetValueLv(this AffectData affectData, int level)
        {
            float lv = (float)Mathf.Max(0, level - 1);
            // 음수 이면 영구적 지속
            return (affectData.baseValue + (affectData.levelValue * lv));
        }

        /// <summary>
        /// 상태효과 레벨에 따른 지속시간 계산
        /// </summary>
        /// <param name="affectData"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        static public float GetDurationLv(this AffectData affectData, int level)
        {
            // 음수 이면 영구적 지속
            if (affectData.baseDuration < 0f)
            {
                return float.MaxValue;
            }

            float lv = (float)Mathf.Max(0, level - 1);
            // 음수 이면 영구적 지속
            return (affectData.baseDuration + (affectData.levelDuration * lv));
        }
       
        /// <summary>
        /// 시전 중인 모든 상태이상 해제
        /// </summary>
        /// <param name="affectList"></param>
        static public void AllClear(this List<ActorAffect> affectList)
		{			
			if (affectList != null) {
				var cleanStatus = affectList.ToArray();
				for (int i = 0; i < cleanStatus.Length; ++i)
				{
					cleanStatus[i].StopCasting();
				}
				affectList.Clear();
			}
		}
        /// <summary>
        /// 상태이상 시전 가능 타입
        /// </summary>
        /// <param name="affectData"></param>
        /// <returns></returns>
        //static public CastingTargetType GetCastType(this AffectData affectData)
		//{
		//	CastingTargetType targetType = CastingTargetType.None;

		//	string targetStr = affectData.targetType;
		//	if (!string.IsNullOrEmpty(targetStr)) {
		//		// 모든 객체가 시전가능
		//		if (targetStr.Contains(CastingTargetType.Self.ToString()))
		//			targetType |= CastingTargetType.Self;		// 자신만 시전가능
		//		if (targetStr.Contains(CastingTargetType.Friendly.ToString()))
		//			targetType |= CastingTargetType.Friendly;	// 동료만 시전가능
		//		if (targetStr.Contains(CastingTargetType.Enemy.ToString()))
		//			targetType |= CastingTargetType.Enemy;		// 적군만 시전가능
		//		if (targetStr.Contains(CastingTargetType.All.ToString()))
		//			targetType |= CastingTargetType.All;
		//	}
		//	return targetType;
		//}       
	}

    #endregion

    /// <summary>
    /// 액터 스킬 확장 클래스
    /// </summary>

    #region 스킬 확장 클래스

    static public class SkillExtention
    {
        /// <summary>
        /// 스킬 레벨에 지정된 배열 데이터를 가져온다.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        static public T GetLvValue<T>(this T[] array, int level)
        {
            T value;
            if (array.GetValueTry(Mathf.Max(0, level - 1), out value) == false)
            {
                if (array.IsAny())
                {
                    value = array[0];
                }
                else
                {
                    value = default(T);
                }
            }
            return value;
        }
         

        /// <summary>
        /// 스킬 테이블 데이터에서 투사체 인덱스를 얻어온다
        /// </summary>
        /// <param name="skillData"></param>
        /// <param name="keyCount"></param>
        /// <returns></returns>
        //static public int GetProjectile(this SkillData2 skillData, int keyCount)
		//{
		//	if (!skillData.atkProjectileTID.IsValide())
        //  {
		//		return 0;
		//	}
		//	keyCount = Mathf.Min(skillData.atkProjectileTID.Length - 1, Mathf.Max(0, keyCount - 1));
		//	return skillData.atkProjectileTID[keyCount];
		//}
        
        /// <summary>
        /// 스킬 시전 가능거리(최소,최대)
        /// </summary>
        /// <param name="skillData"></param>
        /// <returns></returns>
        //static public float GetCastMaxRange(this SkillData2 skillData)
		//{
		//	if (skillData.castRange == null ||
		//		skillData.castRange.Length < 2)
		//		return 0.5f;
		//	return skillData.castRange[1];
		//}

        /// <summary>
        /// 스킬 공격 범위 정보를 얻어온다
        /// </summary>
        /// <param name="skillData"></param>
        /// <returns></returns>
        //static public List<KeyValuePair<int, SkillRangeData>> GetAtkRange(this SkillData2 skillData)
        //{
        //    if (!skillData.atkRangeID.IsValide())
        //    {
        //        return null;
        //    }

        //    int[] attackRange = skillData.atkRangeID;

        //    var atkRangeDatas = new List<KeyValuePair<int, SkillRangeData>>();
        //    for (int i = 0; i < attackRange.Length; ++i)
        //    {
        //        var atkRangeData = GameTableManager.Instance.GetNullableData<SkillRangeData>(attackRange[i]);
        //        if (!atkRangeData.HasValue)
        //        {
        //            DLogger.Error($"GameExtensions::GetAtkRange() : [{skillData.index}] 스킬 공격영역 정보오류!");
        //        }
        //        atkRangeDatas.Add(new KeyValuePair<int, SkillRangeData>(i, atkRangeData.Value));
        //    }
        //    return atkRangeDatas;
        //}
    }

    #endregion

    /// <summary>
    /// GameObject 확장 클래스
    /// </summary>

    #region GameObject 확장 클래스

    public static class GameObjectExtensions
    {
        /// <summary>
        /// GameObject의 설정된 layer를 변경
        /// </summary>
        /// <param name="target"> 변경할 오브젝트 </param>
        /// <param name="value"> layer 이름 </param>
        /// <param name="recursively"> 하위 오브젝트를 변경할 것인지 체크 </param>
        public static void SetLayer(this GameObject go, string value, bool recursively = false)
        {
            if (go == null || string.IsNullOrEmpty(value))
            {
                return;
            }
            int layer = LayerMask.NameToLayer(value);
            if (recursively == false)
            {
                go.layer = layer;
            }
            else
            {
                SetLayerRecursively(go.transform, layer);
            }
        }
        /// <summary>
        /// GameObject의 설정된 layer를 변경
        /// </summary>
        /// <param name="go"></param>
        /// <param name="layer"></param>
        /// <param name="recursively"></param>
        public static void SetLayer(this GameObject go, int layer, bool recursively = false)
        {
            if (go == null)
            {
                return;
            }
            if (recursively == false)
            {
                go.layer = layer;
            }
            else
            {
                SetLayerRecursively(go.transform, layer);
            }
        }
        /// <summary>
        /// 레이어 재귀호출 함수
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="value"> 변경 될 레이어 </param>
        private static void SetLayerRecursively(Transform transform, int value)
        {
            if (transform == null)
            {
                return;
            }
            transform.gameObject.layer = value;
            foreach (Transform child in transform)
            {
                SetLayerRecursively(child, value);
            }
        }
        /// <summary>
        /// 게임 오브젝트에 속한 T 타입의 컴포넌트 레이어를 설정
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="go"></param>
        /// <param name="layer"></param>
        public static void SetComponentLayer<T>(this GameObject go, int layer) where T : Component
        {
            if (go == null || go.activeSelf == false)
            {
                return;
            }
            var components = go.GetComponentsInChildren<T>();
            if (components != null && components.Length > 0)
            {
                for (int i = 0; i < components.Length; ++i)
                {
                    if (components[i] != null)
                        components[i].gameObject.layer = layer;
                }
            }
        }
        /// <summary>
        /// 인스턴스 이후 컴퍼넌트 가져오는 함수
        /// </summary>
        /// <typeparam name="T">가지고올 컴퍼넌트 타입</typeparam>
        /// <param name="resource">인스턴스할 리소스 오브젝트</param>
        /// <returns></returns>
        public static T CreateAfterGetComponent<T>(this GameObject resource) where T : MonoBehaviour
        {
            GameObject instance_obj = Object.Instantiate(resource);

            if (instance_obj == null)
                return null;

            return instance_obj.GetComponent<T>();
        }
        /// <summary>
        /// 주어진 장면파일의 루트노드중 해당태그로 설정된 첫번째 오브젝트를 찾는다
        /// </summary>
        /// <param name="loadedScene"></param>
        /// <param name="tag"></param>
        /// <returns></returns>       
        public static GameObject FindTagRootObject(this Scene loadedScene, string tag)
        {
            if (loadedScene == null || !loadedScene.IsValid())
            {
                return null;
            }
            // 로드된 장면의 루트노드 얻기
            var rootObjects = loadedScene.GetRootGameObjects();
            if (rootObjects != null && rootObjects.Length > 0)
            {
                for (int i = 0; i < rootObjects.Length; ++i)
                {
                    if (rootObjects[i] != null &&
                        rootObjects[i].tag.Equals(tag))
                        return rootObjects[i];
                }
            }
            return null;
        }
        /// <summary>
        /// 주어진 장면파일의 루트노드중 네임으로 오브젝트를 찾는다
        /// </summary>
        /// <param name="loadedScene"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static GameObject FindRootObject(this Scene loadedScene, string name)
        {
            if (loadedScene == null || !loadedScene.IsValid())
            {
                return null;
            }
            // 로드된 장면의 루트노드 얻기
            var rootObjects = loadedScene.GetRootGameObjects();
            if (rootObjects != null && rootObjects.Length > 0)
            {
                for (int i = 0; i < rootObjects.Length; ++i)
                {
                    if (rootObjects[i] != null &&
                        rootObjects[i].name.Equals(name))
                        return rootObjects[i];
                }
            }
            return null;
        }
        /// <summary>
        /// 오브젝트명으로 게임오브젝트 찾기 함수
        /// </summary>
        /// <param name="go"> 부모 오브젝트 </param>
        /// <param name="name">찾을 오브젝트 명</param>
        /// <param name="recursively"> 모든 하위 오브젝트 검사 </param>
        /// <returns></returns>
        public static GameObject FindChildGameObject(this GameObject go, string name, bool recursively = true)
        {
            if (go == null)
            {
                return null;
            }
            Transform transform = FindChildTransform(go.transform, name, recursively);
            if (transform == null)
            {
                return null;
            }
            return transform.gameObject;
        }
        /// <summary>
        /// 트랜스폼 찾기 함수
        /// </summary>
        /// <param name="transform"> 부모 오브젝트 </param>
        /// <param name="name"> 찾을 오브젝트 명 </param>
        /// <param name="recursively"> 모든 하위 오브젝트 검사 </param>
        /// <returns></returns>
		public static Transform FindChildTransform(this Transform transform, string name, bool recursively = true)
        {
            if (transform == null)
            {
                return null;
            }
            Transform findTransform = transform.Find(name);
            if (findTransform != null)
            {
                return findTransform;
            }
            if (recursively == true)
            {
                foreach (Transform child in transform)
                {
                    findTransform = FindChildRecursively(child, name);
                    if (findTransform != null)
                        return findTransform;
                }
            }
            return null;
        }
        /// <summary>
        /// 자식 노드 재귀 호출하여 오브젝트 찾기
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="nodeName"></param>
        /// <returns></returns>
        private static Transform FindChildRecursively(Transform transform, string nodeName)
        {
            Transform findTransfom = transform.Find(nodeName);
            if (findTransfom != null)
            {
                return findTransfom;
            }
            foreach (Transform child in transform)
            {
                findTransfom = FindChildRecursively(child, nodeName);

                if (findTransfom != null)
                    return findTransfom;
            }
            return null;
        }
        /// <summary>
        /// 자식 컴포넌트 찾기 함수
        /// </summary>
        /// <typeparam name="T">찾을 컴포넌트 타입</typeparam>
        /// <param name="go">부모 게임 오브젝트</param>
        /// <param name="name">찾을 컴포넌트 포함하는 오브젝트 명</param>
        /// <returns></returns>
        public static T FindChildComponent<T>(this GameObject go, string name, bool recursively = false) where T : Component
        {
            GameObject obj = FindChildGameObject(go, name, recursively);
            if (obj == null)
            {
                return null;
            }
            else
            {
                return obj.GetComponent<T>();
            }
        }
        /// <summary>
        /// 부모 설정 오브젝트를 설정
        /// </summary>
        /// <param name="go"></param>
        /// <param name="parent"></param>
        public static void SetParent(this GameObject go, Transform parent)
        {
            if (go == null)
            {
                return;
            }
            Transform owner = go.transform;
            owner.SetParent(parent);
            owner.localPosition = Vector3.zero;
            owner.localRotation = Quaternion.identity;
            owner.localScale = Vector3.one;
        }

        /// <summary>
        /// 오브젝트 활성/비활성 처리
        /// </summary>
        /// <param name="go"></param>
        /// <param name="active"></param>
        public static void SetActiveSelf(this GameObject go, bool active)
        {
            if (go != null && go.activeSelf != active)
            {
                go.SetActive(active);
            }            
        }

        /// <summary>
		/// 자식 오브젝트 활성/비활성 처리
		/// </summary>
		/// <param name="transform"> 부모 오브젝트 </param>
		/// <param name="active"></param>
        /// <param name="excludeName"></param>
        /// <returns></returns>
        public static void SetActiveChild(this Transform transform, bool active, string excludeName)
		{
            if (transform == null)
            {
                return;
            }
			for (int i = 0; i < transform.childCount; ++i)
            {			
				var childObject = transform.GetChild(i);
				if (childObject != null && !childObject.name.Contains(excludeName))
					childObject.gameObject.SetActive(active);
			}		
		}

        /// <summary>
		/// 특정한 이름의 자식 오브젝트 활성/비활성 처리
		/// </summary>
		/// <param name="transform"> 부모 오브젝트 </param>
		/// <param name="active"></param>
        /// <param name="childName"></param>
        /// <returns></returns>
        public static void SetActiveChildWithName(this Transform transform, bool active, string childName)
        {
            if (transform == null)
            {
                return;
            }
            for (int i = 0; i < transform.childCount; ++i)
            {
                var childObject = transform.GetChild(i);
                if (childObject != null && childObject.name.Contains(childName))
                {
                    childObject.gameObject.SetActive(active);
                    return;
                }
            }
        }

        /// <summary>
        /// 오브젝트 회전
        /// </summary>
        /// <param name="go"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="z"></param>
        public static void SetRotate(this GameObject go, float x, float y, float z)
        {
            if (go == null)
            {
                return;
            }
            go.transform.rotation = Quaternion.Euler(x, y, z);
        }
        /// <summary>
        /// 장면에서 주어진 태그에 해당되는 타입의 컴포넌트(오브젝트)를 찾아 건낸다
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tag"></param>
        /// <returns></returns>
        public static T GetLightWithTag<T>(string tag) where T : Object
		{
			// 현재 장면의 메인 라이트 설정
			GameObject go = GameObject.FindWithTag(tag);
			if (typeof(GameObject) == typeof(T))
            {
				return go as T;
			}
			else if (go != null)
            {
				return go.GetComponent<T>();
			}
			return null;
		}

        /// <summary>
        /// 이미 소멸된 게임오브젝트인지 체크
        /// </summary>
        /// <param name="gameObject">GameObject reference to check for destructedness</param>
        /// <returns>If the game object has been marked as destroyed by UnityEngine</returns>
        public static bool IsDestroyed(this GameObject gameObject)
        {
            // UnityEngine overloads the == opeator for the GameObject type
            // and returns null when the object has been destroyed, but 
            // actually the object is still there but has not been cleaned up yet
            // if we test both we can determine if the object has been destroyed.
            return (gameObject == null && !ReferenceEquals(gameObject, null));
        }

        /// <summary>
        /// DontRequireReceiver 타입 오브젝트 중계 메세지 처리
        /// </summary>
        /// <param name="gameObject"></param>
        /// <returns></returns>
        public static void BroadcastDontReceiverMessage(this GameObject gameObject, string methodName)
        {
            if (gameObject != null && gameObject.activeSelf)
            {
                gameObject.BroadcastMessage(methodName, SendMessageOptions.DontRequireReceiver);
            }            
        }
    }

    #endregion GameObject 확장 클래스

    /// <summary>
    /// Physics2D 확장 클래스
    /// </summary>

    #region Physics2D 확장 클래스
    public static partial class Physics2DExtension
    {
        /// <summary>
        /// 퍼즐 보드 픽킹 체크
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="layerName"></param>
        /// <returns></returns>
        public static RaycastHit2D[] RaycastAll(this Camera camera, string layerName)
        {
            if (camera == null)
            {
                return null;
            }

            int layerMask = (1 << LayerMask.NameToLayer(layerName));

            var ray = camera.ScreenPointToRay(Input.mousePosition);
            return Physics2D.RaycastAll(ray.origin, ray.direction, Mathf.Infinity, layerMask);         
        }
    }

    #endregion Physics2D 확장 클래스


    /// <summary>
    /// Animator 확장 클래스
    /// </summary>

    #region Animator 확장 클래스
    public static partial class AnimatorExtensions
    {
        /// <summary>
        /// 애니매이터 이벤트 값 인트형
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="layerName"></param>
        /// <returns></returns>
        public static void SetPlayEvent(this Animator animator, string name)
        {
            if (animator == null)
            {
                return;
            }

            animator.Play(name);
        }


        /// <summary>
        /// 애니매이터 이벤트 값 인트형
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="layerName"></param>
        /// <returns></returns>
        public static void SetIntegerEvent(this Animator animator, string name, int value)
        {
            if (animator == null)
            {
                return;
            }

            animator.SetInteger(name, value);
        }

        /// <summary>
        /// 애니매이터 이벤트 값 인트형
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="layerName"></param>
        /// <returns></returns>
        public static int GetIntegerEvent(this Animator animator, string name)
        {
            if (animator == null)
            {
                return -1;
            }

            return animator.GetInteger(name);
        }

        /// <summary>
        /// 애니매이터 이벤트 값 셋팅 불형
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="layerName"></param>
        /// <returns></returns>
        public static void SetBoolEvent(this Animator animator, string name, bool value)
        {
            if (animator == null)
            {
                return;
            }

            animator.SetBool(name, value);
        }

        /// <summary>
        /// 애니매이터 이벤트 값 셋팅 불형
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="layerName"></param>
        /// <returns></returns>
        public static void SetFloatEvent(this Animator animator, string name, float value)
        {
            if (animator == null)
            {
                return;
            }

            animator.SetFloat(name, value);
        }
    }

    #endregion Animator 확장 클래스

}