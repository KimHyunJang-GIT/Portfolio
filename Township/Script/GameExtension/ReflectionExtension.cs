using System;
using System.Linq;

namespace GameLogic.Extension
{
    /// <summary>
    /// Miscellaneous reflection utilities.
    /// </summary>
    public static class ReflectionExtension
    {
        /// <summary>
        /// Returns all the types derived from the specified type.
        /// </summary>
        /// <param name="aAppDomain">The app domain.</param>
        /// <param name="aType">The base type.</param>
        /// <returns>All the types derived from the specified type.</returns>
        public static Type[] GetAllDerivedTypes(this AppDomain aAppDomain, Type aType)
        {
            var assemblies = aAppDomain.GetAssemblies();
            return (from assembly in assemblies
                    from type in assembly.GetTypes()
                    where type.IsSubclassOf(aType)
                    select type).ToArray();
        }
    }
}
