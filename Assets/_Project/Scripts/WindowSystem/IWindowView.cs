using System;

namespace UnityMVP.WindowSystem
{
    public interface IWindowView
    {
        event Action CloseClicked;

        WindowLayer Layer { get; }
        bool HideWindowsBelow { get; }

        void Show();
        void Hide();
    }
}
