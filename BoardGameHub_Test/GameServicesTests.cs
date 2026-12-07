using BoardGameHub.Core.DTOs.Game.Request;
using BoardGameHub.Core.Services;
using BoardGameHub.Data;
using static BoardGameHub_Test.TestHelper;

namespace BoardGameHub_Test
{
    [TestFixture]
    public class GameServicesTests
    {
        private BoardGameHubDbContext dbContext = null!;
        private GameServices service = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = CreateDbContext();
            service = new GameServices(dbContext, CreateMapper());
        }

        [TearDown]
        public void TearDown() => dbContext.Dispose();

        [Test]
        public async Task GameIndexAsync_ReturnsGameWithCategoryName()
        {
            var game = await AddGameAsync(dbContext, 2, 6);

            var result = await service.GameIndexAsync();

            var item = result.Single(g => g.Id == game.Id);
            Assert.That(item.Name, Is.EqualTo(game.Name));
            Assert.That(item.CategoryName, Is.EqualTo(game.Category.Name));
            Assert.That(item.MinParticipants, Is.EqualTo(2));
            Assert.That(item.MaxParticipants, Is.EqualTo(6));
        }

        [Test]
        public async Task GameIndexAsync_ReturnsGamesOrderedByName()
        {
            var second = await AddGameAsync(dbContext, name: "zz Second Game");
            var first = await AddGameAsync(dbContext, name: "zz First Game");

            var ids = (await service.GameIndexAsync()).Select(g => g.Id).ToList();

            Assert.That(ids.IndexOf(first.Id), Is.LessThan(ids.IndexOf(second.Id)));
        }

        [Test]
        public async Task CategoryIndexAsync_ReturnsAddedCategory()
        {
            var game = await AddGameAsync(dbContext);

            var result = await service.CategoryIndexAsync();

            var category = result.Single(c => c.Id == game.CategoryId);
            Assert.That(category.Name, Is.EqualTo(game.Category.Name));
        }

        [Test]
        public async Task CategoryIndexAsync_ReturnsCategoriesOrderedByName()
        {
            var result = (await service.CategoryIndexAsync()).Select(c => c.Name).ToList();

            Assert.That(result, Is.EqualTo(result.OrderBy(n => n).ToList()));
        }

        [Test]
        public async Task CreateGameAsync_ValidRequest_SavesGameWithTrimmedName()
        {
            var category = (await AddGameAsync(dbContext)).CategoryId;
            var request = new CreateGameRequest
            {
                Name = "  Brand New Game  ",
                MinParticipants = 2,
                MaxParticipants = 5,
                CategoryId = category
            };

            await service.CreateGameAsync(request);

            var game = dbContext.Games.Single(g => g.Name == "Brand New Game");
            Assert.That(game.CategoryId, Is.EqualTo(category));
            Assert.That(game.MinParticipants, Is.EqualTo(2));
            Assert.That(game.MaxParticipants, Is.EqualTo(5));
        }

        [Test]
        public void CreateGameAsync_NullRequest_Throws()
        {
            Assert.ThrowsAsync<ArgumentException>(() => service.CreateGameAsync(null!));
        }

        [Test]
        public async Task CreateGameAsync_MinGreaterThanMax_Throws()
        {
            var category = (await AddGameAsync(dbContext)).CategoryId;
            var request = new CreateGameRequest { Name = "Bad Game", MinParticipants = 6, MaxParticipants = 2, CategoryId = category };

            var ex = Assert.ThrowsAsync<ArgumentException>(() => service.CreateGameAsync(request));

            Assert.That(ex!.Message, Is.EqualTo("Minimum players cannot exceed maximum players."));
            Assert.That(dbContext.Games.Any(g => g.Name == "Bad Game"), Is.False);
        }

        [Test]
        public async Task CreateGameAsync_DuplicateName_Throws()
        {
            var existing = await AddGameAsync(dbContext);
            var request = new CreateGameRequest { Name = existing.Name, MinParticipants = 2, MaxParticipants = 4, CategoryId = existing.CategoryId };

            var ex = Assert.ThrowsAsync<ArgumentException>(() => service.CreateGameAsync(request));

            Assert.That(ex!.Message, Is.EqualTo("A game with this name already exists."));
        }

        [Test]
        public void CreateGameAsync_NotExistingCategory_Throws()
        {
            var request = new CreateGameRequest { Name = "Orphan Game", MinParticipants = 2, MaxParticipants = 4, CategoryId = Guid.NewGuid() };

            var ex = Assert.ThrowsAsync<ArgumentException>(() => service.CreateGameAsync(request));

            Assert.That(ex!.Message, Is.EqualTo("The selected category does not exist."));
        }

        [Test]
        public async Task GameIndexPagedAsync_ReturnsAtMostPageSizeItems()
        {
            for (var i = 0; i < 4; i++)
            {
                await AddGameAsync(dbContext);
            }

            var result = await service.GameIndexPagedAsync(1, 3);

            Assert.That(result.Items.Count, Is.EqualTo(3));
            Assert.That(result.TotalPages, Is.GreaterThan(1));
        }

        [Test]
        public async Task GameIndexPagedAsync_ReturnsGamesOrderedByName()
        {
            var second = await AddGameAsync(dbContext, name: "zz Second Game");
            var first = await AddGameAsync(dbContext, name: "zz First Game");

            var ids = (await service.GameIndexPagedAsync(1, 1000)).Items.Select(g => g.Id).ToList();

            Assert.That(ids.IndexOf(first.Id), Is.LessThan(ids.IndexOf(second.Id)));
        }
    }
}