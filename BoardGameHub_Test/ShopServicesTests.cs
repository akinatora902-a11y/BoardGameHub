using BoardGameHub.Core.DTOs.Shop.Request;
using BoardGameHub.Core.Services;
using BoardGameHub.Data;
using static BoardGameHub_Test.TestHelper;

namespace BoardGameHub_Test
{
    [TestFixture]
    public class ShopServicesTests
    {
        private BoardGameHubDbContext dbContext = null!;
        private ShopServices service = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = CreateDbContext();
            var mapper = CreateMapper();
            service = new ShopServices(dbContext, mapper, new TournamentServices(dbContext, mapper));
        }

        [TearDown]
        public void TearDown() => dbContext.Dispose();

        private static CreateShopRequest NewShopRequest(string name = "My New Shop") => new CreateShopRequest
        {
            Name = name,
            Description = "New shop description",
            Owner = "New Owner"
        };


        [Test]
        public async Task ShopIndexAsync_ReturnsOnlyApprovedShops()
        {
            var approved = await AddShopAsync(dbContext, approved: true);
            var pending = await AddShopAsync(dbContext, approved: false);

            var ids = (await service.ShopIndexAsync()).Select(s => s.Id).ToList();

            Assert.That(ids, Does.Contain(approved.Id));
            Assert.That(ids, Does.Not.Contain(pending.Id));
        }

        [Test]
        public async Task ShopIndexAsync_ReturnsShopsOrderedByName()
        {
            var second = await AddShopAsync(dbContext, name: "zz Second Shop");
            var first = await AddShopAsync(dbContext, name: "zz First Shop");

            var ids = (await service.ShopIndexAsync()).Select(s => s.Id).ToList();

            Assert.That(ids.IndexOf(first.Id), Is.LessThan(ids.IndexOf(second.Id)));
        }


        [Test]
        public async Task CrateShopAsync_ShopUser_CreatesNotApprovedShopWithOwner()
        {
            var result = await service.CrateShopAsync(NewShopRequest(), false, true, OwnerId);

            Assert.That(result.Name, Is.EqualTo("My New Shop"));
            var shop = dbContext.Shop.Single(s => s.Id == result.Id);
            Assert.That(shop.OwnerId, Is.EqualTo(OwnerId));
            Assert.That(shop.ApprovalStatus, Is.False);
        }

