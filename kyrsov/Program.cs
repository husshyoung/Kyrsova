class Program
{
  static User currentUser = null;

  static void Main(string[] args)
  {
    Console.OutputEncoding = System.Text.Encoding.Unicode;
    Console.InputEncoding = System.Text.Encoding.Unicode;

    DbContext dbContext = new DbContext();

    IUserRepository userRepository = new UserRepository(dbContext);
    IGameHistoryRepository gameHistoryRepository = new GameHistoryRepository(dbContext);

    UserService userService = new UserService(userRepository);
    GameService gameService = new GameService(gameHistoryRepository);

    while (true)
    {
      Console.Clear();
      string status;

      if (currentUser != null)
      {
        status = $"Ви увійшли як: {currentUser.Username}";
      }
      else
      {
        status = "Гість";
      }

      // Виведення меню
      Console.WriteLine($" ГОЛОВНЕ МЕНЮ [{status}]");
      Console.WriteLine("1. Реєстрація");
      Console.WriteLine("2. Вхід");
      Console.WriteLine("3. ПОЧАТИ ГРУ");
      Console.WriteLine("4. Моя історія ігор");
      Console.WriteLine("5. Показати всіх користувачів та рейтинг");
      Console.WriteLine("0. Вихід");
      Console.Write("\nВаш вибір: ");

      string choice = Console.ReadLine();

      try
      {
        switch (choice)
        {
          case "1":
            RegisterUser(userService);
            break;
          case "2":
            LoginUser(userService);
            break;
          case "3":
            StartGameSession(gameService, userService);
            break;
          case "4":
            ShowMyHistory(gameService);
            break;
          case "5":
            ShowAllUsers(userService);
            break;
          case "0":
            return;
          default:
            Console.WriteLine("Невірний вибір.");
            Console.ReadLine();
            break;
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine($"\n[ПОМИЛКА]: {ex.Message}");
        Console.ReadLine();
      }
    }
  }
  static void StartGameSession(GameService gameService, UserService userService)
  {
    if (currentUser == null)
    {
      Console.WriteLine("\nСпочатку увійдіть у свій акаунт!");
      Console.ReadLine();
      return;
    }

    Console.Clear();
    Console.WriteLine(" ВИБЕРІТЬ РЕЖИМ ГРИ ");
    Console.WriteLine("1. Грати проти Гостя/Бота (без рейтингу)");
    Console.WriteLine("2. Грати проти Друга (потрібен логін другого гравця)");
    Console.Write("Ваш вибір: ");
    string mode = Console.ReadLine();

    GameSession session = new GameSession();

    if (mode == "1")
    {
      string result = session.StartSession(currentUser);
      Console.WriteLine($"\nРезультат: {result}");
      gameService.SaveGameResult(currentUser, result);
    }
    else if (mode == "2")
    {
      Console.WriteLine("\n--- Вхід Другого Гравця ---");
      Console.Write("Логін друга: ");
      string friendLogin = Console.ReadLine();
      Console.Write("Пароль друга: ");
      string friendPass = Console.ReadLine();

      User friend = userService.Login(friendLogin, friendPass);

      if (friend == null)
      {
        Console.WriteLine("Помилка: Другий гравець не знайдений або пароль невірний.");
        Console.ReadLine();
        return;
      }

      if (friend.Id == currentUser.Id)
      {
        Console.WriteLine("Помилка: Ви не можете грати самі з собою!");
        Console.ReadLine();
        return;
      }

      Console.WriteLine($"\nПривіт, {friend.Username}! Починаємо бій!");
      Console.WriteLine("Натисніть Enter...");
      Console.ReadLine();

      string p1Result = session.StartPvP(currentUser, friend);

      Console.WriteLine($"\nГРУ ЗАВЕРШЕНО!");
      if (p1Result == "Win") Console.WriteLine($"Переміг {currentUser.Username}!");
      else if (p1Result == "Loss") Console.WriteLine($"Переміг {friend.Username}!");
      else Console.WriteLine("Нічия!");

      gameService.SavePvPResult(currentUser, friend, p1Result);
      Console.WriteLine("Результати записано в історію обох гравців.");
    }
    else
    {
      Console.WriteLine("Невірний вибір.");
    }

    Console.WriteLine("\nНатисніть Enter, щоб вийти в меню...");
    Console.ReadLine();
  }

  static void RegisterUser(UserService service)
  {
    Console.WriteLine("\n РЕЄСТРАЦІЯ ");
    Console.Write("Введіть логін: ");
    string username = Console.ReadLine();

    Console.Write("Введіть пароль: ");
    string password = Console.ReadLine();

    var userView = new UserView { Username = username };

    service.CreateUser(userView, password);
    Console.WriteLine("Успішно зареєстровано! Натисніть Enter...");
    Console.ReadLine();
  }

  static void LoginUser(UserService service)
  {
    Console.WriteLine("\n--- ВХІД ---");
    Console.Write("Введіть логін: ");
    string username = Console.ReadLine();

    Console.Write("Введіть пароль: ");
    string password = Console.ReadLine();

    var user = service.Login(username, password);

    if (user != null)
    {
      currentUser = user;
      Console.WriteLine($"\nВітаємо, {user.Username}!");
    }
    else
    {
      Console.WriteLine("\nНевірний логін або пароль.");
    }
    Console.WriteLine("Натисніть Enter...");
    Console.ReadLine();
  }

  static void ShowMyHistory(GameService gameService)
  {
    if (currentUser == null)
    {
      Console.WriteLine("\nСпочатку увійдіть в акаунт!");
      Console.ReadLine();
      return;
    }

    var history = gameService.GetPlayerHistory(currentUser.Id);

    Console.WriteLine($"\n--- ІСТОРІЯ ІГОР ({currentUser.Username}) ---");
    if (history.Count == 0)
    {
      Console.WriteLine("Історія порожня. Зіграйте хоч одну гру!");
    }
    else
    {
      foreach (var game in history)
      {
        Console.WriteLine($"[{game.DateGame}] Результат: {game.Result} (ID гри: {game.Id})");
      }
    }
    Console.WriteLine("\nНатисніть Enter...");
    Console.ReadLine();
  }

  static void ShowAllUsers(UserService service)
  {
    Console.WriteLine("\n--- РЕЙТИНГ ГРАВЦІВ ---");
    var users = service.GetAllUsers().OrderByDescending(u => u.Rating);

    int i = 1;
    foreach (var u in users)
    {
      Console.WriteLine($"{i}. {u.Username} \t— {u.Rating} балів");
      i++;
    }
    Console.WriteLine("\nНатисніть Enter...");
    Console.ReadLine();
  }
}