using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LibVLCSharp.Shared;

namespace JuegoPython;

public partial class App : Application
{
    private LibVLC? libVlc;
    private MediaPlayer? musica;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        IniciarMusica();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new VentanaBienvenida();

            desktop.Exit += (s, e) =>
            {
                musica?.Stop();
                musica?.Dispose();
                libVlc?.Dispose();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void IniciarMusica()
    {
        try
        {
            Core.Initialize();
            libVlc = new LibVLC();

            string ruta = Path.Combine(AppContext.BaseDirectory, "brainage.mp3");
            var media = new Media(libVlc, ruta, FromType.FromPath);
            media.AddOption(":input-repeat=65535");   // bucle

            musica = new MediaPlayer(media) { Volume = 70 };
            musica.Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine("No se pudo iniciar la música: " + ex.Message);
        }
    }
}