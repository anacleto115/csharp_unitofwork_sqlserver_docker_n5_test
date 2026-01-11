namespace LIBDataCore
{
    public interface IUnitOfWork
    {
        object Context { get; set; }
        void Commit();
        void Disconnect();
    }
}