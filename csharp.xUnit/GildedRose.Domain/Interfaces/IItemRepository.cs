namespace GildedRose.Domain.Interfaces
{
    public interface IItemRepository<T>
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> Update(int idx, T entity);
    }
}
