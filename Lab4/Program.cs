using System;
using System.Text;

namespace Lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            DbContext context = new DbContext();
            IAccountRepository accountRepository = new AccountRepository(context);
            IGameRepository gameRepository = new GameRepository(context);
            IAccountService accounts = new AccountService(accountRepository, gameRepository);
            IGameService games = new GameService(accountRepository, gameRepository);

            ICommand[] commands =
            {
                new ShowPlayersCommand(accounts),
                new AddPlayerCommand(accounts),
                new ShowStatsCommand(accounts),
                new PlayGameCommand(accounts, games, new GameFactory()),
                new ShowPlayerGamesCommand(accounts, games),
                new ShowAllGamesCommand(accounts, games)
            };

            while (true)
            {
                Console.WriteLine("\nМЕНЮ:");
                for (int i = 0; i < commands.Length; i++)
                {
                    Console.Write((i + 1) + ". ");
                    commands[i].ShowInfo();
                }
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть команду: ");
                string input = Console.ReadLine();
                if (input == null || input.Trim() == "0")
                    break;

                int choice;
                if (!int.TryParse(input, out choice) || choice < 1 || choice > commands.Length)
                {
                    Console.WriteLine("Введіть номер команди від 0 до 6.");
                    continue;
                }

                try
                {
                    commands[choice - 1].Execute();
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Помилка: " + ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine("Помилка: " + ex.Message);
                }
            }
        }
    }
}
