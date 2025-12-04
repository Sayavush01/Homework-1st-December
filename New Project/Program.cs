using System.Text.Json;
using System.Linq;



namespace New_Project
{
    class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; }
        public string Role { get; set; }

    }

    class Program
    {
        static string usersFile = "users.json";
        static string productsFile = "products.json";


        static List<User> users = new List<User>();

        static void Main(string[] args)
        {
            InitFiles();
            LoadUsers();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== Login menyusu =====");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Qeydiyyat");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçiminiz: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Login();
                }
                else if (choice == "2")
                {
                    RegisterUser(false);
                }
                else if (choice == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Yanlış seçim.");
                }
            }
        }

        static void InitFiles()
        {
           
            if (!File.Exists(usersFile))
            {
                File.WriteAllText(usersFile, "[]"); 
            }

           
            if (!File.Exists(productsFile))
            {
                File.WriteAllText(productsFile, "[]");
            }
        }
        static void LoadUsers()
        {
            string json = File.ReadAllText(usersFile);
            List<User> list = JsonSerializer.Deserialize<List<User>>(json);
            if (list != null)
            {
                users = list;
            }
        }

        static void SaveUsers()
        {
            string json = JsonSerializer.Serialize(users);
            File.WriteAllText(usersFile, json);
        }

    }
}