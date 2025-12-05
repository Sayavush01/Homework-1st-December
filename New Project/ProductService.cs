using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace New_Project
{
    static class ProductService
    {
        public static List<Product> products = new List<Product>();

        public static void BrowseProducts()
        {
            Console.WriteLine("\n=== Pizzalar ===");
            foreach (var p in products)
                Console.WriteLine($"{p.Id}. {p.Name} - {p.Price} AZN");

            Console.Write("Id daxil edin (0 geri): ");
            int id = Convert.ToInt32(Console.ReadLine());

            if (id == 0) return;

            var selected = products.Find(p => p.Id == id);

            if (selected == null)
            {
                Console.WriteLine("Tapılmadı.");
                return;
            }

            Console.WriteLine("İnqredientlər: " + selected.Ingredients);

            Console.Write("Say daxil edin: ");
            int qty = Convert.ToInt32(Console.ReadLine());

            OrderService.AddToBasket(selected.Id, qty);
            Console.WriteLine("Səbətə əlavə edildi!");
        }


        public static void CrudMenu()
        {
            while (true)
            {
                Console.WriteLine("\n=== Pizza CRUD ===");
                Console.WriteLine("1. Siyahı");
                Console.WriteLine("2. Əlavə et");
                Console.WriteLine("3. Düzəliş et");
                Console.WriteLine("4. Sil");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    foreach (var p in products)
                    {
                        Console.WriteLine(p.Id + ". " + p.Name + " - " + p.Price + " AZN");
                    }
                }
                else if (secim == "2")
                {
                    AddProduct();
                }
                else if (secim == "3")
                {
                    EditProduct();
                }
                else if (secim == "4")
                {
                    DeleteProduct();
                }
                else if (secim == "0")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Yanlış seçim.");
                }
            }
        }

        static void AddProduct()
        {
            Console.Write("Ad: ");
            string name = Console.ReadLine();
            Console.Write("İnqredientlər: ");
            string ing = Console.ReadLine();
            Console.Write("Qiymət: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            int newId = 1;
            if (products.Count > 0)
            {
                newId = products[products.Count - 1].Id + 1;
            }

            Product p = new Product();
            p.Id = newId;
            p.Name = name;
            p.Ingredients = ing;
            p.Price = price;
            products.Add(p);
            FileService.SaveProducts();
        }

        static void EditProduct()
        {
            Console.Write("Id daxil et: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Product p = null;
            foreach (var product in products)
            {
                if (product.Id == id)
                {
                    p = product;
                }
            }

            if (p == null)
            {
                Console.WriteLine("Tapılmadı.");
                return;
            }

            Console.Write("Yeni ad: ");
            p.Name = Console.ReadLine();
            Console.Write("Yeni inqredientlər: ");
            p.Ingredients = Console.ReadLine();
            Console.Write("Yeni qiymət: ");
            string priceText = Console.ReadLine();
            decimal newPrice;
            if (decimal.TryParse(priceText, out newPrice))
            {
                p.Price = newPrice;
            }

            FileService.SaveProducts();
        }

        static void DeleteProduct()
        {
            Console.Write("Silinən Id: ");
            int id = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    products.RemoveAt(i);
                    break;
                }
            }

            FileService.SaveProducts();
        }
    }
}
