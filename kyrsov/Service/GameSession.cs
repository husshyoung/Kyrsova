public class GameSession
{
  private char[] board;

  public string StartSession(User player1)
  {
    return PlayGameLogic(player1, null);
  }

  public string StartPvP(User player1, User player2)
  {
    return PlayGameLogic(player1, player2);
  }

  private string PlayGameLogic(User player1, User player2)
  {
    board = new char[] { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
    int turnCount = 0;
    string player2Name;

    if (player2 != null)
    {
      player2Name = player2.Username;
    }
    else
    {
      player2Name = "Гість";
    }

    while (turnCount < 9)
    {
      Console.Clear();
      Console.WriteLine($"БІЙ: {player1.Username} (X)  vs  {player2Name} (O)");
      DrawBoard();

      bool isPlayer1Turn = (turnCount % 2 == 0);
      string currentName;
      if (isPlayer1Turn)
      {
        currentName = player1.Username;
      }
      else
      {
        currentName = player2Name;
      }

      char currentSymbol;
      if (isPlayer1Turn)
      {
        currentSymbol = 'X';
      }
      else
      {
        currentSymbol = 'O';
      }

      Console.WriteLine($"\nХід гравця: {currentName} ({currentSymbol})");

      int choice;
      bool isValidMove = false;
      while (!isValidMove)
      {
        Console.Write("Ваш хід (1-9): ");
        string input = Console.ReadLine();
        bool isNumber = int.TryParse(input, out choice);

        if (isNumber && choice >= 1 && choice <= 9 && board[choice - 1] != 'X' && board[choice - 1] != 'O')
        {
          board[choice - 1] = currentSymbol;
          isValidMove = true;
        }
        else
        {
          Console.WriteLine("Невірний хід! Спробуйте ще раз.");
        }
      }

      if (CheckWin())
      {
        Console.Clear();
        DrawBoard();
        Console.WriteLine($"Переміг {currentName}!");

        if (isPlayer1Turn)
        {
          return "Win";
        }
        else
        {
          return "Loss";
        }
      }

      turnCount++;
    }

    Console.Clear();
    DrawBoard();
    Console.WriteLine("Нічия!");
    return "Draw";
  }

  private bool CheckWin()
  {
    if (board[0] == board[1] && board[1] == board[2]) return true;
    if (board[3] == board[4] && board[4] == board[5]) return true;
    if (board[6] == board[7] && board[7] == board[8]) return true;
 
    if (board[0] == board[3] && board[3] == board[6]) return true;
    if (board[1] == board[4] && board[4] == board[7]) return true;
    if (board[2] == board[5] && board[5] == board[8]) return true;

    if (board[0] == board[4] && board[4] == board[8]) return true;
    if (board[2] == board[4] && board[4] == board[6]) return true;

    return false;
  }
  private void DrawBoard()
  {
    Console.WriteLine("     |     |      ");
    Console.WriteLine($"  {board[0]}  |  {board[1]}  |  {board[2]}");
    Console.WriteLine("_____|_____|_____ ");
    Console.WriteLine("     |     |      ");
    Console.WriteLine($"  {board[3]}  |  {board[4]}  |  {board[5]}");
    Console.WriteLine("_____|_____|_____ ");
    Console.WriteLine("     |     |      ");
    Console.WriteLine($"  {board[6]}  |  {board[7]}  |  {board[8]}");
    Console.WriteLine("     |     |      ");
  }
}
