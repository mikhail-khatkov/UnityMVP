using UnityEngine;
using VContainer;
using VContainer.Unity;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class WindowsLifetimeScope : LifetimeScope
    {
        [SerializeField] private WindowsConfig _windowsConfig;
        [SerializeField] private WindowLayers _windowLayers;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_windowsConfig);
            builder.RegisterComponent(_windowLayers);
            builder.Register<WindowFactory>(Lifetime.Singleton);
            builder.Register<WindowService>(Lifetime.Singleton).As<IWindowService>();

            builder.Register<CurrencyService>(Lifetime.Singleton).As<ICurrencyService>();
            builder.Register<SettingsService>(Lifetime.Singleton).As<ISettingsService>();

            builder.Register<MainMenuPresenter>(Lifetime.Transient);
            builder.Register<ShopPresenter>(Lifetime.Transient);
            builder.Register<SettingsPresenter>(Lifetime.Transient);
            builder.Register<ConfirmPopupPresenter>(Lifetime.Transient);

            builder.RegisterEntryPoint<WindowsEntryPoint>();
        }
    }
}
