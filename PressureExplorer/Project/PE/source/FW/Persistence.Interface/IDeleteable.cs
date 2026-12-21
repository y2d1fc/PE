namespace FW.Persistence.Interface
{
    public interface IDeleteable
    {
        void Delete();
        void Delete(string sessionKey);
    }
}