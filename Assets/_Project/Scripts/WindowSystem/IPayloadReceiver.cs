namespace UnityMVP.WindowSystem
{
    public interface IPayloadReceiver<in TPayload>
    {
        void SetPayload(TPayload payload);
    }
}
