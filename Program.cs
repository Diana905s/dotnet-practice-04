using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Prices;

internal class Program
{
    private const string NotAvailable = "немає в наявності";

    private static readonly List<WishItem> WishList = new()
    {
        new("Lenovo IdeaPad", 24500),
        new("Samsung Galaxy A55", 16000),
        new("Мишка Logitech", 900),
        new("Навушники Sony", 2000),
        new("iPhone 15", 36500)
    };

    private static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var offers = new List<Offer>();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Вихід");
            Console.WriteLine("2 - Завантажити пропозиції (одночасно)");
            Console.WriteLine("3 - Завантажити пропозиції (по черзі)");
            Console.WriteLine("4 - Найдешевша пропозиція кожного товару");
            Console.WriteLine("5 - Статистика за категоріями");
            Console.WriteLine("6 - Пошук за діапазоном цін");
            Console.WriteLine("7 - Список бажань");
            Console.WriteLine("8 - Зберегти звіт у JSON");
            Console.Write("Ваш вибір: ");

            string? choice = Console.ReadLine()?.Trim();
            if (choice == null || choice == "1") return;

            if (choice == "2") offers = await LoadConcurrentAsync();
            else if (choice == "3") offers = await LoadSequentialAsync();
            else if (choice is "4" or "5" or "6" or "7" or "8")
            {
                if (offers.Count == 0)
                {
                    Console.WriteLine("Спочатку завантажте пропозиції (пункт 2 або 3).");
                    continue;
                }
                if (choice == "4") ShowBestPrices(offers);
                else if (choice == "5") ShowStatistics(offers);
                else if (choice == "6") SearchByPrice(offers);
                else if (choice == "7") ShowWishList(offers);
                else await SaveReportAsync(offers);
            }
            else Console.WriteLine("Невідомий пункт меню.");
        }
    }

    // Усі три запити стартують разом: чекаємо лише на найповільніший
    private static async Task<List<Offer>> LoadConcurrentAsync()
    {
        var watch = Stopwatch.StartNew();
        List<Offer>[] results = await Task.WhenAll(
            Sources.LoadTechnoMarketAsync(),
            Sources.LoadCyfraPlusAsync(),
            Sources.LoadElektrosvitAsync());
        watch.Stop();

        List<Offer> offers = results.SelectMany(list => list).ToList();
        Console.WriteLine($"Завантажено {offers.Count} пропозицій за {watch.ElapsedMilliseconds} мс.");
        return offers;
    }

    // Наступний запит стартує після попереднього: затримки додаються
    private static async Task<List<Offer>> LoadSequentialAsync()
    {
        var watch = Stopwatch.StartNew();
        var offers = new List<Offer>();
        offers.AddRange(await Sources.LoadTechnoMarketAsync());
        offers.AddRange(await Sources.LoadCyfraPlusAsync());
        offers.AddRange(await Sources.LoadElektrosvitAsync());
        watch.Stop();

        Console.WriteLine($"Завантажено {offers.Count} пропозицій за {watch.ElapsedMilliseconds} мс.");
        return offers;
    }

    private static List<BestPrice> GetBestPrices(List<Offer> offers) =>
        offers
            .GroupBy(o => o.Product)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                if (!g.Any(o => o.InStock))
                    return new BestPrice(g.Key, null, null, NotAvailable);

                Offer best = g.Where(o => o.InStock).MinBy(o => o.Price)!;
                return new BestPrice(g.Key, best.Shop, best.Price, "в наявності");
            })
            .ToList();

    private static void ShowBestPrices(List<Offer> offers)
    {
        foreach (BestPrice b in GetBestPrices(offers))
            Console.WriteLine(b.Price == null
                ? $"{b.Product}: {b.Status}"
                : $"{b.Product}: {b.Price:F2} грн ({b.Shop})");
    }

    private static void ShowStatistics(List<Offer> offers)
    {
        var statistics = offers
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                Count = g.Count(),
                Min = g.Min(o => o.Price),
                Average = g.Average(o => o.Price),
                Max = g.Max(o => o.Price)
            })
            .OrderBy(x => x.Category);

        foreach (var x in statistics)
            Console.WriteLine($"{x.Category}: кількість {x.Count}, мін. {x.Min:F2}, " +
                              $"середня {x.Average:F2}, макс. {x.Max:F2}");
    }

    private static bool TryReadPrice(string prompt, out decimal price)
    {
        Console.Write(prompt);
        string text = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
        return decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out price);
    }

    private static void SearchByPrice(List<Offer> offers)
    {
        if (!TryReadPrice("Мінімальна ціна: ", out decimal min) ||
            !TryReadPrice("Максимальна ціна: ", out decimal max))
        {
            Console.WriteLine("Ціна має бути невід'ємним числом.");
            return;
        }
        if (min > max)
        {
            Console.WriteLine("Мінімальна ціна не може бути більшою за максимальну.");
            return;
        }

        List<Offer> found = offers
            .Where(o => o.InStock && o.Price >= min && o.Price <= max)
            .OrderBy(o => o.Price)
            .ThenBy(o => o.Shop)
            .ToList();

        if (found.Count == 0) Console.WriteLine("Нічого не знайдено.");
        foreach (Offer o in found)
            Console.WriteLine($"{o.Price:F2} грн - {o.Product} ({o.Shop})");
    }

    private static void ShowWishList(List<Offer> offers)
    {
        var matches =
            from wish in WishList
            join offer in offers on wish.Product equals offer.Product
            where offer.InStock && offer.Price <= wish.MaxPrice
            orderby wish.Product, offer.Price
            select new { wish.Product, wish.MaxPrice, offer.Shop, offer.Price };

        var found = matches.ToList();
        foreach (WishItem wish in WishList)
        {
            Console.WriteLine($"{wish.Product} (до {wish.MaxPrice:F2} грн):");
            var shops = found.Where(m => m.Product == wish.Product).ToList();
            if (shops.Count == 0) Console.WriteLine("   немає відповідних пропозицій");
            foreach (var m in shops)
                Console.WriteLine($"   {m.Price:F2} грн - {m.Shop}");
        }
    }

    private static async Task SaveReportAsync(List<Offer> offers)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
        };
        string json = JsonSerializer.Serialize(GetBestPrices(offers), options);

        try
        {
            await File.WriteAllTextAsync("report.json", json);
            Console.WriteLine($"Звіт збережено: {Path.GetFullPath("report.json")}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Не вдалося записати файл: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Немає доступу до файлу: {ex.Message}");
        }
    }
}
