public class GameHistoryRepository : IGameHistoryRepository
{
  private DbContext _context;
  public GameHistoryRepository(DbContext context)
  {
    _context = context;
  }
  public void Create(GameHistory game)
  {
    _context.GameHistory.Add(game);
  }
  public GameHistory GetById(int userId)
  {
    return _context.GameHistory.FirstOrDefault(g => g.Id == userId);
  }
  public List<GameHistory> GetByUserId(int userId)
  {
    return _context.GameHistory.Where(g => g.UserId == userId).ToList();
  }
  public List<GameHistory> Read()
  {
    return _context.GameHistory;
  }
}
