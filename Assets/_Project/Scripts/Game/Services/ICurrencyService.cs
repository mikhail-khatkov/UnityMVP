using System;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public interface ICurrencyService
    {
        int Coins { get; }
        event Action<int> Changed;
        void Add(int amount);
        bool TrySpend(int amount);
    }
}
