using System;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public sealed class ConfirmPayload
    {
        public string Message { get; }
        public Action Confirmed { get; }

        public ConfirmPayload(string message, Action confirmed)
        {
            Message = message;
            Confirmed = confirmed;
        }
    }
}
