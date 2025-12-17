public class UserRepository : IUserRepository
{
  private DbContext _context;

  public UserRepository(DbContext context)
  {
    _context = context;
  }
  public void Create(User user)
  {
    _context.Users.Add(user);
  }
  public User GetByUsername(string username)
  {
    return _context.Users.FirstOrDefault(u => u.Username == username);
  }
  public List<User> Read()
  {
    return _context.Users;
  }
  public User Update(User user)
  {
    var existingUser = _context.Users.FirstOrDefault(u => u.Id == user.Id);

    if (existingUser != null)
    {
      existingUser.Username = user.Username;
      existingUser.Password = user.Password;
      existingUser.Rating = user.Rating;
    }
    return existingUser;
  }
}