        [Test]
        public void CrateShopAsync_NotAdminAndNotShop_Throws()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                service.CrateShopAsync(NewShopRequest(), false, false, OwnerId));

            Assert.That(dbContext.Shop.Any(s => s.Name == "My New Shop"), Is.False);
        }

        [Test]
        public void CrateShopAsync_NullRequest_Throws()
        {
            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CrateShopAsync(null!, true, false, OwnerId));

            Assert.That(ex!.Message, Is.EqualTo("The create shop request cannot be null."));
        }

        [Test]
        public async Task CrateShopAsync_DuplicateName_Throws()
        {
            var existing = await AddShopAsync(dbContext);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CrateShopAsync(NewShopRequest(existing.Name), true, false, OwnerId));

            Assert.That(ex!.Message, Is.EqualTo("A shop with this name already exists."));
        }

        [TestCase(true, false)]
        [TestCase(false, true)]
        public async Task CreateShopFormAsync_AdminOrShop_ReturnsEmptyForm(bool isAdmin, bool isShop)
        {
            var result = await service.CreateShopFormAsync(isAdmin, isShop);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void CreateShopFormAsync_NotAdminAndNotShop_Throws()
        {
            Assert.ThrowsAsync<ArgumentException>(() => service.CreateShopFormAsync(false, false));
        }

        [Test]
        public async Task DeleteShopFormAsync_Owner_DeletesShop()
        {
            var shop = await AddShopAsync(dbContext);

            var result = await service.DeleteShopFormAsync(shop.Id, OwnerId, false);

            Assert.That(result, Is.True);
            Assert.That(dbContext.Shop.Any(s => s.Id == shop.Id), Is.False);
        }

        [Test]
        public async Task DeleteShopFormAsync_AdminNotOwner_DeletesShop()
        {
            var shop = await AddShopAsync(dbContext);

            var result = await service.DeleteShopFormAsync(shop.Id, OtherUserId, true);

            Assert.That(result, Is.True);
            Assert.That(dbContext.Shop.Any(s => s.Id == shop.Id), Is.False);
        }

        [Test]
        public async Task DeleteShopFormAsync_ForeignOwner_ReturnsFalseAndKeepsShop()
        {
            var shop = await AddShopAsync(dbContext);

            var result = await service.DeleteShopFormAsync(shop.Id, OtherUserId, false);

            Assert.That(result, Is.False);
            Assert.That(dbContext.Shop.Any(s => s.Id == shop.Id), Is.True);
        }

        [Test]
        public async Task DeleteShopFormAsync_EmptyId_ReturnsFalse()
        {
            var result = await service.DeleteShopFormAsync(Guid.Empty, OwnerId, true);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task DeleteShopFormAsync_NotExistingShopAsAdmin_ReturnsFalse()
        {
            var result = await service.DeleteShopFormAsync(Guid.NewGuid(), OwnerId, true);

            Assert.That(result, Is.False);
        }


        [Test]
        public async Task EditShopFormAsync_Owner_ReturnsShopData()
        {
            var shop = await AddShopAsync(dbContext);

            var result = await service.EditShopFormAsync(shop.Id, OwnerId, false);

            Assert.That(result.Name, Is.EqualTo(shop.Name));
            Assert.That(result.Description, Is.EqualTo(shop.Description));
            Assert.That(result.Owner, Is.EqualTo(shop.Owner));
        }

        [Test]
        public async Task EditShopFormAsync_ForeignOwner_ThrowsUnauthorized()
        {
            var shop = await AddShopAsync(dbContext);

            Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.EditShopFormAsync(shop.Id, OtherUserId, false));
        }

        [Test]
        public void EditShopFormAsync_NotExistingShopAsAdmin_Throws()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                service.EditShopFormAsync(Guid.NewGuid(), OwnerId, true));
        }


        [Test]
        public async Task EditShopRequestAsync_Owner_UpdatesShop()
        {
            var shop = await AddShopAsync(dbContext);
            var request = new EditShopRequest
            {
                Id = shop.Id,
                Name = "Edited Name",
                Description = "Edited description",
                Owner = "Edited Owner"
            };

            var result = await service.EditShopRequestAsync(request, OwnerId, false);

            Assert.That(result, Is.True);
            var edited = dbContext.Shop.Single(s => s.Id == shop.Id);
            Assert.That(edited.Name, Is.EqualTo("Edited Name"));
            Assert.That(edited.Description, Is.EqualTo("Edited description"));
            Assert.That(edited.Owner, Is.EqualTo("Edited Owner"));
            Assert.That(edited.OwnerId, Is.EqualTo(OwnerId));
        }

        [Test]
        public async Task EditShopRequestAsync_ForeignOwner_ThrowsAndKeepsShop()
        {
            var shop = await AddShopAsync(dbContext);
            var originalName = shop.Name;
            var request = new EditShopRequest { Id = shop.Id, Name = "Hacked", Description = "Hacked", Owner = "Hacked" };

            Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.EditShopRequestAsync(request, OtherUserId, false));

            Assert.That(dbContext.Shop.Single(s => s.Id == shop.Id).Name, Is.EqualTo(originalName));
        }

        [Test]
        public void EditShopRequestAsync_NotExistingShopAsAdmin_Throws()
        {
            var request = new EditShopRequest { Id = Guid.NewGuid(), Name = "X", Description = "X", Owner = "X" };

            Assert.ThrowsAsync<ArgumentException>(() =>
                service.EditShopRequestAsync(request, OwnerId, true));
        }


        [Test]
        public async Task DetailAsync_ExistingShop_ReturnsShopWithTournaments()
        {
            var shop = await AddShopAsync(dbContext);
            var game = await AddGameAsync(dbContext);
            var tournament = await AddTournamentAsync(dbContext, shop.Id, game.Id);

            var result = await service.DetailAsync(shop.Id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(shop.Id));
            Assert.That(result.OwnerId, Is.EqualTo(OwnerId));
            Assert.That(result.Description, Is.EqualTo(shop.Description));
            Assert.That(result.Tournaments.Select(t => t.Id), Is.EqualTo(new[] { tournament.Id }));
        }

        [Test]
        public async Task DetailAsync_NullId_ReturnsNull()
        {
            var result = await service.DetailAsync(null);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task DetailAsync_EmptyId_ReturnsNull()
        {
            var result = await service.DetailAsync(Guid.Empty);

            Assert.That(result, Is.Null);
        }


        [Test]
        public async Task SearchAsync_MatchingName_ReturnsShop()
        {
            var shop = await AddShopAsync(dbContext, name: "Unique Searchable Shop Xyz");

            var result = (await service.SearchAsync(new SearchRequest { Name = "Searchable Shop Xyz" })).ToList();

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Id, Is.EqualTo(shop.Id));
        }

        [Test]
        public async Task SearchAsync_NoMatch_ReturnsEmpty()
        {
            var result = await service.SearchAsync(new SearchRequest { Name = "No Such Shop " + Guid.NewGuid() });

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task SearchAsync_ReturnsAllMatchingShops()
        {
            var key = Guid.NewGuid().ToString("N");
            await AddShopAsync(dbContext, name: "A " + key);
            await AddShopAsync(dbContext, name: "B " + key);

            var result = await service.SearchAsync(new SearchRequest { Name = key });

            Assert.That(result.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task SearchAsync_ExcludesUnapprovedShops()
        {
            var key = Guid.NewGuid().ToString("N");
            await AddShopAsync(dbContext, name: "Hidden " + key, approved: false);

            var result = await service.SearchAsync(new SearchRequest { Name = key });

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task ShopIndexPagedAsync_ReturnsAtMostPageSizeItems()
        {
            for (var i = 0; i < 5; i++)
            {
                await AddShopAsync(dbContext);
            }

            var result = await service.ShopIndexPagedAsync(1, 2);

            Assert.That(result.Items.Count, Is.EqualTo(2));
            Assert.That(result.PageSize, Is.EqualTo(2));
            Assert.That(result.TotalItems, Is.EqualTo((await service.ShopIndexAsync()).Count()));
        }

        [Test]
        public async Task ShopIndexPagedAsync_PageBeyondLast_ReturnsLastPage()
        {
            await AddShopAsync(dbContext);

            var result = await service.ShopIndexPagedAsync(9999, 2);

            Assert.That(result.Page, Is.EqualTo(result.TotalPages));
            Assert.That(result.Items, Is.Not.Empty);
        }

        [Test]
        public async Task ShopIndexPagedAsync_InvalidPage_ReturnsFirstPage()
        {
            await AddShopAsync(dbContext);

            var result = await service.ShopIndexPagedAsync(0, 2);

            Assert.That(result.Page, Is.EqualTo(1));
        }

        [Test]
        public async Task ShopIndexPagedAsync_ReturnsOnlyApprovedShops()
        {
            var pending = await AddShopAsync(dbContext, approved: false);

            var result = await service.ShopIndexPagedAsync(1, 1000);

            Assert.That(result.Items.Select(s => s.Id), Does.Not.Contain(pending.Id));
        }

        [Test]
        public async Task DetailAsync_UnknownId_ReturnsNull()
        {
            var result = await service.DetailAsync(Guid.NewGuid());

            Assert.That(result, Is.Null);
        }
    }
}