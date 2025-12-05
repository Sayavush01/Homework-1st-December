using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;


namespace New_Project
{
    static class FileService
    {
        static string usersFile = "Users.json";
        static string productsFile = "Products.json";

        public static void InitFiles()
        {
            if (!File.Exists(usersFile))
            {
                using (StreamWriter sw = new StreamWriter(usersFile))
                {
                    sw.Write("[]");
                }
            }

            if (!File.Exists(productsFile))
            {
                using (StreamWriter sw = new StreamWriter(productsFile))
                {
                    sw.Write("[]");
                }
            }
        }

        public static void LoadUsers()
        {
            List<User> list = null;

            using (StreamReader sr = new StreamReader(usersFile))
            {
                string json = sr.ReadToEnd();
                list = JsonSerializer.Deserialize<List<User>>(json);
            }

            if (list != null)
                UserService.users = list;
        }

        public static void SaveUsers()
        {
            string json = JsonSerializer.Serialize(UserService.users);

            using (StreamWriter sw = new StreamWriter(usersFile))
            {
                sw.Write(json);
            }
        }

        public static void LoadProducts()
        {
            List<Product> list = null;

            using (StreamReader sr = new StreamReader(productsFile))
            {
                string json = sr.ReadToEnd();
                list = JsonSerializer.Deserialize<List<Product>>(json);
            }

            if (list == null || list.Count == 0)
            {
                ProductService.products = GetDefaultProducts();
                SaveProducts();
            }
            else
            {
                ProductService.products = list;
            }
        }

        public static void SaveProducts()
        {
            string json = JsonSerializer.Serialize(ProductService.products);

            using (StreamWriter sw = new StreamWriter(productsFile))
            {
                sw.Write(json);
            }
        }

        private static List<Product> GetDefaultProducts()
        {
            return new List<Product>
            {
                new Product { Id = 1, Name = "Margarita",
                    Ingredients = "Pomidor sousu, pendir, reyhan", Price = 8.5m },
                new Product { Id = 2, Name = "Pepperoni",
                    Ingredients = "Pomidor sousu, pendir, kolbasa", Price = 10m },
                new Product { Id = 3, Name = "Vegetarian",
                    Ingredients = "Pomidor sousu, pendir, tərəvəzlər", Price = 9m }
            };
        }
    }
}
