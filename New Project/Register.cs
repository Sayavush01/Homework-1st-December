using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace New_Project
{
    class RegisterService
    {
        public User RegisterUser(bool IsAdmin, List<User> users)
        {
            if (IsAdmin)
            {
                Console.WriteLine("\n=== Admin qeydiyyatı ===");
            }
            else
            {
                Console.WriteLine("\n=== Qeydiyyat ===");
            }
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
                    Console.WriteLine("Login 3-16 simvol aralığında olmalıdır");
                    continue;
                }

             

                break;
            }

            string password;
            while (true)
            {
                Console.Write("Parol (6–16, ən az 1 böyük, 1 kiçik və 1 rəqəm): ");
                password = Console.ReadLine();

                if (!IsValidPassword(password))
                {
                    Console.WriteLine("❌ Parol tələblərə cavab vermir.");
                    continue;
                }

                break;
            }

            User newUser = new User();
            newUser.Name = name;
            newUser.Surname = surname;
            newUser.Login = login;
            newUser.Password = password;

            if (IsAdmin)
            {
                newUser.Role = "Admin";
            }
            else
            {
                newUser.Role = "User";
            } 

            return newUser;
        }
        private bool IsValidPassword(string password)
        {
            if (password.Length < 6 || password.Length > 16)
                return false;

            bool hasLower = false, hasUpper = false, hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsLower(c)) hasLower = true;
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsDigit(c)) hasDigit = true;
            }

            return hasLower && hasUpper && hasDigit;
        }
    }
}

