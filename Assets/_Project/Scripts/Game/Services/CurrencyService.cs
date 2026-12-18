using System;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class CurrencyService : ICurrencyService
    {
        public int Coins { get; private set; } = 150;
        public event Action<int> Changed;

        public void Add(int amount)
        {
            Coins += amount;
            Changed?.Invoke(Coins);
        }

        public bool TrySpend(int amount)
        {
            if (Coins < amount)
                return false;

            Coins -= amount;
            Changed?.Invoke(Coins);
            return true;
        }
    }
}
