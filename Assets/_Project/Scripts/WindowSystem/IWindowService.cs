namespace UnityMVP.WindowSystem
{
    public interface IWindowService
    {
        T Open<T>() where T : class, IWindowPresenter;

        T Open<T, TPayload>(TPayload payload)
            where T : class, IWindowPresenter, IPayloadReceiver<TPayload>;

        void Close(IWindowPresenter window);
        void Back();
    }
}
