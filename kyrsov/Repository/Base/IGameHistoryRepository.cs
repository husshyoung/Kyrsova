public interface IGameHistoryRepository
{
  public List<GameHistory> Read();
  public void Create(GameHistory game);
  public GameHistory GetById(int userId);
  List<GameHistory> GetByUserId(int userId);
}
