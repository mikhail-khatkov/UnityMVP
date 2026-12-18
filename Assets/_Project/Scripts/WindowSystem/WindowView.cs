using System;
using UnityEngine;
using UnityEngine.UI;

namespace UnityMVP.WindowSystem
{
    public abstract class WindowView : MonoBehaviour, IWindowView
    {
        [Header("Window settings")]
        [SerializeField] private WindowLayer _layer = WindowLayer.Screen;
        [Tooltip("Hide windows below this one while it is open")]
        [SerializeField] private bool _hideWindowsBelow = true;
        [SerializeField] private Button _closeButton;

        public WindowLayer Layer => _layer;
        public bool HideWindowsBelow => _hideWindowsBelow;

        public event Action CloseClicked;

        protected virtual void Awake()
        {
            if (_closeButton != null)
                _closeButton.onClick.AddListener(() => CloseClicked?.Invoke());
        }

        public virtual void Show() => gameObject.SetActive(true);
        public virtual void Hide() => gameObject.SetActive(false);
    }
}
