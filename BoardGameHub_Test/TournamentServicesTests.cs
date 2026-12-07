using BoardGameHub.Core.DTOs.Tournament.Request;
using BoardGameHub.Core.Services;
using BoardGameHub.Data;
using BoardGameHub.Data.Models;
using static BoardGameHub_Test.TestHelper;

namespace BoardGameHub_Test
{
    [TestFixture]
    public class TournamentServicesTests
    {
        private BoardGameHubDbContext dbContext = null!;
        private TournamentServices service = null!;

        [SetUp]
        public void SetUp()
        {
            dbContext = CreateDbContext();
            service = new TournamentServices(dbContext, CreateMapper());
        }

        [TearDown]
        public void TearDown() => dbContext.Dispose();

        private async Task<Tournament> AddOwnTournamentAsync(
            int maxParticipants = 10,
            int currentParticipants = 0,
            bool status = true,
            DateTime? startDateAndTime = null)
        {
            var shop = await AddShopAsync(dbContext);
            var game = await AddGameAsync(dbContext);

            return await AddTournamentAsync(dbContext, shop.Id, game.Id, maxParticipants, currentParticipants, status, startDateAndTime);
        }

        private static CreateTournamentRequest NewTournamentRequest(Guid shopId, Guid gameId) => new CreateTournamentRequest
        {
            Title = "New Tournament",
            Description = "New tournament description",
            StartDateAndTime = DateTime.Now.AddDays(10),
            MaxParticipants = 8,
            ShopId = shopId,
            GameId = gameId
        };

        private int CurrentParticipants(Guid tournamentId)
            => dbContext.Tournament.Single(t => t.Id == tournamentId).CurrentParticipants;

        [Test]
        public async Task TournamentsIndexAsync_ReturnsOnlyTournamentsOfTheShop()
        {
            var shop = await AddShopAsync(dbContext);
            var otherShop = await AddShopAsync(dbContext, OtherUserId);
            var game = await AddGameAsync(dbContext);
            var first = await AddTournamentAsync(dbContext, shop.Id, game.Id);
            var second = await AddTournamentAsync(dbContext, shop.Id, game.Id);
            await AddTournamentAsync(dbContext, otherShop.Id, game.Id);

            var ids = (await service.TournamentsIndexAsync(shop.Id)).Select(t => t.Id).ToList();

            Assert.That(ids, Is.EquivalentTo(new[] { first.Id, second.Id }));
        }

        [Test]
        public async Task TournamentsIndexAsync_ShopWithoutTournaments_ReturnsEmpty()
        {
            var shop = await AddShopAsync(dbContext);

            var result = await service.TournamentsIndexAsync(shop.Id);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void TournamentsIndexAsync_EmptyId_Throws()
        {
            Assert.ThrowsAsync<ArgumentNullException>(() => service.TournamentsIndexAsync(Guid.Empty));
        }

        [Test]
        public async Task UserTournamentAsync_ReturnsUserRegistrationsOrderedByStartDate()
        {
            var shop = await AddShopAsync(dbContext);
            var game = await AddGameAsync(dbContext);
            var later = await AddTournamentAsync(dbContext, shop.Id, game.Id, startDateAndTime: DateTime.Now.AddDays(20), title: "Later");
            var sooner = await AddTournamentAsync(dbContext, shop.Id, game.Id, startDateAndTime: DateTime.Now.AddDays(5), title: "Sooner");
            await AddRegistrationAsync(dbContext, later.Id, OwnerId);
            await AddRegistrationAsync(dbContext, sooner.Id, OwnerId);
            await AddRegistrationAsync(dbContext, later.Id, OtherUserId);

            var result = (await service.UserTournamentAsync(OwnerId)).ToList();

            Assert.That(result.Select(r => r.TournamentId), Is.EqualTo(new[] { sooner.Id, later.Id }));
            Assert.That(result[0].TournamentTitle, Is.EqualTo("Sooner"));
            Assert.That(result[0].TournamentShopId, Is.EqualTo(shop.Id));
        }

        [Test]
        public async Task UserTournamentAsync_UserWithoutRegistrations_ReturnsEmpty()
        {
            var result = await service.UserTournamentAsync("user-without-registrations");

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void UserTournamentAsync_NullUserId_Throws()
        {
            Assert.ThrowsAsync<ArgumentNullException>(() => service.UserTournamentAsync(null!));
        }

        [Test]
        public void UserTournamentAsync_EmptyUserId_Throws()
        {
            Assert.ThrowsAsync<ArgumentNullException>(() => service.UserTournamentAsync(string.Empty));
        }

        [Test]
        public async Task DetailsAsync_RegisteredUser_ReturnsDetailsWithRegistrationFlag()
        {
            var shop = await AddShopAsync(dbContext);
            var game = await AddGameAsync(dbContext);
            var tournament = await AddTournamentAsync(dbContext, shop.Id, game.Id);
            await AddRegistrationAsync(dbContext, tournament.Id, OtherUserId);

            var result = await service.DetailsAsync(tournament.Id, OtherUserId);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Title, Is.EqualTo(tournament.Title));
            Assert.That(result.ShopName, Is.EqualTo(shop.Name));
            Assert.That(result.GameName, Is.EqualTo(game.Name));
            Assert.That(result.IsUserRegistered, Is.True);
        }

        [Test]
        public async Task DetailsAsync_NotRegisteredUser_ReturnsFalseFlag()
        {
            var tournament = await AddOwnTournamentAsync();

            var result = await service.DetailsAsync(tournament.Id, OtherUserId);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.IsUserRegistered, Is.False);
        }

