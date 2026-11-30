namespace AchievementPortfolio.Core;

public interface IRepository<T> where T : class
{
    void Add(T item);
    bool Remove(Guid id);
    T? GetById(Guid id);
    IReadOnlyList<T> GetAll();
}