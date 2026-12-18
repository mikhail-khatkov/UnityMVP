using System;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public interface ISettingsView : IWindowView
    {
        event Action SoundClicked;
        void SetSound(bool on);
    }
}
