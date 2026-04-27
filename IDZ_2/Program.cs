using System.Text;

// ══════════════════════════════════════════════════════════
// Точка входа — консольное меню
// ══════════════════════════════════════════════════════════

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Пути к файлам (для твоего варианта)
string dbPath = "orders.db";
string shopsCsv = Path.Combine(AppContext.BaseDirectory, "shops.csv");
string ordersCsv = Path.Combine(AppContext.BaseDirectory, "orders.csv");

// Создаём менеджер БД и инициализируем данные
var db = new DatabaseManager(dbPath);
db.InitializeDatabase(shopsCsv, ordersCsv);

Console.WriteLine();

// Главный цикл меню
string choice;
do
{
    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║        УПРАВЛЕНИЕ ЗАКАЗАМИ           ║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine("║ 1 — Показать все магазины            ║");
    Console.WriteLine("║ 2 — Показать все заказы              ║");
    Console.WriteLine("║ 3 — Добавить заказ                   ║");
    Console.WriteLine("║ 4 — Редактировать заказ              ║");
    Console.WriteLine("║ 5 — Удалить заказ                    ║");
    Console.WriteLine("║ 6 — Отчёты                           ║");
    Console.WriteLine("║ 7 — Фильтр по магазину [ГРУППА Г]    ║");
    Console.WriteLine("║ 8 — Экспорт в CSV [ГРУППА Б]         ║");
    Console.WriteLine("║ 0 — Выход                            ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.Write("Ваш выбор: ");

    choice = Console.ReadLine()?.Trim() ?? "";
    Console.WriteLine();

    switch (choice)
    {
        case "1": ShowShops(db); break;
        case "2": ShowOrders(db); break;
        case "3": AddOrder(db); break;
        case "4": EditOrder(db); break;
        case "5": DeleteOrder(db); break;
        case "6": ReportsMenu(db); break;
        case "7": FilterByShop(db); break;
        case "8": ExportCsv(db); break;
        case "0": Console.WriteLine("До свидания!"); break;
        default: Console.WriteLine("Неверный пункт меню."); break;
    }
    Console.WriteLine();
}
while (choice != "0");

// ══════════════════════════════════════════════════════════
// Функции пунктов меню
// ══════════════════════════════════════════════════════════

static void ShowShops(DatabaseManager db)
{
    Console.WriteLine("--- Все магазины ---");
    var shops = db.GetAllShops();
    foreach (var shop in shops)
        Console.WriteLine(" " + shop);
    Console.WriteLine($"Итого: {shops.Count}");
}

static void ShowOrders(DatabaseManager db)
{
    Console.WriteLine("--- Все заказы ---");
    var orders = db.GetAllOrders();
    foreach (var order in orders)
        Console.WriteLine(" " + order);
    Console.WriteLine($"Итого: {orders.Count}");
}

static void AddOrder(DatabaseManager db)
{
    Console.WriteLine("--- Добавление заказа ---");

    // Показываем магазины, чтобы пользователь выбрал
    Console.WriteLine("Доступные магазины:");
    var shops = db.GetAllShops();
    foreach (var shop in shops)
        Console.WriteLine(" " + shop);

    // Запрос данных у пользователя
    Console.Write("ID магазина: ");
    if (!int.TryParse(Console.ReadLine(), out int shopId))
    {
        Console.WriteLine("Ошибка: введите целое число.");
        return;
    }

    Console.Write("Название товара: ");
    string productName = Console.ReadLine()?.Trim() ?? "";
    if (productName.Length == 0)
    {
        Console.WriteLine("Ошибка: название не может быть пустым.");
        return;
    }

    Console.Write("Стоимость заказа (руб.): ");
    if (!int.TryParse(Console.ReadLine(), out int amounts))
    {
        Console.WriteLine("Ошибка: введите целое число.");
        return;
    }

    try
    {
        var order = new Order(0, shopId, productName, amounts);
        db.AddOrder(order);
        Console.WriteLine("Заказ добавлен.");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}

static void EditOrder(DatabaseManager db)
{
    Console.WriteLine("--- Редактирование заказа ---");
    Console.Write("Введите ID заказа: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Ошибка: введите целое число.");
        return;
    }

    var order = db.GetOrderById(id);
    if (order == null)
    {
        Console.WriteLine($"Заказ с ID={id} не найден.");
        return;
    }

    Console.WriteLine($"Текущие данные: {order}");
    Console.WriteLine("(нажмите Enter, чтобы оставить значение без изменений)");

    // Название товара
    Console.Write($"Название товара [{order.ProductName}]: ");
    string input = Console.ReadLine()?.Trim() ?? "";
    if (input.Length > 0)
        order.ProductName = input;

    // Магазин (показываем список магазинов)
    Console.WriteLine("Доступные магазины:");
    var shops = db.GetAllShops();
    foreach (var shop in shops)
        Console.WriteLine(" " + shop);

    Console.Write($"ID магазина [{order.ShopId}]: ");
    input = Console.ReadLine()?.Trim() ?? "";
    if (input.Length > 0 && int.TryParse(input, out int newShopId))
        order.ShopId = newShopId;

    // Стоимость
    Console.Write($"Стоимость [{order.Amounts}]: ");
    input = Console.ReadLine()?.Trim() ?? "";
    if (input.Length > 0 && int.TryParse(input, out int newAmounts))
    {
        try
        {
            order.Amounts = newAmounts;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
            return;
        }
    }

    db.UpdateOrder(order);
    Console.WriteLine("Данные обновлены.");
}

static void DeleteOrder(DatabaseManager db)
{
    Console.WriteLine("--- Удаление заказа ---");
    Console.Write("Введите ID заказа: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Ошибка: введите целое число.");
        return;
    }

    var order = db.GetOrderById(id);
    if (order == null)
    {
        Console.WriteLine($"Заказ с ID={id} не найден.");
        return;
    }

    Console.Write($"Удалить заказ «{order.ProductName}»? (да/нет): ");
    string confirm = Console.ReadLine()?.Trim().ToLower() ?? "";

    if (confirm == "да")
    {
        db.DeleteOrder(id);
        Console.WriteLine("Заказ удалён.");
    }
    else
    {
        Console.WriteLine("Удаление отменено.");
    }
}

