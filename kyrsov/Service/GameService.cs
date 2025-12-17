public class GameService
{
  IGameHistoryRepository _gameHistoryRepository;

  public GameService(IGameHistoryRepository gameHistoryRepository)
  {
    _gameHistoryRepository = gameHistoryRepository;
  }

  public void SaveGameResult(User user, string result)
  {
    var allGames = _gameHistoryRepository.Read();
    int maxId = 0;
    if (allGames.Any())
    {
      maxId = allGames.Max(g => g.Id);
    }

    int newId = maxId + 1;

    var history = new GameHistory
    {
      Id = newId,
      UserId = user.Id,
      Result = result,
      DateGame = DateTime.Now
    };
    _gameHistoryRepository.Create(history);
  }

  public void SavePvPResult(User player1, User player2, string p1Result)
  {
    if (p1Result == "Win")
    {
      player1.Rating += 5;
      player2.Rating -= 5;
    }
    else if (p1Result == "Loss")
    {
      player1.Rating -= 5;
      player2.Rating += 5;
    }

    var allGames = _gameHistoryRepository.Read();
    int maxId = 0;
    if (allGames.Any())
    {
      maxId = allGames.Max(g => g.Id);
    }

    int newId = maxId + 1;
    DateTime now = DateTime.Now;

    var history1 = new GameHistory
    {
      Id = newId,
      UserId = player1.Id,
      Result = p1Result,
      DateGame = now
    };
    _gameHistoryRepository.Create(history1);

    string p2Result;
    if (p1Result == "Win")
    {
      p2Result = "Loss";
    }
    else if (p1Result == "Loss")
    {
      p2Result = "Win";
    }
    else
    {
      p2Result = "Draw";
    }

    var history2 = new GameHistory
    {
      Id = newId + 1,
      UserId = player2.Id,
      Result = p2Result,
      DateGame = now
    };
    _gameHistoryRepository.Create(history2);
  }

  public List<GameHistory> GetPlayerHistory(int userId)
  {
    return _gameHistoryRepository.GetByUserId(userId);
  }
}
