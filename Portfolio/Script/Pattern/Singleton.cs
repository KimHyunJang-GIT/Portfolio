using UnityEngine;

//===============================================
// Singleton
//===============================================

namespace Portfolio.Pattern {

	public abstract class Singleton<T> where T : class, new()
	{
	    private static T instance = null;
	    public static T Instance
	    {
	        get {
	            if (instance == null)
	            {
                    instance = new T();
	            }

	            return instance;
	        }
	    }
	}

	//===============================================
	// Monobehaviour Singleton
	// 독립적인 인스턴스 객체를 생성한다.
	//===============================================

	public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
		private static T instance = null;

	    public static T Instance
	    {
	        get 
			{
				if (instance == null)
				{
					// 현재 씬에 해당 인스턴스가 있는지 확인
					T instance = FindAnyObjectByType(typeof(T)) as T;
					if (instance == null)
					{
                        // 씬에 해당 인스턴스가 존재하지 않을 경우
                        instance = new GameObject(typeof(T).Name).AddComponent(typeof(T)) as T;
					}
                }

                return instance;
	        }
	    }
	}
}