namespace Prices;

// Три "віддалені" магазини: кожен відповідає зі своєю затримкою
public static class Sources
{
    public static async Task<List<Offer>> LoadTechnoMarketAsync()
    {
        await Task.Delay(1000);
        const string s = "ТехноМаркет";
        return new List<Offer>
        {
            new(s, "Lenovo IdeaPad", "Ноутбуки", 24999, true),
            new(s, "ASUS VivoBook", "Ноутбуки", 27500, false),
            new(s, "Samsung Galaxy A55", "Смартфони", 15999, true),
            new(s, "Xiaomi Redmi 13", "Смартфони", 6999, true),
            new(s, "iPhone 15", "Смартфони", 36999, false),
            new(s, "Мишка Logitech", "Аксесуари", 899, true),
            new(s, "Навушники Sony", "Аксесуари", 2499, true),
            new(s, "Ноутбук Acer Swift", "Ноутбуки", 31000, false)
        };
    }

    public static async Task<List<Offer>> LoadCyfraPlusAsync()
    {
        await Task.Delay(1500);
        const string s = "ЦифраПлюс";
        return new List<Offer>
        {
            new(s, "Lenovo IdeaPad", "Ноутбуки", 23999, true),
            new(s, "ASUS VivoBook", "Ноутбуки", 26900, true),
            new(s, "Samsung Galaxy A55", "Смартфони", 16499, true),
            new(s, "iPhone 15", "Смартфони", 35999, true),
            new(s, "Мишка Logitech", "Аксесуари", 799, false),
            new(s, "Клавіатура HyperX", "Аксесуари", 3299, true),
            new(s, "Ноутбук Acer Swift", "Ноутбуки", 29999, false)
        };
    }

    public static async Task<List<Offer>> LoadElektrosvitAsync()
    {
        await Task.Delay(2000);
        const string s = "Електросвіт";
        return new List<Offer>
        {
            new(s, "Lenovo IdeaPad", "Ноутбуки", 25499, true),
            new(s, "Xiaomi Redmi 13", "Смартфони", 6599, true),
            new(s, "iPhone 15", "Смартфони", 37500, true),
            new(s, "Мишка Logitech", "Аксесуари", 950, true),
            new(s, "Навушники Sony", "Аксесуари", 2299, true),
            new(s, "Клавіатура HyperX", "Аксесуари", 3100, false),
            new(s, "Ноутбук Acer Swift", "Ноутбуки", 30500, false)
        };
    }
}
