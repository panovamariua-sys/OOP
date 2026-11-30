using System;
using System.Collections.Generic;

namespace Lab4
{
    public interface ICommand
    {
        void Execute();
        void ShowInfo();
    }

    public static class ConsoleHelper
    {
        public static string ReadText(string message)
        {
            Console.Write(message);
            string value = Console.ReadLine();
            if (value == null)
                throw new OperationCanceledException();
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Введення не може бути порожнім.");
            return value.Trim();
        }

        public static int ReadNumber(string message)
        {
            int value;
            if (!int.TryParse(ReadText(message), out value))
                throw new ArgumentException("Потрібно ввести ціле число.");
            return value;
        }

        public static void PrintGames(List<Game> games, IAccountService accounts)
        {
            if (games.Count == 0)
            {
                Console.WriteLine("Ігор поки немає.");
                return;
            }
            Console.WriteLine($"{"ID гри",-8} | {"Тип гри",-16} | {"Переможець",-14} | {"Переможений",-14}");
            foreach (Game game in games)
            {
                string winner = accounts.ReadAccountById(game.WinnerId).UserName;
                string loser = accounts.ReadAccountById(game.LoserId).UserName;
                Console.WriteLine($"{game.GameId,-8} | {game.GetType().Name,-16} | {winner,-14} | {loser,-14}");
            }
        }
    }

    public class ShowPlayersCommand : ICommand
    {
        private readonly IAccountService _accounts;

        public ShowPlayersCommand(IAccountService accounts)
        {
            _accounts = accounts;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Показати всіх гравців");
        }

        public void Execute()
        {
            List<GameAccount> players = _accounts.ReadAccounts();
            if (players.Count == 0)
            {
                Console.WriteLine("Гравців поки немає.");
                return;
            }
            Console.WriteLine($"{"ID",-5} | {"Ім'я",-14} | {"Тип акаунту",-18} | {"Рейтинг",-8} | Ігор");
            foreach (GameAccount player in players)
                Console.WriteLine($"{player.Id,-5} | {player.UserName,-14} | {player.GetType().Name,-18} | {player.CurrentRating,-8} | {player.GamesCount}");
        }
    }

    public class AddPlayerCommand : ICommand
    {
        private readonly IAccountService _accounts;

        public AddPlayerCommand(IAccountService accounts)
        {
            _accounts = accounts;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Додати гравця з вибором типу акаунту");
        }

        public void Execute()
        {
            string name = ConsoleHelper.ReadText("Ім'я гравця: ");
            Console.WriteLine("1. Звичайний; 2. Половина втрати балів; 3. Бонус за серію перемог");
            int type = ConsoleHelper.ReadNumber("Тип акаунту: ");
            int rating = ConsoleHelper.ReadNumber("Початковий рейтинг (від 1): ");

            GameAccount player;
            switch (type)
            {
                case 1: player = new StandardAccount(name, rating); break;
                case 2: player = new HalfLossAccount(name, rating); break;
                case 3: player = new WinStreakAccount(name, rating); break;
                default: throw new ArgumentException("Невідомий тип акаунту.");
            }
            _accounts.CreateAccount(player);
            Console.WriteLine("Гравця створено. ID: " + player.Id);
        }
    }

    public class ShowStatsCommand : ICommand
    {
        private readonly IAccountService _accounts;

        public ShowStatsCommand(IAccountService accounts)
        {
            _accounts = accounts;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Показати статистику гравця");
        }

        public void Execute()
        {
            int id = ConsoleHelper.ReadNumber("ID гравця: ");
            GameAccount player = _accounts.ReadAccountById(id);
            Console.WriteLine(player.GetStats());
        }
    }

    public class PlayGameCommand : ICommand
    {
        private readonly IAccountService _accounts;
        private readonly IGameService _games;
        private readonly GameFactory _factory;

        public PlayGameCommand(IAccountService accounts, IGameService games, GameFactory factory)
        {
            _accounts = accounts;
            _games = games;
            _factory = factory;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Зіграти гру (вказати переможця та переможеного)");
        }

        public void Execute()
        {
            int winnerId = ConsoleHelper.ReadNumber("ID переможця: ");
            int loserId = ConsoleHelper.ReadNumber("ID переможеного: ");
            GameAccount winner = _accounts.ReadAccountById(winnerId);
            GameAccount loser = _accounts.ReadAccountById(loserId);
            if (winnerId == loserId)
                throw new ArgumentException("Потрібні два різні гравці.");

            Console.WriteLine("1. Стандартна; 2. Тренувальна; 3. Рейтинг лише одного гравця");
            int type = ConsoleHelper.ReadNumber("Тип гри: ");
            Game game;
            switch (type)
            {
                case 1:
                    game = _factory.CreateStandardGame(ConsoleHelper.ReadNumber("Рейтинг гри: "));
                    break;
                case 2:
                    game = _factory.CreateTrainingGame();
                    break;
                case 3:
                    int rating = ConsoleHelper.ReadNumber("Рейтинг гри: ");
                    int ratedId = ConsoleHelper.ReadNumber("ID учасника, для якого змінюється рейтинг: ");
                    if (ratedId != winnerId && ratedId != loserId)
                        throw new ArgumentException("Оберіть одного з учасників гри.");
                    GameAccount ratedPlayer = ratedId == winnerId ? winner : loser;
                    game = _factory.CreateSoloRatingGame(rating, ratedPlayer);
                    break;
                default:
                    throw new ArgumentException("Невідомий тип гри.");
            }
            _games.CreateGame(winnerId, loserId, game);
            Console.WriteLine("Гру записано. ID: " + game.GameId);
        }
    }

    public class ShowPlayerGamesCommand : ICommand
    {
        private readonly IAccountService _accounts;
        private readonly IGameService _games;

        public ShowPlayerGamesCommand(IAccountService accounts, IGameService games)
        {
            _accounts = accounts;
            _games = games;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Показати ігри конкретного гравця");
        }

        public void Execute()
        {
            int id = ConsoleHelper.ReadNumber("ID гравця: ");
            ConsoleHelper.PrintGames(_games.ReadPlayerGamesByPlayerId(id), _accounts);
        }
    }

    public class ShowAllGamesCommand : ICommand
    {
        private readonly IAccountService _accounts;
        private readonly IGameService _games;

        public ShowAllGamesCommand(IAccountService accounts, IGameService games)
        {
            _accounts = accounts;
            _games = games;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Показати всі ігри");
        }

        public void Execute()
        {
            ConsoleHelper.PrintGames(_games.ReadGames(), _accounts);
        }
    }
}
