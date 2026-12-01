using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;

namespace JuegoPython;

public partial class VentanaBienvenida : Window
{
    // Lista centralizada de estudiantes (misma que en Créditos)
    public static readonly string[] Estudiantes =
    {
        "Cristian Montenegro",
        "Hector Carrasco",
        "Josue Castillo",
        "Luis Morales",
        "Raul del Cid"
    };

    public VentanaBienvenida()
    {
        InitializeComponent();

        // Mostrar los 5 estudiantes, uno por línea
        txtEstudiante.Text = string.Join("\n", Estudiantes);

        try
        {
            var uri = new Uri("avares://JuegoPython/imagenes/logoPyQuest.png");
            imgLogo.Source = new Bitmap(AssetLoader.Open(uri));
        }
        catch { imgLogo.Source = null; }

        btnIniciar.Click += BtnIniciar_Click;
        btnSalir.Click += BtnSalir_Click;
    }

    private void BtnIniciar_Click(object? sender, RoutedEventArgs e)
    {
        new MenuPrincipal().Show();
        Close();
    }

    private async void BtnSalir_Click(object? sender, RoutedEventArgs e)
    {
        var r = await Dialogos.PreguntarYesNo(this, "¿Seguro que deseas salir?", "Confirmar");
        if (r == ResultadoDialogo.Yes) Close();
    }
}
