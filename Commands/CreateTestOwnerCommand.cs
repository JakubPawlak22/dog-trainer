using System.Text;
using DogTrainer.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DogTrainer.Commands;

internal static class CreateTestOwnerCommand
{
    private const string DatabaseName = "dogtrainer";
    private const string OwnerName = "owner";

    public static async Task<int> RunAsync(WebApplication app)
    {
        if (!app.Environment.IsDevelopment() ||
            Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            Console.Error.WriteLine("Uruchom polecenie w interaktywnym terminalu w trybie Development.");
            return 1;
        }

        try
        {
            return await CreateAsync(app.Services);
        }
        catch (ArgumentException)
        {
            Console.Error.WriteLine("Konfiguracja połączenia z bazą jest nieprawidłowa.");
            return 1;
        }
        catch (PostgresException exception)
        {
            Console.Error.WriteLine($"PostgreSQL odrzucił operację (SQLSTATE {exception.SqlState}).");
            return 1;
        }
        catch (NpgsqlException)
        {
            Console.Error.WriteLine("Nie udało się połączyć z testową bazą lub wykonać zapytania.");
            return 1;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "UserNameIndex" })
        {
            Console.Error.WriteLine("Konto właściciela już istnieje.");
            return 1;
        }
        catch (DbUpdateException)
        {
            Console.Error.WriteLine("Nie udało się zapisać konta w testowej bazie.");
            return 1;
        }
    }

    private static async Task<int> CreateAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DogTrainerDbContext>();
        var connection = (NpgsqlConnection)db.Database.GetDbConnection();
        if (string.IsNullOrWhiteSpace(connection.ConnectionString))
        {
            Console.Error.WriteLine("Brak konfiguracji połączenia ConnectionStrings:DogTrainer.");
            return 1;
        }

        var settings = new NpgsqlConnectionStringBuilder(connection.ConnectionString);
        if (settings.Database != DatabaseName ||
            settings.Host is not { } host ||
            !host.EndsWith(".neon.tech", StringComparison.OrdinalIgnoreCase) ||
            host.Contains(',') ||
            host.Contains("-pooler.", StringComparison.OrdinalIgnoreCase) ||
            settings.SslMode != SslMode.VerifyFull ||
            settings.ChannelBinding != ChannelBinding.Require)
        {
            Console.Error.WriteLine("Wymagane jest bezpośrednie połączenie z testową bazą Neon dogtrainer z weryfikacją TLS i Channel Binding.");
            return 1;
        }

        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        await db.Database.OpenConnectionAsync();

        await using var check = new NpgsqlCommand("SELECT current_database()", connection);
        if (await check.ExecuteScalarAsync() is not DatabaseName)
        {
            Console.Error.WriteLine("Aktywne połączenie wskazuje na inną bazę.");
            return 1;
        }

        if (await users.Users.AnyAsync())
        {
            Console.Error.WriteLine("W testowej bazie jest już konto Identity.");
            return 1;
        }

        var password = ReadPassword($"Hasło dla {OwnerName}: ");
        var confirmation = ReadPassword("Powtórz hasło: ");
        if (password.Length == 0 || !string.Equals(password, confirmation, StringComparison.Ordinal))
        {
            Console.Error.WriteLine("Hasło jest puste lub wpisane wartości się różnią.");
            return 1;
        }

        // The unique username index prevents duplicate owner accounts on concurrent runs.
        var result = await users.CreateAsync(new IdentityUser { UserName = OwnerName }, password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                Console.Error.WriteLine(error.Description);
            }

            return 1;
        }

        Console.WriteLine($"Utworzono konto {OwnerName} w bazie testowej {DatabaseName}.");
        return 0;
    }

    private static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        var password = new StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Length--;
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
            }
        }
    }
}
