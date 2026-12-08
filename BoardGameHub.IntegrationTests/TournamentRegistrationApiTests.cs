using BoardGameHub.Data;
using BoardGameHub.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text.RegularExpressions;

namespace BoardGameHub.IntegrationTests
{
    [TestFixture]
    public class TournamentRegistrationApiTests
    {
        private const string UserEmail = "user@abv.bg";
        private const string UserPassword = "123456";

        private static readonly Regex CsrfMetaRegex =
            new("<meta name=\"csrf-token\" content=\"([^\"]+)\"", RegexOptions.Compiled);

        private BoardGameHubWebApplicationFactory factory = null!;
        private HttpClient client = null!;

        [SetUp]
        public void SetUp()
        {
            factory = new BoardGameHubWebApplicationFactory();
            client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = true
            });
        }

        [TearDown]
        public void TearDown()
        {
            client.Dispose();
            factory.Dispose();
        }

        [Test]
        public async Task LoggedInUser_JoinsTournamentThroughApi_RegistrationIsSavedAndParticipantsIncrease()
        {
            var tournamentId = await SeedOpenTournamentAsync(maxParticipants: 4);

            await LoginAsync(UserEmail, UserPassword);
            var csrfToken = await GetCsrfTokenAsync("/");

            var request = new HttpRequestMessage(HttpMethod.Post, $"/api/TournamentRegistrationApi/{tournamentId}");
            request.Headers.Add("RequestVerificationToken", csrfToken);
            var response = await client.SendAsync(request);

            var body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
            Assert.That(body, Does.Contain(tournamentId.ToString()));

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BoardGameHubDbContext>();
            var userId = (await scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>()
                .FindByEmailAsync(UserEmail))!.Id;

            var registrationExists = await db.TournamentRegistration
                .AnyAsync(r => r.TournamentId == tournamentId && r.UserId == userId);
            var tournament = await db.Tournament
                .AsNoTracking()
                .SingleAsync(t => t.Id == tournamentId);

            Assert.Multiple(() =>
            {
                Assert.That(registrationExists, Is.True);
                Assert.That(tournament.CurrentParticipants, Is.EqualTo(1));
            });
        }

        [Test]
        public async Task AnonymousUser_CannotJoinTournament_IsRedirectedToLogin()
        {
            var tournamentId = await SeedOpenTournamentAsync(maxParticipants: 4);

            var response = await client.PostAsync($"/api/TournamentRegistrationApi/{tournamentId}", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Redirect));
            Assert.That(response.Headers.Location?.ToString(), Does.Contain("/Identity/Account/Login"));

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BoardGameHubDbContext>();
            Assert.That(await db.TournamentRegistration.AnyAsync(r => r.TournamentId == tournamentId), Is.False);
        }

        private async Task<Guid> SeedOpenTournamentAsync(int maxParticipants)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BoardGameHubDbContext>();

            var shop = new Shop
            {
                Name = "Integration Shop " + Guid.NewGuid(),
                Description = "Shop for integration tests",
                Owner = "Integration Owner",
                ApprovalStatus = true
            };

            var game = new Game
            {
                Name = "Integration Game " + Guid.NewGuid(),
                MinParticipants = 2,
                MaxParticipants = maxParticipants,
                Category = new Category { Name = "Integration Category " + Guid.NewGuid() }
            };

            var tournament = new Tournament
            {
                Title = "Integration Tournament",
                Description = "Tournament for integration tests",
                StartDateAndTime = DateTime.Now.AddDays(7),
                MaxParticipants = maxParticipants,
                CurrentParticipants = 0,
                Status = true,
                Shop = shop,
                Game = game
            };

            db.Tournament.Add(tournament);
            await db.SaveChangesAsync();

            return tournament.Id;
        }

        private async Task LoginAsync(string email, string password)
        {
            var antiForgeryToken = await GetCsrfTokenAsync("/Identity/Account/Login");

            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.RememberMe"] = "false",
                ["__RequestVerificationToken"] = antiForgeryToken
            });

            var response = await client.PostAsync("/Identity/Account/Login", form);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Redirect),
                "Login failed: " + await response.Content.ReadAsStringAsync());
        }

        private async Task<string> GetCsrfTokenAsync(string url)
        {
            var html = await client.GetStringAsync(url);
            var match = CsrfMetaRegex.Match(html);

            Assert.That(match.Success, Is.True, $"csrf-token meta tag not found on {url}");
            return WebUtility.HtmlDecode(match.Groups[1].Value);
        }
    }
}