// ══════════════════════════════════════════════════════════
// Подменю отчётов
// ══════════════════════════════════════════════════════════

static void ReportsMenu(DatabaseManager db)
{
    string choice;
    do
    {
        Console.WriteLine("--- Отчёты ---");
        Console.WriteLine(" 1 — Заказы с названиями магазинов");
        Console.WriteLine(" 2 — Количество заказов по магазинам");
        Console.WriteLine(" 3 — Средняя стоимость заказа по магазинам");
        Console.WriteLine(" 0 — Назад");
        Console.Write("Ваш выбор: ");

        choice = Console.ReadLine()?.Trim() ?? "";

        switch (choice)
        {
            case "1": Report1_OrdersWithShops(db); break;
            case "2": Report2_CountByShop(db); break;
            case "3": Report3_AvgAmountByShop(db); break;
            case "0": break;
            default: Console.WriteLine("Неверный пункт."); break;
        }
        Console.WriteLine();
    }
    while (choice != "0");
}

// Отчёт 1: Заказы с названиями магазинов (JOIN)
static void Report1_OrdersWithShops(DatabaseManager db)
{
    new ReportBuilder(db)
        .Query(@"
            SELECT o.product_name, s.shop_name, o.amounts
            FROM orders o
            JOIN shops s ON o.shop_id = s.shop_id
            ORDER BY o.product_name
        ")
        .Title("Заказы по магазинам")
        .Header("Товар", "Магазин", "Сумма (руб.)")
        .ColumnWidths(25, 20, 15)
        .Numbered()
        .Footer("Всего заказов")
        .Print();
}

// Отчёт 2: Количество заказов по магазинам (GROUP BY + COUNT)
static void Report2_CountByShop(DatabaseManager db)
{
    new ReportBuilder(db)
        .Query(@"
            SELECT s.shop_name, COUNT(*) AS cnt
            FROM orders o
            JOIN shops s ON o.shop_id = s.shop_id
            GROUP BY s.shop_name
            ORDER BY s.shop_name
        ")
        .Title("Количество заказов по магазинам")
        .Header("Магазин", "Кол-во заказов")
        .ColumnWidths(25, 15)
        .Print();
}

// Отчёт 3: Средняя стоимость заказа по магазинам (GROUP BY + AVG)
static void Report3_AvgAmountByShop(DatabaseManager db)
{
    new ReportBuilder(db)
        .Query(@"
            SELECT s.shop_name, ROUND(AVG(o.amounts), 2) AS avg_amount
            FROM orders o
            JOIN shops s ON o.shop_id = s.shop_id
            GROUP BY s.shop_name
            ORDER BY avg_amount DESC
        ")
        .Title("Средняя стоимость заказа по магазинам")
        .Header("Магазин", "Средняя сумма (руб.)")
        .ColumnWidths(25, 20)
        .Print();
}

// ══════════════════════════════════════════════════════════
// [ГРУППА Г] Фильтр по магазину
// ══════════════════════════════════════════════════════════

static void FilterByShop(DatabaseManager db)
{
    Console.WriteLine("--- Фильтр по магазину ---");
    Console.WriteLine("Доступные магазины:");
    var shops = db.GetAllShops();
    foreach (var shop in shops)
        Console.WriteLine(" " + shop);

    Console.Write("Введите ID магазина: ");
    if (!int.TryParse(Console.ReadLine(), out int shopId))
    {
        Console.WriteLine("Ошибка: введите целое число.");
        return;
    }

    var orders = db.GetOrdersByShop(shopId);
    if (orders.Count == 0)
    {
        Console.WriteLine("В этом магазине нет заказов.");
        return;
    }

    Console.WriteLine($"\nЗаказы в магазине #{shopId}:");
    foreach (var order in orders)
        Console.WriteLine(" " + order);
    Console.WriteLine($"Итого: {orders.Count}");
}

// ══════════════════════════════════════════════════════════
// [ГРУППА Б] Экспорт в CSV
// ══════════════════════════════════════════════════════════

static void ExportCsv(DatabaseManager db)
{
    string shopsPath = Path.Combine(AppContext.BaseDirectory, "shops_export.csv");
    string ordersPath = Path.Combine(AppContext.BaseDirectory, "orders_export.csv");

    db.ExportToCsv(shopsPath, ordersPath);
}