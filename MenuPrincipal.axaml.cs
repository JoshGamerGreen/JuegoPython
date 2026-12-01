using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;

namespace JuegoPython;

public partial class MenuPrincipal : Window
{
    public MenuPrincipal()
    {
        InitializeComponent();
        try
        {
            var uri = new Uri("avares://JuegoPython/imagenes/fondo_del_menu.png");
            imgFondo.Source = new Bitmap(AssetLoader.Open(uri));
        }
        catch { }

        btnJugar.Click += BtnJugar_Click;
        btnInstrucciones.Click += (_, _) => new Instrucciones().ShowDialog(this);
        btnPuntajes.Click += (_, _) => new Puntajes().ShowDialog(this);
        btnCreditos.Click += (_, _) => new Creditos().ShowDialog(this);
        btnSalir.Click += async (_, _) =>
        {
            var r = await Dialogos.PreguntarYesNo(this, "¿Salir al escritorio?", "Confirmar");
            if (r == ResultadoDialogo.Yes) Close();
        };
    }

    private async void BtnJugar_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var nombre = await Dialogos.PedirTexto(this, "¿Cómo te llamas, jugador?", "Nombre del jugador", "Jugador");
        if (string.IsNullOrWhiteSpace(nombre)) return; // canceló
        var juego = new JuegoPythonWindow();
        juego.NombreJugador = nombre;
        juego.Show();
        Close();
    }
}
