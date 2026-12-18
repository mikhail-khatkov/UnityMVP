using UnityEngine.InputSystem;
using VContainer.Unity;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class WindowsEntryPoint : IStartable, ITickable
    {
        private readonly IWindowService _windows;

        public WindowsEntryPoint(IWindowService windows) => _windows = windows;

        public void Start() => _windows.Open<MainMenuPresenter>();

        public void Tick()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                _windows.Back();
        }
    }
}
