using System;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public interface ISettingsService
    {
        bool SoundOn { get; }
        event Action<bool> Changed;
        void SetSound(bool on);
    }
}
