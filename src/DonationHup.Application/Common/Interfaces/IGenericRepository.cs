using DonationHup.Domain.Common;

namespace DonationHup.Application.Common.Interfaces;

public interface IGenericRepository<T> where T : Entity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    void Update(T entity);

    void Remove(T entity);

    Task ReloadAsync(T entity, CancellationToken cancellationToken = default);
}

