using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using EducationDE.Models;

namespace EducationDE;

public partial class App : Application
{
    public static DAvajnoDbDbDemoconnectionFdbContext DbContext { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var options = new DbContextOptionsBuilder<DAvajnoDbDbDemoconnectionFdbContext>()
            .UseFirebird("User=sysdba;Password=1;Database=D:\\avajno\\DB\\db\\DEMOCONNECTION.FDB;DataSource=localhost;Port=3050;Dialect=3;Charset=UTF8;")
            .Options;

        DbContext = new DAvajnoDbDbDemoconnectionFdbContext(options); 


       if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
{
    desktop.MainWindow = new LoginWindow();
}

        base.OnFrameworkInitializationCompleted();
    }
}