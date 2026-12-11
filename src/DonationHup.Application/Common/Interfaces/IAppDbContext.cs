using DonationHup.Domain.Entites;

namespace DonationHup.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        IQueryable<Category> Categories { get; }
        IQueryable<Campaign> Campaigns { get; }
        IQueryable<Donation> Donations { get; }

        Task<List<T>> ToListAsync<T>(IQueryable<T> query, CancellationToken cancellationToken) where T : class;
        Task<T?> FirstOrDefaultAsync<T>(IQueryable<T> query, CancellationToken cancellationToken) where T : class;
        Task<int> CountAsync<T>(IQueryable<T> query, CancellationToken cancellationToken);
    }
}
