public interface IUserService
{
  void CreateUser(UserView user, string password);
  User Login(string username, string password);
  UserView GetByUsername(string username);
  List<UserView> GetAllUsers();
}
