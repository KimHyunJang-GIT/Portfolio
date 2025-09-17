using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkinController : MonoBehaviour
{
    [SerializeField] private Renderer[] mSkinRenderers = null;

    private void Awake()
    {
        if (mSkinRenderers != null && mSkinRenderers.Length > 0)
        {
            for (int i = 0; i< mSkinRenderers.Length; ++i)
            {
                var renderer = mSkinRenderers[i];
                if (renderer != null)
                {   
                    renderer.gameObject.SetActive(false);
                }
            }

            mSkinRenderers[Random.Range(0, mSkinRenderers.Length)].gameObject.SetActive(true);
        }
    }
}
