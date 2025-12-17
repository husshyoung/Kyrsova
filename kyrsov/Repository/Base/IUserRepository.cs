using System;
public interface IUserRepository
{
  public List<User> Read();
  public void Create(User user);
  public User Update(User user);
  public User GetByUsername(string username);
}
