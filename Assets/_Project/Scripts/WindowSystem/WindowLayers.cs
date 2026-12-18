using UnityEngine;

namespace UnityMVP.WindowSystem
{
    public class WindowLayers : MonoBehaviour
    {
        [SerializeField] private Transform _screens;
        [SerializeField] private Transform _popups;
        [SerializeField] private Transform _overlay;

        public Transform Get(WindowLayer layer) => layer switch
        {
            WindowLayer.Popup => _popups,
            WindowLayer.Overlay => _overlay,
            _ => _screens
        };
    }
}
