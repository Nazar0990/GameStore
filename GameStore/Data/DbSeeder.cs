using GameStore.Models;

namespace GameStore.Data;

public static class DbSeeder
{
    public static void Seed(GameStoreContext context)
    {
        if (context.Developers.Any())
            return;


        var developers = new List<Developer>
        {
            new Developer { Name = "Valve", Country = "USA" },
            new Developer { Name = "Mojang Studios", Country = "Sweden" },
            new Developer { Name = "CD Projekt Red", Country = "Poland" },
            new Developer { Name = "Rockstar Games", Country = "USA" },
            new Developer { Name = "Ubisoft", Country = "France" }
        };

        context.Developers.AddRange(developers);
        context.SaveChanges();


        var games = new List<Game>
        {
            new Game
            {
                Title = "Counter-Strike 2",
                Price = 0,
                ReleaseYear = 2023,
                DeveloperId = developers[0].Id
            },

            new Game
            {
                Title = "Half-Life 2",
                Price = 9.99m,
                ReleaseYear = 2004,
                DeveloperId = developers[0].Id
            },

            new Game
            {
                Title = "Minecraft",
                Price = 29.99m,
                ReleaseYear = 2011,
                DeveloperId = developers[1].Id
            },

            new Game
            {
                Title = "The Witcher 3",
                Price = 39.99m,
                ReleaseYear = 2015,
                DeveloperId = developers[2].Id
            },

            new Game
            {
                Title = "Cyberpunk 2077",
                Price = 49.99m,
                ReleaseYear = 2020,
                DeveloperId = developers[2].Id
            },

            new Game
            {
                Title = "GTA V",
                Price = 29.99m,
                ReleaseYear = 2013,
                DeveloperId = developers[3].Id
            },

            new Game
            {
                Title = "Red Dead Redemption 2",
                Price = 59.99m,
                ReleaseYear = 2018,
                DeveloperId = developers[3].Id
            },

            new Game
            {
                Title = "Assassin's Creed Valhalla",
                Price = 44.99m,
                ReleaseYear = 2020,
                DeveloperId = developers[4].Id
            },

            new Game
            {
                Title = "Far Cry 6",
                Price = 39.99m,
                ReleaseYear = 2021,
                DeveloperId = developers[4].Id
            },

            new Game
            {
                Title = "Rainbow Six Siege",
                Price = 19.99m,
                ReleaseYear = 2015,
                DeveloperId = developers[4].Id
            }
        };

        context.Games.AddRange(games);
        context.SaveChanges();


        var customers = new List<Customer>
        {
            new Customer { FullName = "Ivan Petrenko", Email = "ivan@gmail.com" },
            new Customer { FullName = "Oleksandr Kovalenko", Email = "alex@gmail.com" },
            new Customer { FullName = "Andrii Shevchenko", Email = "andrii@gmail.com" },
            new Customer { FullName = "Nazar Bondarenko", Email = "nazar@gmail.com" },
            new Customer { FullName = "Maksym Melnyk", Email = "maksym@gmail.com" },
            new Customer { FullName = "Dmytro Tkachenko", Email = "dmytro@gmail.com" },
            new Customer { FullName = "Artem Boyko", Email = "artem@gmail.com" },
            new Customer { FullName = "Vlad Marchenko", Email = "vlad@gmail.com" }
        };

        context.Customers.AddRange(customers);
        context.SaveChanges();

        var orders = new List<Order>
        {
            new Order { CustomerId = customers[0].Id, OrderDate = new DateTime(2026, 1, 10) },
            new Order { CustomerId = customers[0].Id, OrderDate = new DateTime(2026, 1, 15) },

            new Order { CustomerId = customers[1].Id, OrderDate = new DateTime(2026, 2, 5) },

            new Order { CustomerId = customers[2].Id, OrderDate = new DateTime(2026, 2, 12) },
            new Order { CustomerId = customers[2].Id, OrderDate = new DateTime(2026, 3, 1) },

            new Order { CustomerId = customers[3].Id, OrderDate = new DateTime(2026, 3, 10) },

            new Order { CustomerId = customers[4].Id, OrderDate = new DateTime(2026, 3, 15) },

            new Order { CustomerId = customers[5].Id, OrderDate = new DateTime(2026, 4, 2) },

            new Order { CustomerId = customers[6].Id, OrderDate = new DateTime(2026, 4, 10) },

            new Order { CustomerId = customers[7].Id, OrderDate = new DateTime(2026, 4, 20) }
        };

        context.Orders.AddRange(orders);
        context.SaveChanges();


        var orderItems = new List<OrderItem>
        {
            new OrderItem { OrderId = orders[0].Id, GameId = games[3].Id, Quantity = 1 },
            new OrderItem { OrderId = orders[0].Id, GameId = games[5].Id, Quantity = 1 },

            new OrderItem { OrderId = orders[1].Id, GameId = games[6].Id, Quantity = 1 },
            new OrderItem { OrderId = orders[1].Id, GameId = games[2].Id, Quantity = 2 },

            new OrderItem { OrderId = orders[2].Id, GameId = games[4].Id, Quantity = 1 },
            new OrderItem { OrderId = orders[2].Id, GameId = games[7].Id, Quantity = 1 },

            new OrderItem { OrderId = orders[3].Id, GameId = games[8].Id, Quantity = 1 },
            new OrderItem { OrderId = orders[3].Id, GameId = games[9].Id, Quantity = 1 },

            new OrderItem { OrderId = orders[4].Id, GameId = games[3].Id, Quantity = 1 },
            new OrderItem { OrderId = orders[4].Id, GameId = games[4].Id, Quantity = 1 },

            new OrderItem { OrderId = orders[5].Id, GameId = games[1].Id, Quantity = 2 },
            new OrderItem { OrderId = orders[5].Id, GameId = games[0].Id, Quantity = 1 },

            new OrderItem { OrderId = orders[6].Id, GameId = games[6].Id, Quantity = 1 },
            new OrderItem { OrderId = orders[6].Id, GameId = games[9].Id, Quantity = 1 },

            new OrderItem { OrderId = orders[7].Id, GameId = games[5].Id, Quantity = 1 },
            new OrderItem { OrderId = orders[7].Id, GameId = games[8].Id, Quantity = 1 },

            new OrderItem { OrderId = orders[8].Id, GameId = games[7].Id, Quantity = 1 },
            new OrderItem { OrderId = orders[8].Id, GameId = games[2].Id, Quantity = 1 },

            new OrderItem { OrderId = orders[9].Id, GameId = games[4].Id, Quantity = 1 },
            new OrderItem { OrderId = orders[9].Id, GameId = games[6].Id, Quantity = 1 }
        };

        context.OrderItems.AddRange(orderItems);
        context.SaveChanges();
    }
}