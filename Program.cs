using System.Net;
using System.Text;
using System.Security.Cryptography;
namespace electronics_store
{
    internal class Authorization
    {
        
            private static string HashPassword(string password)
            {
                using (var sha256 = SHA256.Create())
                {
                    var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                    return Convert.ToBase64String(bytes);
                }
            }

            public static void Register()
            {
                Console.WriteLine("\n--- РЕЄСТРАЦІЯ ---");
                Console.Write("Введіть Email: ");
                string email = Console.ReadLine().Trim();

                List<User> users = CSV.LoadUsers();
                if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Користувач з таким Email вже існує!");
                    return;
                }

                Console.Write("Введіть пароль: ");
                string password = Console.ReadLine();

                User newUser = new User
                {
                    Email = email,
                    PasswordHash = HashPassword(password)
                };

                CSV.AppendUser(newUser);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Реєстрація успішна! Тепер ви можете увійти.");
                Console.ResetColor();
            }

            public static bool Login()
            {
                Console.WriteLine("\n--- АВТОРИЗАЦІЯ ---");
                Console.Write("Email: ");
                string email = Console.ReadLine();
                Console.Write("Пароль: ");
                string pass = Console.ReadLine();

                string inputHash = HashPassword(pass);
                List<User> users = CSV.LoadUsers();

                var user = users.FirstOrDefault(u => u.Email == email && u.PasswordHash == inputHash);

                if (!user.Equals(default(User)))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Вітаємо, {user.Email}!");
                    Console.ResetColor();
                    return true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Невірний логін або пароль.");
                    Console.ResetColor();
                    return false;
                }
            }

            public static class CSV
            {
                private const string ProductsFile = "products.csv";
                private const string UsersFile = "users.csv";
                private const string ProductHeader = "Id,Name,Price,Quantity,Category";
                private const string UserHeader = "Id,Username,Password";

                public static List<Product> LoadProducts()
                {
                    var list = new List<Product>();

                    if (!File.Exists(ProductsFile))
                    {
                        File.WriteAllText(ProductsFile, ProductHeader + Environment.NewLine);
                        return list;
                    }

                    var lines = File.ReadAllLines(ProductsFile);
                    if (lines.Length == 0 || lines[0] != ProductHeader)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Шапка файлу products.csv пошкоджена або відсутня.");
                        Console.ResetColor();
                        File.WriteAllText(ProductsFile, ProductHeader + Environment.NewLine, Encoding.UTF8);
                        return list;
                    }
                    for (int i = 1; i < lines.Length; i++)
                    {
                        string line = lines[i].Trim();
                        if (string.IsNullOrEmpty(line)) continue;
                        try
                        {
                            var parts = line.Split(',');
                            if (parts.Length != 5) continue;

                            var p = new Product
                            {
                                Id = int.Parse(parts[0]),
                                Name = parts[1],
                                Price = int.Parse(parts[2]),
                                Quantity = int.Parse(parts[3]),
                                Category = parts[4]
                            };
                            list.Add(p);
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine($"Помилка у рядку {i + 1}: {ex.Message}. Рядок пропущено.");
                            Console.ResetColor();
                        }
                    }
                    return list;
                }

                public static void AppendProduct(Product p)
                {
                    p.Id = GetNextId(ProductsFile);
                    File.AppendAllText(ProductsFile, p.ToCsv() + Environment.NewLine, Encoding.UTF8);
                }

                public static void RewriteProducts(List<Product> products)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine(ProductHeader);
                    foreach (var p in products)
                    {
                        sb.AppendLine(p.ToCsv());
                    }
                    File.WriteAllText(ProductsFile, sb.ToString(), Encoding.UTF8);
                }

                public static List<User> LoadUsers()
                {
                    var list = new List<User>();
                    if (!File.Exists(UsersFile))
                    {
                        File.WriteAllText(UsersFile, UserHeader + Environment.NewLine, Encoding.UTF8);
                        return list;
                    }

                    var lines = File.ReadAllLines(UsersFile, Encoding.UTF8);

                    foreach (var line in lines.Skip(1))
                    {
                        try
                        {
                            var parts = line.Split(',');
                            if (parts.Length < 3) continue;

                            list.Add(new User
                            {
                                Id = int.Parse(parts[0]),
                                Email = parts[1],
                                PasswordHash = parts[2]
                            });
                        }
                        catch { continue; }
                    }
                    return list;
                }

                public static void AppendUser(User user)
                {
                    user.Id = GetNextId(UsersFile);
                    File.AppendAllText(UsersFile, user.ToCsv() + Environment.NewLine, Encoding.UTF8);
                }

                private static int GetNextId(string filePath)
                {
                    if (!File.Exists(filePath))
                        return 1;

                    var lines = File.ReadAllLines(filePath).Skip(1);
                    int max = 0;
                    foreach (var line in lines)
                    {
                        var parts = line.Split(',');
                        if (int.TryParse(parts[0], out int id))
                        {
                            if (id > max)
                                max = id;
                        }
                    }
                    return max + 1;
                }
                public struct Product
                {
                    private static int Id_Start;
                    public int Id { get; set; }
                    public string Name { get; set; } = "";
                    public int Price { get; set; } = 0;
                    public int Quantity { get; set; }
                    public string Category { get; set; }
                    public Product(string name, int price, int quantity, string category)
                    {
                        Id = ++Id_Start;
                        Name = name;
                        Price = price;
                        Quantity = quantity;
                        Category = category;
                    }
                    public void ShowInfo()
                    {
                        Console.WriteLine($"| {Id,-3} | {Name,-20} | {Category,-12} | {Price,10} грн | {Quantity,5} шт. |");
                    }
                    public bool IsEmpty()
                    {
                        return String.IsNullOrWhiteSpace(Name);
                    }
                    public string ToCsv()
                    {
                        return $"{Id},{Name},{Price},{Quantity},{Category}";
                    }
                    public struct User
                    {
                        public string Email;
                        public string PasswordHash;
                        public int Id;

                        public string ToCsv()
                        {
                            return $"{Id},{Email},{PasswordHash}";
                        }
                    }
                }

                internal class Program
                {
                    static void Main(string[] args)
                    {
                        Console.OutputEncoding = Encoding.UTF8;
                        Login();
                        MainMenu();
                    }
                    static void Login()
                    {
                        bool authorization = false;
                        do
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine("=============================================");
                            Console.WriteLine("==Ласкаво просимо до AUDI!==");
                            Console.WriteLine("=============================================");
                            Console.WriteLine("1. Увійти");
                            Console.WriteLine("2. Зареєструватись");
                            Console.WriteLine("3. Вийти");
                            Console.ResetColor();
                            double choice = GetUserInput("Введіть 1-3: ");
                            switch (choice)
                            {
                                case 1: authorization = Authorization.Login(); break;
                                case 2: Authorization.Register(); break;
                                case 3: Exit(); break;
                                default: Console.WriteLine("Введіть коректне число"); break;
                            }
                            if (!authorization)
                            {
                                Console.WriteLine("Натисніть будь-яку клавішу, щоб спробувати ще раз...");
                                Console.ReadKey();
                            }
                        } while (!authorization);
                    }
                    static double GetUserInput(string text = "")
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine(text);
                            double choice = double.Parse(Console.ReadLine());
                            Console.ResetColor();
                            return choice;
                        }
                        catch (FormatException)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Невірний формат вводу. Будь ласка, введіть число.");
                            Console.ResetColor();
                            return GetUserInput(text);
                        }
                    }

                    static void MainMenu()
                    {
                        bool exit = true;
                        while (exit)
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine("====================================");
                            Console.WriteLine("===========ГОЛОВНЕ МЕНЮ=============");
                            Console.WriteLine("====================================");
                            Console.WriteLine("1. Товари");
                            Console.WriteLine("2. Статистика");
                            Console.WriteLine("3. Оформити замовлення");
                            Console.WriteLine("4. Акції та знижки");
                            Console.WriteLine("5. Сервіс");
                            Console.WriteLine("6. Вихід");
                            Console.WriteLine("====================================");
                            Console.ResetColor();

                            double choice = GetUserInput("Введіть число від 1-6 ");
                            switch (choice)
                            {
                                case 1:
                                    ProductsMenu();
                                    break;
                                case 2:
                                    ShowStatistic();
                                    break;
                                case 3:
                                    OrderElectronics();
                                    break;
                                case 4:
                                    ShowActionsAndDiscounts();
                                    break;
                                case 5:
                                    ShowCustomerSupport();
                                    break;
                                case 6:
                                    exit = false;
                                    Exit();
                                    break;
                                default:
                                    Console.WriteLine("Невірний вибір. Будь ласка, спробуйте ще раз.");
                                    break;
                            }
                        }
                    }
                    static void ProductsMenu()
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("========= Товари =========");
                        Console.WriteLine("1. Додати товари");
                        Console.WriteLine("2. Показати всі товари");
                        Console.WriteLine("3. Пошук товару");
                        Console.WriteLine("4. Видалити товар");
                        Console.WriteLine("5. Редагувати");
                        Console.WriteLine("6. Повернутись до головного меню");
                        Console.WriteLine("================================");
                        Console.ResetColor();
                        double choice = GetUserInput("Введіть число від 1-6: ");
                        switch (choice)
                        {
                            case 1:
                                AskForProduct();
                                break;
                            case 2:
                                ShowProducts();
                                break;
                            case 3:
                                SearchProduct();
                                break;
                            case 4:
                                DeleteProduct();
                                break;
                            case 5:
                                EditProduct();
                                break;
                            case 6:
                                return;
                            default:
                                Console.WriteLine("Невірний вибір.");
                                return;
                        }
                    }
                    public static void AskForProduct()
                    {
                        while (true)
                        {
                            try
                            {
                                Console.Write("Введіть назву продукта: ");
                                string name = Console.ReadLine();
                                double price = GetUserInput("Введіть ціну продукта");
                                int quantity = (int)GetUserInput("Введіть кількість продукта");
                                Console.Write("Введіть категорію продукта: ");
                                string category = Console.ReadLine();
                                var p = new Product { Name = name, Price = (int)price, Quantity = quantity, Category = category };

                                CSV.AppendProduct(p);
                                Console.WriteLine("Товар успішно додано!");
                            }
                            catch (FormatException)
                            {
                                Console.WriteLine("Помилка: Вводьте коректні числа!");
                            }
                            Console.WriteLine("================================");
                            Console.WriteLine("Чи хочете додати ще один продукт 1 - Yes, 0 - No");
                            int choice = (int)GetUserInput();

                            if (choice == 1)
                            {
                                Console.Clear();
                            }
                            else if (choice == 0)
                            {
                                Console.WriteLine("Ваші продукти:");
                                ShowProducts();
                                break;
                            }
                        }
                    }
                    static void SearchProduct()
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n============= Пошук =============");

                        Console.Write("Введіть назву або категорію для пошуку: ");
                        string query = Console.ReadLine();
                        List<Product> products = CSV.LoadProducts();

                        Console.WriteLine($"\nРезультати пошуку для: '{query}'");
                        Console.WriteLine(new string('=', 75));
                        Console.WriteLine($"| {"ID",-3} | {"Назва",-20} | {"Категорія",-12} | {"Ціна",14} | {"К-сть",9} |");
                        Console.WriteLine(new string('=', 75));

                        bool found = false;

                        foreach (var product in products)
                        {
                            if (product.Name.ToLower().Contains(query.ToLower()))
                            {
                                product.ShowInfo();
                                found = true;
                            }
                        }

                        if (!found)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("На жаль, товарів не знайдено.");
                        }
                        Console.WriteLine(new string('=', 75));
                        Stop();
                        Console.ResetColor();
                    }
                    static void DeleteProduct()
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n--- Видалення товару ---");
                        ShowProducts();
                        Console.WriteLine("================================");
                        int idToDelete = (int)GetUserInput("Введіть ID товару для видалення: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            List<Product> products = CSV.LoadProducts();
                            Product toRemove = products.FirstOrDefault(product => product.Id == id);
                            if (!toRemove.IsEmpty())
                            {
                                products.Remove(toRemove);
                                CSV.RewriteProducts(products);
                                Console.WriteLine("Товар успішно видалено.");
                            }
                            else
                            {
                                Console.WriteLine("ID не знайдено.");
                            }
                        }
                        Stop();
                        Console.ResetColor();
                    }
                    static void EditProduct()
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("\nВведіть ID товару для редагування: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            List<Product> products = CSV.LoadProducts();
                            Product product = products.FirstOrDefault(x => x.Id == id);

                            if (!product.IsEmpty())
                            {
                                Console.WriteLine($"Редагуємо: {product.Name}");

                                Console.Write("Нова назва: ");
                                string value = Console.ReadLine();
                                if (!string.IsNullOrEmpty(value)) product.Name = value;

                                Console.Write("Нова ціна: ");
                                value = Console.ReadLine();
                                if (!string.IsNullOrEmpty(value) && int.TryParse(value, out int price)) product.Price = price;

                                Console.Write("Нова кількість: ");
                                value = Console.ReadLine();
                                if (!string.IsNullOrEmpty(value) && int.TryParse(value, out int quantity)) product.Quantity = quantity;

                                Console.Write("Нова категорія: ");
                                value = Console.ReadLine();
                                if (!string.IsNullOrEmpty(value) && int.TryParse(value, out int category)) product.Quantity = category;

                                CSV.RewriteProducts(products);
                                Console.WriteLine("Зміни збережено.");
                            }
                            else
                            {
                                Console.WriteLine("Товар не знайдено.");
                            }
                            Stop();
                        }
                    }
                    static void ShowProducts()
                    {
                        Console.Clear();
                        List<Product> products = CSV.LoadProducts();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"Всього товарів: {products.Count}");
                        Console.WriteLine("========= Наші товари =========");

                        Console.WriteLine(new string('=', 75));
                        Console.WriteLine($"| {"ID",-3} | {"Назва",-20} | {"Категорія",-12} | {"Ціна",14} | {"К-сть",9} |");
                        Console.WriteLine(new string('=', 75));
                        foreach (var product in products)
                        {
                            product.ShowInfo();
                        }
                        Console.WriteLine(new string('=', 75));
                        if (products.Count == 0)
                        {
                            Console.WriteLine("Список товарів порожній.");
                        }
                        Stop();
                        Console.ResetColor();
                    }
                    static void ShowStatistic()
                    {
                        List<Product> products = CSV.LoadProducts();
                        Console.ForegroundColor = ConsoleColor.Blue;
                        if (products.Count == 0)
                        {
                            Console.WriteLine("Немає даних для статистики.");
                            return;
                        }
                        Console.WriteLine("\n======== СТАТИСТИКА ========");

                        int count = products.Count;
                        int totalStock = products.Sum(p => p.Quantity);
                        double totalValue = products.Sum(p => p.Price * p.Quantity);
                        double avgPrice = products.Average(p => p.Price);
                        int minPrice = products.Min(p => p.Price);
                        int maxPrice = products.Max(p => p.Price);

                        Console.WriteLine($"Кількість товарів: {count}");
                        Console.WriteLine($"Всього одиниць на складі: {totalStock}");
                        Console.WriteLine($"Загальна вартість складу: {totalValue} $");
                        Console.WriteLine($"Середня ціна: {avgPrice:F2} $");
                        Console.WriteLine($"Діапазон цін: {minPrice} - {maxPrice} $");

                        Console.ResetColor();
                        Stop();
                    }

                    static void ShowActionsAndDiscounts()
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("====================================");
                    Console.WriteLine("==========АКЦІЇ ТА ЗНИЖКИ===========");
                    Console.WriteLine("====================================");
                    Console.WriteLine("1.Знижка - 10 % на заміну масла");
                    Console.WriteLine("2.Купи версію RS — отримай комплект шин у подарунок");
                    Console.WriteLine("3.Акція Чорна П’ятниця — до - 30");
                    Console.WriteLine("4.Розпродаж лед ламп");
                    Console.WriteLine("5.Назад до головного меню");
                    Console.WriteLine("====================================");
                    Console.ResetColor();
                        double choice = GetUserInput("Введіть число від 1-5: ");

                        switch (choice)
                        {
                            case 1:
                                Console.WriteLine("Функція в розробці...");
                                Stop();
                                break;
                            case 2:
                                Console.WriteLine("Функція в розробці...");
                                Stop();
                                break;
                            case 3:
                                Console.WriteLine("Функція в розробці...");
                                Stop();
                                break;
                            case 4:
                                Console.WriteLine("Функція в розробці...");
                                Stop();
                                break;
                            case 5:
                                break;
                            default:
                                Console.WriteLine("Невірний вибір.");
                                break;
                        }
                    }

                    static void ShowCustomerSupport()
                    {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("---------СЕРВІС---------");
                    Console.WriteLine("Телефон: +380 66 593 65 80");
                    Console.WriteLine("Електронна пошта: c.fenov.ivan@student.uzhnu.edu.ua");
                    Console.WriteLine("---------------------------");
                    Stop();
                    }
                    static void Stop()
                    {
                        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутись...");
                        Console.ReadKey();
                    }
                    static void Exit()
                    {
                        Console.WriteLine("Вихід з програми. До побачення!");
                        Console.ReadKey();
                        Environment.Exit(1);
                    }

                    static void OrderElectronics()
                    {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("-Автосалон AUDI-");
                    Console.ForegroundColor = ConsoleColor.White;
                    int s5 = 45000;
                    int s6 = 60000;
                    int s7 = 70000;
                    int Q5 = 75000;
                    int Q8 = 90000;

                    Console.WriteLine("Audi S5 - 45000$");
                    Console.WriteLine("Audi S6 - 60000$");
                    Console.WriteLine("Audi S7 - 70000$");
                    Console.WriteLine("Audi Q5 - 75000$");
                    Console.WriteLine("Audi Q8 - 90000$");

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.Write("Введіть кількість Audi S5:");
                    int numberS5 = int.Parse(Console.ReadLine());
                    Console.Write("Введіть кількість Audi S6:");
                    int numberS6 = int.Parse(Console.ReadLine());
                    Console.Write("Введіть кількість Audi S7:");
                    int numberS7 = int.Parse(Console.ReadLine());
                    Console.Write("Введіть кількість Audi Q5:");
                    int numberQ5 = int.Parse(Console.ReadLine());
                    Console.Write("Введіть кількість Audi Q8:");
                    int numberQ8 = int.Parse(Console.ReadLine());

                    Console.WriteLine();

                    Console.ForegroundColor = ConsoleColor.Red;
                    int all = s5 * numberS5 + s6 * numberS6 + s7 * numberS7 + Q5 * numberQ5 + Q8 * numberQ8;
                    Console.WriteLine("Загальеа сумма: " + all + "$");

                    int skidka;
                    if (all >= 10000)
                    {
                        skidka = 20;
                    }
                    else if (all >= 6000)
                    {
                        skidka = 15;
                    }
                    else if (all >= 3000)
                    {
                        skidka = 10;
                    }
                    else
                    {
                        skidka = 0;
                    }


                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\nВаша знижка: {skidka}%");
                    Console.ResetColor();
                    double discountAmount = all * (skidka / 100.0);

                    double finalPrice = all - discountAmount;
                    finalPrice = Math.Round(finalPrice, 2);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"\nЦіна зі знижкою: {finalPrice} $");
                    Console.ResetColor();


                    double korin = Math.Sqrt(all);
                    Console.WriteLine($"Квадратний корінь з {all}$ = {korin}");





                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("-Кількість покупок-");
                    Console.WriteLine("Загальна кількість Audi S5:" + numberS5);
                    Console.WriteLine("Загальна кількість Audi S6:" + numberS6);
                    Console.WriteLine("Загальна кількість Audi S7:" + numberS7);
                    Console.WriteLine("Загальна кількість Audi Q5:" + numberQ5);
                    Console.WriteLine("Загальна кількість Audi Q8:" + numberQ8);

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.ReadKey();
                    }
                }
            }
        }
    }
