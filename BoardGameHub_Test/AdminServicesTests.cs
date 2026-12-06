using BoardGameHub.Core.Services;
using BoardGameHub.Data;
using static BoardGameHub_Test.TestHelper;

namespace BoardGameHub_Test
{
    [TestFixture]
    public class AdminServicesTests
    {
        private BoardGameHubDbContext dbContext = null!;
        private AdminServices service = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = CreateDbContext();
            service = new AdminServices(dbContext, CreateMapper());
        }

        [TearDown]
        public void TearDown() => dbContext.Dispose();

        [Test]
        public async Task Index_ReturnsOnlyNotApprovedShops()
        {
            var pending = await AddShopAsync(dbContext, approved: false);
            var approved = await AddShopAsync(dbContext, approved: true);

            var result = (await service.Index()).ToList();

            Assert.That(result.Select(s => s.Id), Does.Contain(pending.Id));
            Assert.That(result.Select(s => s.Id), Does.Not.Contain(approved.Id));
            Assert.That(result.All(s => !s.ApprovalStatus), Is.True);
        }

        [Test]
        public async Task Index_ReturnsShopsOrderedByName()
        {
            var second = await AddShopAsync(dbContext, approved: false, name: "zz Second Pending");
            var first = await AddShopAsync(dbContext, approved: false, name: "zz First Pending");

            var ids = (await service.Index()).Select(s => s.Id).ToList();

            Assert.That(ids.IndexOf(first.Id), Is.LessThan(ids.IndexOf(second.Id)));
        }

        [Test]
        public async Task ApproveShopAsync_NotApprovedShop_ApprovesAndReturnsTrue()
        {
            var shop = await AddShopAsync(dbContext, approved: false);

            var result = await service.ApproveShopAsync(shop.Id);

            Assert.That(result, Is.True);
            Assert.That(dbContext.Shop.Single(s => s.Id == shop.Id).ApprovalStatus, Is.True);
        }

        [Test]
        public async Task ApproveShopAsync_AlreadyApprovedShop_ReturnsFalse()
        {
            var shop = await AddShopAsync(dbContext, approved: true);

            var result = await service.ApproveShopAsync(shop.Id);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task ApproveShopAsync_NotExistingShop_ReturnsFalse()
        {
            var result = await service.ApproveShopAsync(Guid.NewGuid());

            Assert.That(result, Is.False);
        }
    }
}
