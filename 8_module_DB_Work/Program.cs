using _8_module_DB_Work.Data;
using _8_module_DB_Work.Models;
using Microsoft.Extensions.Configuration;
namespace _8_module_DB_Work
{
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();


            string connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Строка подключение не найдена в appsettings.json");


            var adoNetRepos = new AdoNetUserRepository(connectionString);
            var efContext = new EFAppDbContext(connectionString);
            var efRepos = new EFUserRepository(efContext);


            await efContext.Database.EnsureCreatedAsync();

            Console.WriteLine("--TEST ADO.NET--");

            //Создание пользователя ADO.NET
            var newUser = new User { UserName = "AdoUser", Email = "adouser@example.com" };
            int adoId = await adoNetRepos.CreateUserAsync(newUser);
            Console.WriteLine($"ADO: Created user with ID: {adoId}");

            //Получение пользователя ADO.NET
            var adoUser = await adoNetRepos.GetUserByIdAsync(adoId);
            Console.WriteLine($"ADO: Found user: {adoUser?.UserName}, {adoUser?.Email}");

            //Обновление пользователя ADO.NET
            adoUser.UserName = "UpdatedAdoUser";
            await adoNetRepos.UpdateUserAsync(adoUser);
            Console.WriteLine($"ADO: Updated user: {adoUser.UserName}, {adoUser.Email}");

            //Удаление пользователя ADO.NET
            await adoNetRepos.DeleteUserAsync(adoId);
            Console.WriteLine($"ADO: Deleted user with ID: {adoId}");

            Console.WriteLine("\n--TEST Entity Framework--");

            //Создание пользователя EF
            var newEfUser = new User { UserName = "EfUser", Email = "efuser@example.com" };
            var efId = await efRepos.CreateUserAsync(newEfUser);
            Console.WriteLine($"EF: Created user with ID: {efId}");

            //Получение пользователя EF
            var efUser = await efRepos.GetUserByIdAsync(efId);
            Console.WriteLine($"EF: Found user: {efUser?.UserName}, {efUser?.Email}");

            //Обновление пользователя EF
            efUser.UserName = "UpdatedEfUser";
            await efRepos.UpdateUserAsync(efUser);
            Console.WriteLine($"EF: Updated user: {efUser.UserName}, {efUser.Email}");

            //Удаление пользователя EF
            await efRepos.DeleteUserAsync(efId);
            Console.WriteLine($"EF: Deleted user with ID: {efId}");

            Console.ReadKey();
            return 0;
        }
    }


}