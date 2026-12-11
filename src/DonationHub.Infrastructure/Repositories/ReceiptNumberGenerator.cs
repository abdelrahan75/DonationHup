using DonationHub.Infrastructure.data;
using DonationHup.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Repositories
{
    public class ReceiptNumberGenerator : IReceiptNumberGenerator
    {
        private readonly AppDbContext _context;

        public ReceiptNumberGenerator(AppDbContext context)
        {
            _context = context;
        }

        public Task<long> NextAsync(CancellationToken cancellationToken) =>
            _context.Database
                .SqlQuery<long>($"SELECT NEXT VALUE FOR ReceiptNumbers AS [Value]")
                .SingleAsync(cancellationToken);
    }
}

