namespace DonationHup.Application.Common.Interfaces
{
    public interface IReceiptNumberGenerator
    {
        Task<long> NextAsync(CancellationToken cancellationToken);
    }
}

