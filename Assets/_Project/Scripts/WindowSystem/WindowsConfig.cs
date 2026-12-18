using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityMVP.WindowSystem
{
    [CreateAssetMenu(menuName = "UnityMVP/Windows Config", fileName = "WindowsConfig")]
    public class WindowsConfig : ScriptableObject
    {
        [SerializeField] private List<WindowView> _prefabs = new();

        public WindowView GetPrefab(Type viewType)
        {
            foreach (var prefab in _prefabs)
            {
                if (prefab != null && viewType.IsAssignableFrom(prefab.GetType()))
                    return prefab;
            }

            throw new InvalidOperationException($"WindowsConfig has no prefab implementing {viewType.Name}");
        }
    }
}
