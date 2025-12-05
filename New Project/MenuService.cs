using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

using System;
using System.Collections.Generic;

using System;

namespace New_Project
{
    static class MenuService
    {
        public static void Login()
        {
            Console.Write("\nLogin: ");
            string login = Console.ReadLine();
            Console.Write("Parol: ");
            string password = Console.ReadLine();

            User user = UserService.FindUser(login, password);
            if (user == null)
            {
                Console.WriteLine("Yanlış login və ya parol.");
                return;
            }

            Console.WriteLine("Xoş gəlmisiniz " + user.Name + " " + user.Surname);

            if (user.IsAdmin)
            {
                AdminMenu();
            }
            else
            {
                UserMenu();
            }
        }

        static void UserMenu()
        {
            while (true)
            {
                Console.WriteLine("\n===== User menyusu =====");
                Console.WriteLine("1. Pizzalara bax");
                Console.WriteLine("2. Sifariş ver");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    ProductService.BrowseProducts();
                }
                else if (secim == "2")
                {
                    OrderService.MakeOrder();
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

        static void AdminMenu()
        {
            while (true)
            {
                Console.WriteLine("\n===== Admin menyusu =====");
                Console.WriteLine("1. Pizzalara bax");
                Console.WriteLine("2. Sifariş ver");
                Console.WriteLine("3. Pizzalar CRUD");
                Console.WriteLine("4. Userlər CRUD");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    ProductService.BrowseProducts();
                }
                else if (secim == "2")
                {
                    OrderService.MakeOrder();
                }
                else if (secim == "3")
                {
                    ProductService.CrudMenu();
                }
                else if (secim == "4")
                {
                    UserService.CrudMenu();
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
    }
}
