using UnityEngine;
using System.Reflection;
using System.Collections.Generic;
using System;

public class CustomFunctions
{
    static bool initialized;

    public static Dictionary<Type, Dictionary<string, MethodInfo>> dictUnboxedMethods;

    public static void Initialize()
    {
        if (initialized) return;

        initialized = true;
        dictUnboxedMethods = new Dictionary<Type, Dictionary<string, MethodInfo>>();
    }

    /// <summary>
    /// Returns a MethodInfo of the given type by passing in the string name of it. If it is not yet unboxed, unbox it. Subsequent requests will be faster.
    /// </summary>
    /// <param name="t"></param>
    /// <param name="methodName"></param>
    /// <returns></returns>
    public static MethodInfo TryGetMethod(Type t, string methodName)
    {
        if (!dictUnboxedMethods.TryGetValue(t, out Dictionary<string, MethodInfo> dictMethodsOfType))
        {
            dictUnboxedMethods[t] = new Dictionary<string, MethodInfo>();
            dictMethodsOfType = dictUnboxedMethods[t];
        }

        if (dictMethodsOfType.TryGetValue(methodName, out MethodInfo checkMethod))
        {
            return checkMethod;
        }

        // We haven't unboxed the method yet, unbox it now.

        checkMethod = t.GetMethod(methodName);

        if (checkMethod == null)
        {
            Debug.LogError("Could not find method " + methodName);
            return null;
        }

        dictMethodsOfType.Add(methodName, checkMethod);
        return checkMethod;
    }
}