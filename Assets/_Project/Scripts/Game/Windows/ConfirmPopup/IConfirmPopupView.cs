using System;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public interface IConfirmPopupView : IWindowView
    {
        event Action YesClicked;
        event Action NoClicked;

        void SetMessage(string message);
    }
}
