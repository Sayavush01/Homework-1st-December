using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace New_Project
{
    static class OrderService
    {
        public static List<BasketItem> basket = new List<BasketItem>();

        public static void AddToBasket(int productId, int qty)
        {
            foreach (var item in basket)
            {
                if (item.ProductId == productId)
                {
                    item.Quantity += qty;
                    return;
                }
            }

            basket.Add(new BasketItem { ProductId = productId, Quantity = qty });
        }

        public static void MakeOrder()
        {
            if (basket.Count == 0)
            {
                Console.WriteLine("Səbət boşdur.");
                return;
            }

            decimal total = 0;
            foreach (var item in basket)
            {
                var product = ProductService.products.Find(p => p.Id == item.ProductId);
                if (product != null)
                {
                    total += product.Price * item.Quantity;
                }
            }

            Console.WriteLine($"Ümumi məbləğ: {total} AZN");
            basket.Clear();
        }
    }
}
