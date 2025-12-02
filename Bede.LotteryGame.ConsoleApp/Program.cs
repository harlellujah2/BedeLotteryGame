using Bede.LotteryGame.Application.UseCases;
using Bede.LotteryGame.ConsoleApp.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, cfg) => cfg.AddJsonFile("appsettings.json", optional: false))
    .ConfigureServices((ctx, services) =>
    {
        services.AddDomain();
        services.AddApplication(ctx.Configuration);
        services.AddInfrastructure();
    })
    .Build();

var configuration = host.Services.GetRequiredService<IConfiguration>();
var lotterySection = configuration.GetSection("Lottery");

if (!lotterySection.Exists())
{
    Console.WriteLine("Configuration error: 'Lottery' section not found in appsettings.json.");
    return 1;
}

try
{
    using var scope = host.Services.CreateScope();
    var session = scope.ServiceProvider.GetRequiredService<LotteryGameSession>();

    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("===========================================================");
        Console.WriteLine("        Welcome to the Bede Lottery, Player 1!");
        Console.WriteLine("===========================================================");
        Console.WriteLine($"Your digital balance: {session.HumanBalance:C}");
        Console.WriteLine($"Ticket Price: {session.TicketPrice:C} each");
        Console.WriteLine();
        Console.Write($"How many tickets do you want to buy, Player 1? ");
        
        var input = Console.ReadLine();
        if (!int.TryParse(input, out var ticketCount) || ticketCount < 1)
        {
            Console.WriteLine("Invalid input. Please enter a positive number.");
            continue;
        }

        try
        {
            var result = session.PlayRound(ticketCount);

            Console.WriteLine();
            Console.WriteLine($"{result.CpuPlayerCount} other CPU players also have purchased tickets.");
            Console.WriteLine();
            Console.WriteLine("Ticket Draw Results:");
            Console.WriteLine();

            // Display winners by tier
            foreach (var tier in new[] { "Grand", "Second", "Third" })
            {
                if (!result.WinnersByTier.TryGetValue(tier, out var winners) || winners.Count == 0)
                    continue;

                var tierName = tier == "Grand" ? "Grand Prize" : tier == "Second" ? "Second Tier" : "Third Tier";
                List<string> winnerStrings = new();

                foreach (var winner in winners)
                {
                    var ticketText = winner.WinningTicketsInTier == 1 ? "" : $"({winner.WinningTicketsInTier})";
                    winnerStrings.Add($"{winner.PlayerId}{ticketText}");
                }

                var prizePerTicket = winners.First().PrizePerTicket;
                Console.WriteLine($"★ {tierName}: Player{(winners.Count > 1 ? "s" : "")} {string.Join(", ", winnerStrings)} win{(winners.Count == 1 && winners[0].WinningTicketsInTier == 1 ? "s" : "")} {prizePerTicket:C}{(winners.Sum(w => w.WinningTicketsInTier) > 1 ? " per winning ticket!" : "!")}");
            }

            Console.WriteLine();
            Console.WriteLine("Congratulations to the winners!");
            Console.WriteLine();
            Console.WriteLine($"House Profit: {result.HouseProfit:C}");
            Console.WriteLine();
            Console.WriteLine($"Your new balance: {session.HumanBalance:C}");
            Console.WriteLine();

            if (session.HumanBalance < session.TicketPrice)
            {
                Console.WriteLine("You don't have enough balance to continue playing.");
                break;
            }

            Console.Write("Would you like to play another round? (y/n): ");
            var playAgain = Console.ReadLine()?.Trim().ToLower();
            if (playAgain != "y" && playAgain != "yes")
            {
                Console.WriteLine();
                Console.WriteLine("Thank you for playing!");
                break;
            }
        }
        catch (Exception vex)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {vex.Message}");
            Console.WriteLine();
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
    return 1;
}

return 0;
