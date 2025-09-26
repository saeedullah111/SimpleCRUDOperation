namespace SimpleCRUDOperation.Repository
{
    public interface IUnitOfWork
    {
        Task SaveAsync();
    }
}
