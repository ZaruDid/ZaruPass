using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.IO;
using ZaruPass.Core.Configuration;
using ZaruPass.Core.DataBase;
using ZaruPass.Program.Features.Clipboard;
using ZaruPass.Program.ViewModels;

namespace ZaruPass.Program;

public static class DI  
{
    public static void AddProgramServices(this IServiceCollection services)
    {
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZaruPass");
        var logger = new LoggerConfiguration()
            .WriteTo.File(Path.Combine(path, "logs/log-.txt"), rollingInterval: RollingInterval.Day)
            .CreateLogger();

        services.AddLogging(builder => builder.AddSerilog(logger));

        services.AddSingleton(_=> new Configurator()
            .SetConfigFolder(path)
            .Build());
        services.AddTransient(provider =>
        {
            var configurator = provider.GetRequiredService<Configurator>();
            var path = "";
            if (configurator.HasConfig())
            {
                var folder = provider.GetRequiredService<IStorageProvider>().OpenFolderBookmarkAsync(configurator.Config.PathDataBase).GetAwaiter().GetResult();
                path = folder?.TryGetLocalPath() ?? "";
            }
            return new PasswordRepository(path);
        });
        services.AddTransient<IClipboardService, SimpleClipboard>();

        services.AddTransient<MainViewModel>();
        services.AddTransient<AuthorizationWindowViewModel>();
        services.AddTransient<ConfigurationViewModel>();
        services.AddTransient<LoginingViewModel>();
        services.AddTransient<AddSiteViewModel>();
        services.AddTransient<SitesListViewModel>();
        services.AddAvaloniaStorage();
    }

    public static IServiceCollection AddAvaloniaStorage(this IServiceCollection services)
    {
        services.AddTransient<IStorageProvider>(provider =>
        {
            var topLevel = GetTopLevel()
                ?? throw new InvalidOperationException("TopLevel ещё не инициализирован.");

            return topLevel.StorageProvider;
        });

        return services;
    }

    private static TopLevel? GetTopLevel()
    {
        return Application.Current?.ApplicationLifetime switch
        {
            IClassicDesktopStyleApplicationLifetime desktop => desktop.MainWindow,
            ISingleViewApplicationLifetime singleView => TopLevel.GetTopLevel(singleView.MainView),
            _ => null
        };
    }

    private static byte[] ReadSecretKeyFunc(string path)
    {
        return new byte[0];
    }
}
