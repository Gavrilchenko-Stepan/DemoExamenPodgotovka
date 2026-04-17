using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLibrary
{
    public class DB
    {
        private static string connStr = "Server=localhost;Port=3306;Database=shoe_store;Uid=root;Pwd=vertrigo;";

        private static DataTable Query(string sql)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        private static string EscapeSql(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("'", "''");
        }

        // --- Пользователи ---
        public static User GetUser(string login, string password)
        {
            string sql = $"SELECT id, role, full_name, login, password FROM users WHERE login='{EscapeSql(login)}' AND password='{EscapeSql(password)}'";
            DataTable dt = Query(sql);
            if (dt.Rows.Count == 0) return null;
            DataRow row = dt.Rows[0];
            return new User
            {
                Id = Convert.ToInt32(row["id"]),
                Role = row["role"].ToString(),
                FullName = row["full_name"].ToString(),
                Login = row["login"].ToString(),
                Password = row["password"].ToString()
            };
        }

        public static User GetGuestUser() => new User { Role = "Гость", FullName = "Гость" };

        // --- Товары ---
        public static List<Product> GetProducts(string search, string supplierFilter, string sort)
        {
            string sql = "SELECT article, name, unit, price, supplier, manufacturer, category, current_discount, stock_quantity, description, photo FROM products WHERE 1=1";
            if (!string.IsNullOrEmpty(search))
                sql += $" AND (name LIKE '%{EscapeSql(search)}%' OR description LIKE '%{EscapeSql(search)}%' OR category LIKE '%{EscapeSql(search)}%' OR manufacturer LIKE '%{EscapeSql(search)}%' OR supplier LIKE '%{EscapeSql(search)}%')";
            if (!string.IsNullOrEmpty(supplierFilter) && supplierFilter != "Все поставщики")
                sql += $" AND supplier = '{EscapeSql(supplierFilter)}'";
            if (sort == "Цена ↑") sql += " ORDER BY price";
            else if (sort == "Цена ↓") sql += " ORDER BY price DESC";
            else if (sort == "Остаток ↑") sql += " ORDER BY stock_quantity";
            else if (sort == "Остаток ↓") sql += " ORDER BY stock_quantity DESC";
            else sql += " ORDER BY name";

            DataTable dt = Query(sql);
            List<Product> products = new List<Product>();
            foreach (DataRow row in dt.Rows)
            {
                products.Add(new Product
                {
                    Article = row["article"].ToString(),
                    Name = row["name"].ToString(),
                    Unit = row["unit"].ToString(),
                    Price = Convert.ToDecimal(row["price"]),
                    Supplier = row["supplier"]?.ToString(),
                    Manufacturer = row["manufacturer"]?.ToString(),
                    Category = row["category"]?.ToString(),
                    CurrentDiscount = Convert.ToInt32(row["current_discount"]),
                    StockQuantity = Convert.ToInt32(row["stock_quantity"]),
                    Description = row["description"]?.ToString(),
                    Photo = row["photo"]?.ToString()
                });
            }
            return products;
        }

        public static Product GetProductByArticle(string article)
        {
            DataTable dt = Query($"SELECT * FROM products WHERE article = '{EscapeSql(article)}'");
            if (dt.Rows.Count == 0) return null;
            DataRow row = dt.Rows[0];
            return new Product
            {
                Article = row["article"].ToString(),
                Name = row["name"].ToString(),
                Unit = row["unit"].ToString(),
                Price = Convert.ToDecimal(row["price"]),
                Supplier = row["supplier"]?.ToString(),
                Manufacturer = row["manufacturer"]?.ToString(),
                Category = row["category"]?.ToString(),
                CurrentDiscount = Convert.ToInt32(row["current_discount"]),
                StockQuantity = Convert.ToInt32(row["stock_quantity"]),
                Description = row["description"]?.ToString(),
                Photo = row["photo"]?.ToString()
            };
        }

        // --- Вспомогательные методы для выпадающих списков ---
        public static List<string> GetSuppliers()
        {
            List<string> suppliers = new List<string>();
            DataTable dt = Query("SELECT DISTINCT supplier FROM products WHERE supplier IS NOT NULL AND supplier != ''");
            foreach (DataRow row in dt.Rows)
                suppliers.Add(row["supplier"].ToString());
            return suppliers;
        }

        public static List<string> GetCategories()
        {
            List<string> categories = new List<string>();
            DataTable dt = Query("SELECT DISTINCT category FROM products WHERE category IS NOT NULL AND category != ''");
            foreach (DataRow row in dt.Rows)
                categories.Add(row["category"].ToString());
            return categories;
        }

        public static List<string> GetManufacturers()
        {
            List<string> manufacturers = new List<string>();
            DataTable dt = Query("SELECT DISTINCT manufacturer FROM products WHERE manufacturer IS NOT NULL AND manufacturer != ''");
            foreach (DataRow row in dt.Rows)
                manufacturers.Add(row["manufacturer"].ToString());
            return manufacturers;
        }
    }
}
