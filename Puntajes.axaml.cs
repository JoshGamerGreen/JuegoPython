using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.Generic;
using System.Linq;

namespace JuegoPython;

public partial class Puntajes : Window
{
    public Puntajes()
    {
        InitializeComponent();
        var lista = PuntajeManager.Cargar();
        var vista = new List<FilaPuntaje>();
        int i = 1;
        foreach (var r in lista)
        {
            vista.Add(new FilaPuntaje
            {
                Indice = i++,
                Nombre = r.Nombre,
                Puntos = r.Puntos,
                AciertosTexto = $"{r.Aciertos}/{r.Total}",
                Nivel = r.Nivel,
                Fecha = r.Fecha
            });
        }
        dgPuntajes.ItemsSource = vista;
    }
    private void Cerrar_Click(object? s, RoutedEventArgs e) => Close();
}