        [Test]
        public async Task DetailsAsync_NotExistingTournament_ReturnsNull()
        {
            var result = await service.DetailsAsync(Guid.NewGuid(), OwnerId);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task DetailsAsync_EmptyId_ReturnsNull()
        {
            var result = await service.DetailsAsync(Guid.Empty, OwnerId);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task LeaveTournamentAsync_RegisteredUser_RemovesRegistrationAndDecrementsParticipants()
        {
            var tournament = await AddOwnTournamentAsync(currentParticipants: 1);
            await AddRegistrationAsync(dbContext, tournament.Id, OtherUserId);

            var result = await service.LeaveTournamentAsync(tournament.Id, OtherUserId);

            Assert.That(result, Is.True);
            Assert.That(dbContext.TournamentRegistration.Any(r => r.TournamentId == tournament.Id && r.UserId == OtherUserId), Is.False);
            Assert.That(CurrentParticipants(tournament.Id), Is.EqualTo(0));
        }

        [Test]
        public async Task LeaveTournamentAsync_NotRegisteredUser_ReturnsFalse()
        {
            var tournament = await AddOwnTournamentAsync(currentParticipants: 1);

            var result = await service.LeaveTournamentAsync(tournament.Id, OtherUserId);

            Assert.That(result, Is.False);
            Assert.That(CurrentParticipants(tournament.Id), Is.EqualTo(1));
        }

        [Test]
        public async Task LeaveTournamentAsync_EmptyUserId_ReturnsFalse()
        {
            var tournament = await AddOwnTournamentAsync();

            var result = await service.LeaveTournamentAsync(tournament.Id, "");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task TournamentRegistration_ValidRequest_RegistersUserAndIncrementsParticipants()
        {
            var tournament = await AddOwnTournamentAsync(maxParticipants: 4, currentParticipants: 2);

            var result = await service.TournamentRegistration(OtherUserId, tournament.Id);

            Assert.That(result.UserId, Is.EqualTo(OtherUserId));
            Assert.That(result.TournamentId, Is.EqualTo(tournament.Id));
            Assert.That(dbContext.TournamentRegistration.Any(r => r.TournamentId == tournament.Id && r.UserId == OtherUserId), Is.True);
            Assert.That(CurrentParticipants(tournament.Id), Is.EqualTo(3));
        }

        [Test]
        public void TournamentRegistration_NotExistingTournament_Throws()
        {
            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.TournamentRegistration(OtherUserId, Guid.NewGuid()));

            Assert.That(ex!.Message, Is.EqualTo("Tournament not found."));
        }

        [Test]
        public async Task TournamentRegistration_ClosedRegistration_Throws()
        {
            var tournament = await AddOwnTournamentAsync(status: false);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.TournamentRegistration(OtherUserId, tournament.Id));

            Assert.That(ex!.Message, Is.EqualTo("Registration for this tournament is closed."));
        }

        [Test]
        public async Task TournamentRegistration_FullTournament_Throws()
        {
            var tournament = await AddOwnTournamentAsync(maxParticipants: 2, currentParticipants: 2);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.TournamentRegistration(OtherUserId, tournament.Id));

            Assert.That(ex!.Message, Is.EqualTo("Tournament is already full."));
            Assert.That(dbContext.TournamentRegistration.Any(r => r.TournamentId == tournament.Id), Is.False);
        }

