using GameStore.Data;
using Microsoft.EntityFrameworkCore;

namespace GameStore;

internal class Program
{
    static void Main(string[] args)
    {
        using var context = new GameStoreContext();

        DbSeeder.Seed(context);

        while (true)
        {
            Console.Clear();

            Console.WriteLine("========================================");
            Console.WriteLine("          GAME STORE");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("1. Всі ігри з розробниками");
            Console.WriteLine("2. Замовлення з клієнтами та іграми");
            Console.WriteLine("3. Сума кожного замовлення");
            Console.WriteLine("4. Топ 3 найдорожчі ігри");
            Console.WriteLine("5. Клієнти з більш ніж 1 замовленням");
            Console.WriteLine("6. Загальний дохід магазину");
            Console.WriteLine("7. ADO.NET: показати всі ігри");
            Console.WriteLine("8. ADO.NET: додати гру");
            Console.WriteLine("9. ADO.NET: видалити гру");
            Console.WriteLine("0. Вихід");
            Console.WriteLine();
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine() ?? "";

            Console.Clear();

            switch (choice)
            {
                case "1":
                    ShowGamesWithDevelopers(context);
                    break;

                case "2":
                    ShowOrders(context);
                    break;

                case "3":
                    ShowOrderTotals(context);
                    break;

                case "4":
                    ShowTop3Games(context);
                    break;

                case "5":
                    ShowCustomersWithManyOrders(context);
                    break;

                case "6":
                    ShowTotalIncome(context);
                    break;

                case "7":
                    ShowGamesAdoNet();
                    break;

                case "8":
                    AddGameAdoNet();
                    break;

                case "9":
                    DeleteGameAdoNet();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Натисніть Enter для повернення в меню...");
            Console.ReadLine();
        }
    }

    // ========================================
    // 1. ІГРИ З РОЗРОБНИКАМИ
    // ========================================

    static void ShowGamesWithDevelopers(GameStoreContext context)
    {
        Console.WriteLine("=== 1. ВСІ ІГРИ З РОЗРОБНИКАМИ ===");
        Console.WriteLine();

        var games = context.Games
            .Include(g => g.Developer)
            .ToList();

        foreach (var game in games)
        {
            Console.WriteLine(
                $"{game.Id}. {game.Title} | " +
                $"{game.Price:F2}$ | " +
                $"{game.ReleaseYear} | " +
                $"{game.Developer.Name} ({game.Developer.Country})");
        }
    }

    // ========================================
    // 2. ЗАМОВЛЕННЯ З КЛІЄНТАМИ ТА ІГРАМИ
    // ========================================

    static void ShowOrders(GameStoreContext context)
    {
        Console.WriteLine("=== 2. ЗАМОВЛЕННЯ З КЛІЄНТАМИ ТА ІГРАМИ ===");
        Console.WriteLine();

        var orders = context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Game)
            .ToList();

        foreach (var order in orders)
        {
            Console.WriteLine(
                $"Замовлення №{order.Id} | " +
                $"Клієнт: {order.Customer.FullName} | " +
                $"Дата: {order.OrderDate:dd.MM.yyyy}");
            foreach (var item in order.OrderItems)
            {
                Console.WriteLine(
                    $"   {item.Game.Title} | " +
                    $"Ціна: {item.Game.Price:F2}$ | " +
                    $"Кількість: {item.Quantity}");
            }

            Console.WriteLine();
        }
    }

    // ========================================
    // 3. СУМА КОЖНОГО ЗАМОВЛЕННЯ
    // ========================================

    static void ShowOrderTotals(GameStoreContext context)
    {
        Console.WriteLine("=== 3. СУМА КОЖНОГО ЗАМОВЛЕННЯ ===");
        Console.WriteLine();

        var orders = context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Game)
            .ToList();

        foreach (var order in orders)
        {
            decimal total = order.OrderItems
                .Sum(item => item.Game.Price * item.Quantity);

            Console.WriteLine(
                $"Замовлення №{order.Id} | Сума: {total:F2}$");
        }
    }

    // ========================================
    // 4. ТОП 3 НАЙДОРОЖЧІ ІГРИ
    // ========================================

    static void ShowTop3Games(GameStoreContext context)
    {
        Console.WriteLine("=== 4. ТОП 3 НАЙДОРОЖЧІ ІГРИ ===");
        Console.WriteLine();

        var games = context.Games
            .OrderByDescending(g => g.Price)
            .Take(3)
            .ToList();

        int place = 1;

        foreach (var game in games)
        {
            Console.WriteLine(
                $"{place}. {game.Title} | {game.Price:F2}$");

            place++;
        }
    }

    // ========================================
    // 5. КЛІЄНТИ З БІЛЬШ НІЖ 1 ЗАМОВЛЕННЯМ
    // ========================================

    static void ShowCustomersWithManyOrders(GameStoreContext context)
    {
        Console.WriteLine("=== 5. КЛІЄНТИ З БІЛЬШ НІЖ 1 ЗАМОВЛЕННЯМ ===");
        Console.WriteLine();

        var customers = context.Customers
            .Include(c => c.Orders)
            .Where(c => c.Orders.Count > 1)
            .ToList();

        foreach (var customer in customers)
        {
            Console.WriteLine(
                $"{customer.FullName} | " +
                $"{customer.Email} | " +
                $"Замовлень: {customer.Orders.Count}");
        }
    }

    // ========================================
    // 6. ЗАГАЛЬНИЙ ДОХІД
    // ========================================

    static void ShowTotalIncome(GameStoreContext context)
    {
        Console.WriteLine("=== 6. ЗАГАЛЬНИЙ ДОХІД МАГАЗИНУ ===");
        Console.WriteLine();

        decimal totalIncome = context.OrderItems
            .Include(oi => oi.Game)
            .Sum(oi => oi.Game.Price * oi.Quantity);

        Console.WriteLine(
            $"Загальний дохід: {totalIncome:F2}$");
    }

    // ========================================
    // 7. ADO.NET - ПОКАЗАТИ ІГРИ
    // ========================================

    static void ShowGamesAdoNet()
    {
        var ado = new AdoNetManager();

        ado.ShowGames();
    }

    // ========================================
    // 8. ADO.NET - ДОДАТИ ГРУ
    // ========================================

    static void AddGameAdoNet()
    {
        Console.WriteLine("=== 8. ДОДАТИ ГРУ ===");
        Console.WriteLine();

        Console.Write("Назва гри: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("Ціна: ");
        decimal price = decimal.Parse(Console.ReadLine() ?? "0");

        Console.Write("Рік випуску: ");
        int releaseYear = int.Parse(Console.ReadLine() ?? "2026");

        Console.Write("ID розробника: ");
        int developerId = int.Parse(Console.ReadLine() ?? "1");

        var ado = new AdoNetManager();

        ado.AddGame(
            title,
            price,
            releaseYear,
            developerId);
    }

    // ========================================
    // 9. ADO.NET - ВИДАЛИТИ ГРУ
    // ========================================
    static void DeleteGameAdoNet()
    {
        Console.WriteLine("=== 9. ВИДАЛИТИ ГРУ ===");
        Console.WriteLine();

        Console.Write("Введіть ID гри: ");
        int id = int.Parse(Console.ReadLine() ?? "0");

        var ado = new AdoNetManager();

        ado.DeleteGame(id);
    }
}