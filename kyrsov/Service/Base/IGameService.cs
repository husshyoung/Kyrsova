public interface IGameService
{
  public string ChekWin(string[] board);
  public void ProcessGameResult(User player1, User player2, string winnerUsername);
  public List<GameHistory> GetPlayerHistory(int useId);
}