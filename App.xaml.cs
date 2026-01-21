using System.Configuration;
using System.Data;
using System.Windows;
using EmployeeDetails.Data;
using EmployeeDetails.Services;
using EmployeeDetails.ViewModels;
using EmployeeDetails.ViewModels.Pages;
using EmployeeDetails.ViewModels.Windows;
using EmployeeDetails.Views;
using EmployeeDetails.Views.Pages;
using EmployeeDetails.Views.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


namespace EmployeeDetails
{
    /// <summary>
    /// Interaction logic for App.xaml//Just for editing
    /// </summary>
    
    public partial class App : Application
    {
        public static IHost _host { get; private set; } = null!;
        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, config) =>
                {
                    // Add appsettings.json for connection string
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    // Get connection string from configuration
                    var connectionString = context.Configuration.GetConnectionString("DefaultConnection");

                    // Register DbContext 
                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseSqlServer(
                            connectionString,
                            sqlOptions => sqlOptions.MaxBatchSize(100)
                        ).UseLazyLoadingProxies();

                        options.LogTo(Console.WriteLine,
                          new[] { DbLoggerCategory.Database.Command.Name },
                          Microsoft.Extensions.Logging.LogLevel.Error,
                          Microsoft.EntityFrameworkCore.Diagnostics.DbContextLoggerOptions.Level |
                          Microsoft.EntityFrameworkCore.Diagnostics.DbContextLoggerOptions.LocalTime)
#if DEBUG
                        .EnableSensitiveDataLogging(true);
#endif
#if RELEASE
                        .EnableSensitiveDataLogging(false);
#endif
                    });


                    // Register Services
                    services.AddScoped<EmployeeServices>();
                    services.AddSingleton<DialogService>();
                    services.AddSingleton<VehicleService>();

                    // Register ViewModels
                    services.AddTransient<MDIWindowViewModel>();
                    services.AddTransient<EmployeeViewModel>();
                    services.AddTransient<VehicleViewModel>();
                    
                    // Register Windows
                    services.AddTransient<MDIWindow>();

                    // Register Pages
                    services.AddTransient<EmployeePage>();
                    services.AddTransient<VehiclePage>();

                })
                .Build();
        }
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            await _host.StartAsync();

            //ensure database is created
            using (var scope = _host.Services.CreateScope())
            {
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    // Apply any pending migrations
                    await dbContext.Database.MigrateAsync();
                }
                catch (Exception ex)
                {                   
                    MessageBox.Show($"Database connection failed: {ex.Message}\n\n" +
                        "Please check your connection string in appsettings.json",
                        "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Shutdown();
                    return;
                }
            }
            var mainWindow = _host.Services.GetRequiredService<MDIWindow>();
            mainWindow.Show();            
        }
        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
            base.OnExit(e);
        }

    }

}

