using System;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class SettingsService : ISettingsService
    {
        public bool SoundOn { get; private set; } = true;
        public event Action<bool> Changed;

        public void SetSound(bool on)
        {
            SoundOn = on;
            Changed?.Invoke(on);
        }
    }
}
