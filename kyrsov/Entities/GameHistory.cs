public class GameHistory
{
  public int Id { get; set; }
  public int Player1Id { get; set; }
  public int Player2Id { get; set; }
  public int WinnerId { get; set; }
  public int RatingChange { get; set; }
  public int UserId { get; internal set; }
  public string Result { get; set; }
  public DateTime DateGame { get; set; }
}