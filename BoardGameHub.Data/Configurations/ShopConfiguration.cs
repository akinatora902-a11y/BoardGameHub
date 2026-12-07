using Microsoft.EntityFrameworkCore;
using BoardGameHub.Data.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BoardGameHub.Data.Configurations
{
    public class ShopConfiguration : IEntityTypeConfiguration<Shop>
    {
        public void Configure(EntityTypeBuilder<Shop> builder)
        {
            builder.HasData(
               new Shop
               {
                   Id = Guid.Parse("b0000000-0000-0000-0000-000000000001"),
                   Name = "Dice & Dragons",
                   Description = "Board game store and play space in the city center.",
                   ApprovalStatus = true,
                   Owner = "Ivan Petrov"
               },
               new Shop
               {
                   Id = Guid.Parse("b0000000-0000-0000-0000-000000000002"),
                   Name = "Meeple Corner",
                   Description = "Cozy cafe with a large collection of board games.",
                   ApprovalStatus = true,
                   Owner = "Maria Georgieva"
               },
               new Shop
               {
                   Id = Guid.Parse("b0000000-0000-0000-0000-000000000003"),
                   Name = "Tabletop Club",
                   Description = "Community club that hosts weekly game nights.",
                   ApprovalStatus = false,
                   Owner = "Georgi Dimitrov"
               },
               new Shop
               {
                   Id = Guid.Parse("b0000000-0000-0000-0000-000000000004"),
                   Name = "Rolling Dice Cafe",
                   Description = "Relaxed cafe with more than 200 board games to play on the spot.",
                   ApprovalStatus = true,
                   Owner = "Nikolay Stoyanov"
               },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000005"),
                    Name = "Castle & Cards",
                    Description = "Card and strategy games store with regular Magic and Catan nights.",
                    ApprovalStatus = true,
                    Owner = "Elena Koleva"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000006"),
                    Name = "Pawn & Pixel",
                    Description = "Board games, miniatures and a quiet corner for chess tournaments.",
                    ApprovalStatus = true,
                    Owner = "Dimitar Hristov"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000007"),
                    Name = "The Meeple House",
                    Description = "Family friendly game space with a big collection of co-op games.",
                    ApprovalStatus = true,
                    Owner = "Svetla Ivanova"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000008"),
                    Name = "Dragon's Den Games",
                    Description = "Fantasy and role-playing games shop with weekly campaigns.",
                    ApprovalStatus = true,
                    Owner = "Plamen Angelov"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000009"),
                    Name = "Board Game Harbour",
                    Description = "Seaside store with party games and tournaments every weekend.",
                    ApprovalStatus = true,
                    Owner = "Vera Todorova"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000010"),
                    Name = "Roll for Initiative",
                    Description = "Role-playing games, dice and miniatures with a play area in the back.",
                    ApprovalStatus = true,
                    Owner = "Boyan Petkov"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000011"),
                    Name = "Settlers' Square",
                    Description = "Everything for Catan fans, with weekly trading and building nights.",
                    ApprovalStatus = true,
                    Owner = "Rositsa Marinova"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000012"),
                    Name = "The Wooden Meeple",
                    Description = "Handmade wooden game pieces and a large selection of strategy games.",
                    ApprovalStatus = true,
                    Owner = "Kaloyan Iliev"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000013"),
                    Name = "Checkmate Corner",
                    Description = "Chess, checkers and classic two-player games with regular tournaments.",
                    ApprovalStatus = true,
                    Owner = "Anelia Dobreva"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000014"),
                    Name = "Cardboard Kingdom",
                    Description = "Euro games, deck builders and a friendly team that teaches new games.",
                    ApprovalStatus = true,
                    Owner = "Hristo Vasilev"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000015"),
                    Name = "Game Night Garage",
                    Description = "A big open space with long tables, snacks and over 300 games to try.",
                    ApprovalStatus = true,
                    Owner = "Tsvetelina Nikolova"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000016"),
                    Name = "Orc & Elf Hobby Shop",
                    Description = "Fantasy miniatures, paints and war games for beginners and veterans.",
                    ApprovalStatus = true,
                    Owner = "Stefan Kirilov"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000017"),
                    Name = "Puzzle & Play",
                    Description = "Family games, jigsaw puzzles and cooperative games for all ages.",
                    ApprovalStatus = true,
                    Owner = "Mihaela Yordanova"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000018"),
                    Name = "Dungeon Master's Cellar",
                    Description = "Basement club for tabletop role-playing campaigns and one-shot nights.",
                    ApprovalStatus = true,
                    Owner = "Radoslav Ganev"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000019"),
                    Name = "Lucky Dice Lounge",
                    Description = "Cozy lounge with party games, drinks and themed game evenings.",
                    ApprovalStatus = true,
                    Owner = "Desislava Stoeva"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000020"),
                    Name = "Strategy Station",
                    Description = "Heavy strategy and war games with a library you can borrow from.",
                    ApprovalStatus = true,
                    Owner = "Vladimir Tsonev"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000021"),
                    Name = "Meeples & Mugs",
                    Description = "Coffee shop where you can play any game from the shelf for free.",
                    ApprovalStatus = true,
                    Owner = "Gergana Paneva"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000022"),
                    Name = "The Rook & Raven",
                    Description = "Quiet shop with classic and abstract games, plus a reading corner.",
                    ApprovalStatus = true,
                    Owner = "Aleksandar Mitev"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000023"),
                    Name = "Tabletop Tavern",
                    Description = "Tavern-style place with medieval decor and fantasy board games.",
                    ApprovalStatus = true,
                    Owner = "Yoana Slavova"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000024"),
                    Name = "Dice Tower",
                    Description = "Specialized dice and accessories shop with a small playing area.",
                    ApprovalStatus = true,
                    Owner = "Ivaylo Zhelev"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000025"),
                    Name = "Family Game Hub",
                    Description = "Games for children and parents, with weekend workshops for kids.",
                    ApprovalStatus = true,
                    Owner = "Silvia Angelova"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000026"),
                    Name = "Black Pawn Games",
                    Description = "Competitive card games and tournaments held every Friday evening.",
                    ApprovalStatus = true,
                    Owner = "Todor Rusev"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000027"),
                    Name = "Quest & Craft",
                    Description = "New shop planning a launch event with crafting and adventure games.",
                    ApprovalStatus = false,
                    Owner = "Petya Hadzhieva"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000028"),
                    Name = "Starlight Board Games",
                    Description = "Space-themed games and a planetarium-style play room, opening soon.",
                    ApprovalStatus = false,
                    Owner = "Emil Borisov"
                },
                new Shop
                {
                    Id = Guid.Parse("b0000000-0000-0000-0000-000000000029"),
                    Name = "The Last Meeple",
                    Description = "Neighborhood club with a well-loved collection and monthly game jams.",
                    ApprovalStatus = true,
                    Owner = "Nadezhda Kostova"
                }
           );
        }
    }
}
