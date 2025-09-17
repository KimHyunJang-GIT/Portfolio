using UnityEngine;

public class UIRoot : MonoBehaviour
{
    public static Transform mRoot;

    public void Awake()
    {
        mRoot = this.transform;
    }
}
