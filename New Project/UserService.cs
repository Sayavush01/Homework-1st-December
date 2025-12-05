using System;
using System.Collections.Generic;

namespace New_Project
{
    static class UserService
    {
        public static List<User> users = new List<User>();

        public static User FindUser(string login, string password)
        {
            foreach (var user in users)
            {
                if (user.Login == login && user.Password == password)
                {
                    return user;
                }
            }
            return null;
        }

        static bool PasswordValid(string password)
        {
            if (password.Length < 6 || password.Length > 16)
            {
                return false;
            }

            bool upper = false;
            bool lower = false;
            bool digit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                {
                    upper = true;
                }
                else if (char.IsLower(c))
                {
                    lower = true;
                }
                else if (char.IsDigit(c))
                {
                    digit = true;
                }
            }

            return upper && lower && digit;
        }

        public static void RegisterUser(bool isAdmin)
        {
            Console.Write("Ad: ");
            string name = Console.ReadLine();
            Console.Write("Soyad: ");
            string surname = Console.ReadLine();

            string login;
            while (true)
            {
                Console.Write("Login: ");
                login = Console.ReadLine();

                if (login.Length < 3 || login.Length > 16)
                {
                    Console.WriteLine("Login uzunluğu səhvdir.");
                    continue;
                }

                bool exists = false;
                foreach (var u in users)
                {
                    if (u.Login == login)
                    {
                        exists = true;
                    }
                }

                if (exists)
                {
                    Console.WriteLine("Bu login mövcuddur.");
                    continue;
                }

                break;
            }

            string password;
            while (true)
            {
                Console.Write("Parol: ");
                password = Console.ReadLine();

                if (!PasswordValid(password))
                {
                    Console.WriteLine("Parol formatı səhvdir.");
                    continue;
                }

                break;
            }

            int newId = 1;
            if (users.Count > 0)
            {
                newId = users[users.Count - 1].Id + 1;
            }

            User user = new User();
            user.Id = newId;
            user.Name = name;
            user.Surname = surname;
            user.Login = login;
            user.Password = password;
            user.Role = isAdmin ? "Admin" : "User";

            users.Add(user);
            FileService.SaveUsers();
        }

        public static void CrudMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== User CRUD =====");
                Console.WriteLine("1. Siyahı");
                Console.WriteLine("2. Yeni user");
                Console.WriteLine("3. Rol dəyiş");
                Console.WriteLine("4. Sil");
                Console.WriteLine("0. Geri");
                Console.Write("Seçim: ");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    foreach (var u in users)
                    {
                        Console.WriteLine(u.Id + ". " + u.Name + " " + u.Surname + " (" + u.Role + ")");
                    }
                }
                else if (secim == "2")
                {
                    RegisterUser(false);
                }
                else if (secim == "3")
                {
                    Console.Write("Id daxil et: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    foreach (var u in users)
                    {
                        if (u.Id == id)
                        {
                            Console.Write("Yeni rol (Admin/User): ");
                            u.Role = Console.ReadLine();
                        }
                    }

                    FileService.SaveUsers();
                }
                else if (secim == "4")
                {
                    Console.Write("Silinən Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    for (int i = 0; i < users.Count; i++)
                    {
                        if (users[i].Id == id)
                        {
                            users.RemoveAt(i);
                            break;
                        }
                    }

                    FileService.SaveUsers();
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
