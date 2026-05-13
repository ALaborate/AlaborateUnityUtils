using System.Collections.Generic;
using System;
using System.Linq;
using UnityEngine.InputSystem;
using System.Reflection;

namespace ALaborateUnityUtils
{
    static class InputUtils
    {
        public static InputActionMap FindActionMapLevenstein(this InputActionAsset asset, string mapName, out int minDist)
        {
            minDist = int.MaxValue;
            InputActionMap minDistMap = null;
            foreach (var map in asset.actionMaps)
            {
                var dist = Levenshtein(map.name, mapName);
                if(dist < minDist)
                {
                    minDist = dist;
                    minDistMap = map;
                }
            }
            return minDistMap;
        }
        public static void FillInputActions(InputActionMap map, object instance)
        {
            var type = instance.GetType();
            List<FieldInfo> fields = new();
            while (!type.Namespace.Contains("Unity"))
            {
                fields.AddRange(from f in type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance) where f.FieldType == typeof(InputAction) select f);
                type = type.BaseType;
            }
            foreach(var field in fields)
            {
                InputAction minDistAction = null;
                int minDist = int.MaxValue;

                foreach (var mapAction in map.actions)
                {
                    var lDist = Levenshtein(mapAction.name, field.Name);
                    if(lDist < minDist)
                    {
                        minDist = lDist;
                        minDistAction = mapAction;
                    }
                }

                field.SetValue(instance, minDistAction);
            }
        }
        public static int Levenshtein(string s, string t)
        {
            //https://www.dotnetperls.com/levenshtein
            int n = s.Length;
            int m = t.Length;
            int[,] d = new int[n + 1, m + 1];

            // Verify arguments.
            if (n == 0)
            {
                return m;
            }

            if (m == 0)
            {
                return n;
            }

            // Initialize arrays.
            for (int i = 0; i <= n; d[i, 0] = i++)
            {
            }

            for (int j = 0; j <= m; d[0, j] = j++)
            {
            }

            // Begin looping.
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    // Compute cost.
                    int cost = t[j - 1] == s[i - 1] ? 0 : 1;
                    d[i, j] = Math.Min(
                    Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost);
                }
            }
            // Return cost.
            return d[n, m];
        }
    }
}