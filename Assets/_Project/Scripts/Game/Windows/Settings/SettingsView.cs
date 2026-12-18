using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class SettingsView : WindowView, ISettingsView
    {
        [SerializeField] private Button _soundButton;
        [SerializeField] private TMP_Text _soundLabel;

        public event Action SoundClicked;

        protected override void Awake()
        {
            base.Awake();
            _soundButton.onClick.AddListener(() => SoundClicked?.Invoke());
        }

        public void SetSound(bool on) => _soundLabel.text = on ? "Sound: ON" : "Sound: OFF";
    }
}
