using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Управление базой данных SQLite.
/// Инкапсулирует все операции с БД: создание таблиц,
/// импорт CSV, CRUD-операции, выполнение запросов для отчётов.
/// </summary>
class DatabaseManager
{
    private string _connectionString;

    /// <summary>
    /// Конструктор. Принимает путь к файлу БД.
    /// </summary>
    public DatabaseManager(string dbPath)
    {
        _connectionString = $"Data Source={dbPath}";
    }

    // ========== Инициализация ==========

    /// <summary>
    /// Создаёт таблицы (если не существуют) и загружает CSV при первом запуске
    /// </summary>
    public void InitializeDatabase(string shopsCsvPath, string ordersCsvPath)
    {
        CreateTables();

        // Импорт только если таблицы пусты
        if (GetAllShops().Count == 0 && File.Exists(shopsCsvPath))
        {
            ImportShopsFromCsv(shopsCsvPath);
            Console.WriteLine($"[OK] Загружены магазины из {shopsCsvPath}");
        }

        if (GetAllOrders().Count == 0 && File.Exists(ordersCsvPath))
        {
            ImportOrdersFromCsv(ordersCsvPath);
            Console.WriteLine($"[OK] Загружены заказы из {ordersCsvPath}");
        }
    }

    /// <summary>
    /// Создание таблиц
    /// </summary>
    private void CreateTables()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS shops (
                shop_id INTEGER PRIMARY KEY AUTOINCREMENT,
                shop_name TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS orders (
                order_id INTEGER PRIMARY KEY AUTOINCREMENT,
                shop_id INTEGER NOT NULL,
                product_name TEXT NOT NULL,
                amounts INTEGER NOT NULL,
                FOREIGN KEY (shop_id) REFERENCES shops(shop_id)
            );
        ";
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Импорт магазинов из CSV
    /// </summary>
    private void ImportShopsFromCsv(string path)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        string[] lines = File.ReadAllLines(path);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');
            if (parts.Length < 2) continue;

            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO shops (shop_id, shop_name) VALUES (@id, @name)";
            cmd.Parameters.AddWithValue("@id", int.Parse(parts[0]));
            cmd.Parameters.AddWithValue("@name", parts[1]);
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Импорт заказов из CSV
    /// </summary>
    private void ImportOrdersFromCsv(string path)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        string[] lines = File.ReadAllLines(path);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');
            if (parts.Length < 4) continue;

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO orders (order_id, shop_id, product_name, amounts)
                VALUES (@id, @shopId, @name, @amounts)";
            cmd.Parameters.AddWithValue("@id", int.Parse(parts[0]));
            cmd.Parameters.AddWithValue("@shopId", int.Parse(parts[1]));
            cmd.Parameters.AddWithValue("@name", parts[2]);
            cmd.Parameters.AddWithValue("@amounts", int.Parse(parts[3]));
            cmd.ExecuteNonQuery();
        }
    }

    // ========== Чтение данных ==========

    /// <summary>
    /// Получить все магазины
    /// </summary>
    public List<Shop> GetAllShops()
    {
        var result = new List<Shop>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT shop_id, shop_name FROM shops ORDER BY shop_id";
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new Shop(
                reader.GetInt32(0),
                reader.GetString(1)));
        }
        return result;
    }

    /// <summary>
    /// Получить все заказы
    /// </summary>
    public List<Order> GetAllOrders()
    {
        var result = new List<Order>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT order_id, shop_id, product_name, amounts FROM orders ORDER BY order_id";
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new Order(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetInt32(3)));
        }
        return result;
    }

    /// <summary>
    /// Получить заказ по Id
    /// </summary>
    public Order GetOrderById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT order_id, shop_id, product_name, amounts FROM orders WHERE order_id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Order(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetInt32(3));
        }
        return null;
    }

    // ========== Изменение данных ==========

    /// <summary>
    /// Добавить заказ (Id генерируется автоматически)
    /// </summary>
    public void AddOrder(Order order)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO orders (shop_id, product_name, amounts)
            VALUES (@shopId, @name, @amounts)";
        cmd.Parameters.AddWithValue("@shopId", order.ShopId);
        cmd.Parameters.AddWithValue("@name", order.ProductName);
        cmd.Parameters.AddWithValue("@amounts", order.Amounts);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Обновить данные заказа
    /// </summary>
    public void UpdateOrder(Order order)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE orders 
                        SET shop_id = @shopId, 
                            product_name = @name, 
                            amounts = @amounts 
                        WHERE order_id = @id";
        cmd.Parameters.AddWithValue("@id", order.Id);
        cmd.Parameters.AddWithValue("@shopId", order.ShopId);
        cmd.Parameters.AddWithValue("@name", order.ProductName);
        cmd.Parameters.AddWithValue("@amounts", order.Amounts);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Удалить заказ по Id
    /// </summary>
    public void DeleteOrder(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM orders WHERE order_id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // ========== Выполнение произвольного запроса (для отчётов) ==========

    /// <summary>
    /// Выполняет SQL-запрос и возвращает имена столбцов и строки результата.
    /// Используется классом ReportBuilder.
    /// </summary>
    public (string[] columns, List<string[]> rows) ExecuteQuery(string sql)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        using var reader = cmd.ExecuteReader();

        // Имена столбцов
        string[] columns = new string[reader.FieldCount];
        for (int i = 0; i < reader.FieldCount; i++)
            columns[i] = reader.GetName(i);

        // Строки данных
        var rows = new List<string[]>();
        while (reader.Read())
        {
            string[] row = new string[reader.FieldCount];
            for (int i = 0; i < reader.FieldCount; i++)
                row[i] = reader.GetValue(i)?.ToString() ?? "";
            rows.Add(row);
        }
        return (columns, rows);
    }

    // ========== [ГРУППА Б] Экспорт в CSV ==========

    /// <summary>
    /// Экспорт обеих таблиц в CSV-файлы
    /// </summary>
    public void ExportToCsv(string shopsPath, string ordersPath)
    {
        // Экспорт магазинов
        var shopsLines = new List<string>();
        shopsLines.Add("shop_id;shop_name");
        foreach (var shop in GetAllShops())
            shopsLines.Add($"{shop.Id};{shop.Name}");
        File.WriteAllLines(shopsPath, shopsLines.ToArray());

        // Экспорт заказов
        var ordersLines = new List<string>();
        ordersLines.Add("order_id;shop_id;product_name;amounts");
        foreach (var order in GetAllOrders())
            ordersLines.Add($"{order.Id};{order.ShopId};{order.ProductName};{order.Amounts}");
        File.WriteAllLines(ordersPath, ordersLines.ToArray());

        Console.WriteLine($"Магазины экспортированы в: {shopsPath}");
        Console.WriteLine($"Заказы экспортированы в: {ordersPath}");
    }

    // ========== [ГРУППА Г] Фильтр по магазину ==========

    /// <summary>
    /// Получить заказы конкретного магазина
    /// </summary>
    public List<Order> GetOrdersByShop(int shopId)
    {
        var result = new List<Order>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT order_id, shop_id, product_name, amounts
            FROM orders
            WHERE shop_id = @shopId
            ORDER BY product_name";
        cmd.Parameters.AddWithValue("@shopId", shopId);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new Order(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetInt32(3)));
        }
        return result;
    }
}