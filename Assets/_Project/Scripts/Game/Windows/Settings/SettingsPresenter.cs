using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class SettingsPresenter : WindowPresenter<ISettingsView>
    {
        private readonly ISettingsService _settings;

        public SettingsPresenter(ISettingsService settings) => _settings = settings;

        protected override void OnOpen()
        {
            _settings.Changed += View.SetSound;
            View.SoundClicked += OnSoundClicked;
            View.SetSound(_settings.SoundOn);
        }

        protected override void OnClose()
        {
            _settings.Changed -= View.SetSound;
            View.SoundClicked -= OnSoundClicked;
        }

        private void OnSoundClicked() => _settings.SetSound(!_settings.SoundOn);
    }
}
