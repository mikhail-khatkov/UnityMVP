using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class ConfirmPopupView : WindowView, IConfirmPopupView
    {
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private Button _yesButton;
        [SerializeField] private Button _noButton;

        public event Action YesClicked;
        public event Action NoClicked;

        protected override void Awake()
        {
            base.Awake();
            _yesButton.onClick.AddListener(() => YesClicked?.Invoke());
            _noButton.onClick.AddListener(() => NoClicked?.Invoke());
        }

        public void SetMessage(string message) => _messageText.text = message;
    }
}
