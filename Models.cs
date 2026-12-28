namespace Prices;

// Пропозиція магазину
public record Offer(string Shop, string Product, string Category, decimal Price, bool InStock);

// Бажана покупка: товар і максимальна ціна
public record WishItem(string Product, decimal MaxPrice);

// Рядок звіту: найдешевша пропозиція товару
public record BestPrice(string Product, string? Shop, decimal? Price, string Status);
