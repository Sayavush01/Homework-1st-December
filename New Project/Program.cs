using System;



namespace New_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            FileService.InitFiles();
            FileService.LoadUsers();
            FileService.LoadProducts();

            if (UserService.users.Count == 0)
            {
                Console.WriteLine("Sistemə ilk giriş. Admin yaradın.");
                UserService.RegisterUser(true);
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== Login menyusu =====");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Qeydiyyat");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçim: ");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    MenuService.Login();
                }
                else if (secim == "2")
                {
                    UserService.RegisterUser(false);
                }
                else if (secim == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Yanlış seçim.");
                }
            }
        }
    }
}

