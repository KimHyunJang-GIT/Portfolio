using System.Collections.Generic;


namespace Portfolio.Bundle
{
    using Extension;
    #region 번들 타입

    public enum BundleType
    {
        NONE = 0,
        SOUND,
        UIPREFAB,
        TABLE,
        COMMON,
        FONT,
        //TEMP,
        ACTOR,
        AI,
        WEAPONE,
        EFFECT,
        PROJECTILE,

        MAX,
    }

    #endregion

    public class BundleConstant
    {
        #region 번들 리소스 경로 <번들네임 / 번들 경로>
        // 번들 정보(번들 패스 및 이름)
        public static Dictionary<BundleType, AssetInfo> mBundleInfo = new Dictionary<BundleType, AssetInfo>()
        {
        };

        public static Dictionary<BundleType, AssetInfo> mSubBundleInfo = new Dictionary<BundleType, AssetInfo>()
        {
        };

        #endregion

        public static string GetBundleName(BundleType type)
        {
            string str = GetBundleName(mBundleInfo, type);
            if(str.IsNullOrEmpty())
                str =  GetBundleName(mSubBundleInfo, type);

            return str;
        }

        public static string GetBundleName(Dictionary<BundleType, AssetInfo> bundleInfo, BundleType type)
        {
            AssetInfo assetInfo;
            if (true == bundleInfo.TryGetValue(type, out assetInfo))
            {
                if (!string.IsNullOrEmpty(assetInfo.mBundleName))
                {
                    return $"{assetInfo.mBundleName}";
                }
            }

            return "";
        }

        public static string GetBundlePath(BundleType type)
        {
            string str = GetBundlePath(mBundleInfo, type);
            if (str.IsNullOrEmpty())
                str = GetBundlePath(mSubBundleInfo, type);

            return str;
        }

        public static string GetBundlePath(Dictionary<BundleType, AssetInfo> bundleInfo, BundleType type)
        {
            AssetInfo assetInfo;
            if (true == bundleInfo.TryGetValue(type, out assetInfo))
            {
                if (!string.IsNullOrEmpty(assetInfo.mBundleName))
                {
                    return $"{assetInfo.mAssetPath}";
                }
            }

            return "";
        }
    }
}