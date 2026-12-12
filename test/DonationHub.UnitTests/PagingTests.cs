using DonationHup.Application.Common.Caching;
using DonationHup.Application.Common.Interfaces;
using DonationHup.Application.Common.Paging;
using DonationHup.Application.Features.Campaigns;
using DonationHup.Domain.Entites;
using FluentAssertions;
using Moq;
using Xunit;

namespace DonationHub.UnitTests
{
    public class PagingTests
    {
        private static Mock<IAppDbContext> FakeDb()
        {
            var db = new Mock<IAppDbContext>();
            db.Setup(d => d.CountAsync(It.IsAny<IQueryable<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((IQueryable<int> q, CancellationToken _) => q.Count());
            db.Setup(d => d.ToListAsync(It.IsAny<IQueryable<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((IQueryable<string> q, CancellationToken _) => q.ToList());
            return db;
        }

        private static Task<PagedList<string>> Page(int page, int pageSize) =>
            FakeDb().Object.ToPagedListAsync(
                Enumerable.Range(1, 45).AsQueryable(), i => $"item-{i}", page, pageSize, CancellationToken.None);

        [Fact]
        public async Task SecondPage_ReturnsTheRightSliceAndTotals()
        {
            var result = await Page(2, 20);

            result.Items.Should().HaveCount(20);
            result.Items.First().Should().Be("item-21");
            result.TotalCount.Should().Be(45);
            result.TotalPages.Should().Be(3);
            result.Page.Should().Be(2);
        }

        [Fact]
        public async Task LastPage_HasTheRemainingRows()
        {
            var result = await Page(3, 20);

            result.Items.Should().HaveCount(5);
            result.TotalCount.Should().Be(45);
        }

        [Theory]
        [InlineData(0, 0, 1, 20)]
        [InlineData(-3, 500, 1, 50)]
        public async Task BadInput_FallsBackToTheDefaults(int page, int pageSize, int expectedPage, int expectedSize)
        {
            var result = await Page(page, pageSize);

            result.Page.Should().Be(expectedPage);
            result.PageSize.Should().Be(expectedSize);
        }

        [Fact]
        public void SortBy_UnknownColumn_FallsBackToNewestFirst()
        {
            var older = Campaign.Create("a", "Older", "d", "d", 100, TestData.Now.AddDays(30), Guid.NewGuid(), Guid.NewGuid(), TestData.Now).Value!;
            var newer = Campaign.Create("b", "Newer", "d", "d", 100, TestData.Now.AddDays(30), Guid.NewGuid(), Guid.NewGuid(), TestData.Now.AddDays(1)).Value!;

            var sorted = new[] { older, newer }.AsQueryable().SortBy("name; DROP TABLE Campaigns", false).ToList();

            sorted.Select(c => c.EnName).Should().Equal("Newer", "Older");
        }

        [Fact]
        public void SortBy_RaisedAmountDescending_OrdersByRaisedAmount()
        {
            var small = TestData.NewCampaign();
            var large = TestData.NewCampaign();
            small.AddSucceededDonation(10, TestData.Now);
            large.AddSucceededDonation(500, TestData.Now);

            var sorted = new[] { small, large }.AsQueryable().SortBy("raisedAmount", true).ToList();

            sorted.First().Should().BeSameAs(large);
        }

        [Fact]
        public void Search_UsesTheTitleOfTheRequestLanguage()
        {
            var campaign = TestData.NewCampaign();
            var all = new[] { campaign }.AsQueryable();

            all.Search("Titl", arabic: false).Should().HaveCount(1);
            all.Search("Titl", arabic: true).Should().BeEmpty();
            all.Search("عنوا", arabic: true).Should().HaveCount(1);
        }

        [Fact]
        public void CacheKeys_DifferByLanguageAndParameters()
        {
            var en = CacheKeys.CampaignList(false, null, null, null, null, false, 1, 20);
            var ar = CacheKeys.CampaignList(true, null, null, null, null, false, 1, 20);
            var pageTwo = CacheKeys.CampaignList(false, null, null, null, null, false, 2, 20);

            en.Should().NotBe(ar);
            en.Should().NotBe(pageTwo);
            en.Should().Be(CacheKeys.CampaignList(false, null, null, null, null, false, 1, 20));
        }
    }
}
