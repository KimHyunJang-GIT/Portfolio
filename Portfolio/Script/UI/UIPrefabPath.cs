using System;
using System.Collections.Generic;

public static class UIPrefabPath
{
    public static Dictionary<Type, string> mUIprefabPath = new Dictionary<Type, string>()
    {
        {typeof(UIBase), "UI/UIBase" },
    };
}
