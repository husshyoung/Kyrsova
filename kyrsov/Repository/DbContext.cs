public class DbContext
{
  public List<User> Users { get; set; }
  public List<GameHistory> GameHistory { get; set; }
  public DbContext()
  {
    Users = new List<User>();
    GameHistory = new List<GameHistory>();
    FillData();
  }
  private void FillData()
  {
    Users.Add(new User { Id = 1, Username = "admin", Password = "123" });
  }
}
