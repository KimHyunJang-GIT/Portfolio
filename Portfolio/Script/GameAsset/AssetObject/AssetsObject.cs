using UnityEngine;

namespace Portfolio.Bundle
{
    public class AssetsObject
    {
        protected string mCategory = null;

        public AssetsObject(string cartegory)
        {
            mCategory = cartegory;
        }

        public virtual void Unload(bool unloadAllLoadedObjects)
        {
        }

        public virtual void Unload(string assetName)
        {
        }

        public virtual Object LoadAsset(string assetName, System.Type systemTypeInstance)
        {
            return null;
        }        
    }
}
