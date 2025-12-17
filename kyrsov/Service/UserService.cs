public class UserService : IUserService
{
  IUserRepository _userRepository;

  public UserService(IUserRepository userRepository)
  {
    _userRepository = userRepository;
  }

  public void CreateUser(UserView user, string password)
  {
    if (IsUserExists(user))
    {
      throw new Exception("User already exists");
    }

    var users = _userRepository.Read();
    var userCount = users.Count;
    var Id = userCount + 1;

    User newUser = new User
    {
      Id = Id,
      Username = user.Username,
      Password = password
    };

    _userRepository.Create(newUser);
  }
  public User Login(string username, string password)
  {
    var users = _userRepository.Read();
    var user = users.FirstOrDefault(u => u.Username == username);

    if (user == null || user.Password != password)
    {
      return null;
    }
    return user;
  }
  public UserView GetByUsername(string username)
  {
    var users = _userRepository.Read();
    var user = users.FirstOrDefault(u => u.Username == username);
    if (user == null)
    {
      throw new ArgumentException("Користувача не знайдено");
    }

    var userView = new UserView();
    userView.Username = user.Username;
    userView.Password = user.Password;
    return userView;
  }

  public List<UserView> GetAllUsers()
  {
    return _userRepository.Read()
        .Select(u => new UserView
        {
          Username = u.Username,
          Password = u.Password,
          Rating = u.Rating
        })
        .ToList();
  }
  private bool IsUserExists(UserView user)
  {
    return _userRepository.Read().Any(u => u.Username == user.Username);
  }
}