        [Test]
        public async Task TournamentRegistration_AlreadyStarted_Throws()
        {
            var tournament = await AddOwnTournamentAsync(startDateAndTime: DateTime.Now.AddHours(-1));

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.TournamentRegistration(OtherUserId, tournament.Id));

            Assert.That(ex!.Message, Is.EqualTo("This tournament has already started."));
        }

        [Test]
        public async Task TournamentRegistration_AlreadyRegistered_Throws()
        {
            var tournament = await AddOwnTournamentAsync(currentParticipants: 1);
            await AddRegistrationAsync(dbContext, tournament.Id, OtherUserId);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.TournamentRegistration(OtherUserId, tournament.Id));

            Assert.That(ex!.Message, Is.EqualTo("You are already registered for this tournament."));
            Assert.That(CurrentParticipants(tournament.Id), Is.EqualTo(1));
        }

        [Test]
        public async Task TournamentRegistration_NullUserId_Throws()
        {
            var tournament = await AddOwnTournamentAsync();

            Assert.ThrowsAsync<ArgumentNullException>(() =>
                service.TournamentRegistration(null!, tournament.Id));
        }

        [Test]
        public async Task CreateTournamentAsync_ValidRequest_CreatesOpenTournament()
        {
            var shop = await AddShopAsync(dbContext);
            var game = await AddGameAsync(dbContext, minParticipants: 2);

            await service.CreateTournamentAsync(NewTournamentRequest(shop.Id, game.Id), OwnerId);

            var tournament = dbContext.Tournament.Single(t => t.ShopId == shop.Id);
            Assert.That(tournament.Title, Is.EqualTo("New Tournament"));
            Assert.That(tournament.GameId, Is.EqualTo(game.Id));
            Assert.That(tournament.MaxParticipants, Is.EqualTo(8));
            Assert.That(tournament.CurrentParticipants, Is.EqualTo(0));
            Assert.That(tournament.Status, Is.True);
        }

        [Test]
        public async Task CreateTournamentAsync_ForeignOwner_Throws()
        {
            var shop = await AddShopAsync(dbContext);
            var game = await AddGameAsync(dbContext);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateTournamentAsync(NewTournamentRequest(shop.Id, game.Id), OtherUserId));

            Assert.That(ex!.Message, Is.EqualTo("You do not own this shop."));
            Assert.That(dbContext.Tournament.Any(t => t.ShopId == shop.Id), Is.False);
        }

        [Test]
        public async Task CreateTournamentAsync_NotExistingShop_Throws()
        {
            var game = await AddGameAsync(dbContext);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateTournamentAsync(NewTournamentRequest(Guid.NewGuid(), game.Id), OwnerId));

            Assert.That(ex!.Message, Is.EqualTo("Shop not found."));
        }

        [Test]
        public async Task CreateTournamentAsync_NotApprovedShop_Throws()
        {
            var shop = await AddShopAsync(dbContext, approved: false);
            var game = await AddGameAsync(dbContext);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateTournamentAsync(NewTournamentRequest(shop.Id, game.Id), OwnerId));

            Assert.That(ex!.Message, Is.EqualTo("Shop not found."));
        }

        [Test]
        public async Task CreateTournamentAsync_NotExistingGame_Throws()
        {
            var shop = await AddShopAsync(dbContext);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateTournamentAsync(NewTournamentRequest(shop.Id, Guid.NewGuid()), OwnerId));

            Assert.That(ex!.Message, Is.EqualTo("The selected game does not exist."));
        }

        [Test]
        public async Task CreateTournamentAsync_StartInThePast_Throws()
        {
            var shop = await AddShopAsync(dbContext);
            var game = await AddGameAsync(dbContext);
            var request = NewTournamentRequest(shop.Id, game.Id);
            request.StartDateAndTime = DateTime.Now.AddDays(-1);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateTournamentAsync(request, OwnerId));

            Assert.That(ex!.Message, Is.EqualTo("The tournament must start in the future."));
        }

        [Test]
        public async Task CreateTournamentAsync_MaxParticipantsBelowGameMinimum_Throws()
        {
            var shop = await AddShopAsync(dbContext);
            var game = await AddGameAsync(dbContext, minParticipants: 4, maxParticipants: 8);
            var request = NewTournamentRequest(shop.Id, game.Id);
            request.MaxParticipants = 3;

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateTournamentAsync(request, OwnerId));

            Assert.That(ex!.Message, Is.EqualTo("This game needs at least 4 players."));
        }

        [Test]
        public async Task CreateTournamentFormAsync_Owner_ReturnsShopAndGameOptions()
        {
            var shop = await AddShopAsync(dbContext);
            var game = await AddGameAsync(dbContext);

            var result = await service.CreateTournamentFormAsync(shop.Id, OwnerId);

            Assert.That(result.ShopId, Is.EqualTo(shop.Id));
            Assert.That(result.ShopName, Is.EqualTo(shop.Name));
            var option = result.Games.Single(g => g.Id == game.Id);
            Assert.That(option.Name, Is.EqualTo($"{game.Name} ({game.Category.Name})"));
        }

        [Test]
        public async Task CreateTournamentFormAsync_ForeignOwner_Throws()
        {
            var shop = await AddShopAsync(dbContext);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateTournamentFormAsync(shop.Id, OtherUserId));

            Assert.That(ex!.Message, Is.EqualTo("You do not own this shop."));
        }

        [Test]
        public void CreateTournamentFormAsync_NotExistingShop_Throws()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateTournamentFormAsync(Guid.NewGuid(), OwnerId));
        }

        [Test]
        public async Task CreateTournamentFormAsync_NotApprovedShop_Throws()
        {
            var shop = await AddShopAsync(dbContext, approved: false);

            var ex = Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateTournamentFormAsync(shop.Id, OwnerId));

            Assert.That(ex!.Message, Is.EqualTo("Shop not found."));
        }

        [Test]
        public async Task DeleteTournamentAsync_Owner_DeletesTournamentWithRegistrations()
        {
            var tournament = await AddOwnTournamentAsync(currentParticipants: 1);
            await AddRegistrationAsync(dbContext, tournament.Id, OtherUserId);

            var shopId = await service.DeleteTournamentAsync(tournament.Id, OwnerId);

            Assert.That(shopId, Is.EqualTo(tournament.ShopId));
            Assert.That(dbContext.Tournament.Any(t => t.Id == tournament.Id), Is.False);
            Assert.That(dbContext.TournamentRegistration.Any(r => r.TournamentId == tournament.Id), Is.False);
        }

        [Test]
        public async Task DeleteTournamentAsync_ForeignOwner_ThrowsAndKeepsTournament()
        {
            var tournament = await AddOwnTournamentAsync();

            Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.DeleteTournamentAsync(tournament.Id, OtherUserId));

            Assert.That(dbContext.Tournament.Any(t => t.Id == tournament.Id), Is.True);
        }

        [Test]
        public void DeleteTournamentAsync_NotExistingTournament_Throws()
        {
            Assert.ThrowsAsync<KeyNotFoundException>(() =>
                service.DeleteTournamentAsync(Guid.NewGuid(), OwnerId));
        }

        [Test]
        public void DeleteTournamentAsync_EmptyId_Throws()
        {
            Assert.ThrowsAsync<KeyNotFoundException>(() =>
                service.DeleteTournamentAsync(Guid.Empty, OwnerId));
        }
    }
}