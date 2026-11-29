using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace JuegoPython;

public partial class Creditos : Window
{
    private static readonly string[] Roles =
    {
        "💻 Programación principal y lógica del juego",
        "🎨 Diseño de interfaz y experiencia de usuario",
        "🧠 Redacción del banco de preguntas y contenido",
        "🎙️ Guion y grabación del podcast promocional",
        "📚 Investigación, documentación y pruebas",
        "🤖 Integración de herramientas de IA",
        "🧪 Control de calidad y depuración de errores",
        "🗂️ Organización del código y estructura del proyecto",
        "🎯 Coordinación general y presentación final",
        "🖼️ Creación de recursos gráficos y multimedia"
    };

    public Creditos()
    {
        InitializeComponent();
        CargarCreditosAleatorios();
    }

    private void CargarCreditosAleatorios()
    {
        var rnd = new Random();
        var est = VentanaBienvenida.Estudiantes.OrderBy(_ => rnd.Next()).ToList();
        var roles = Roles.OrderBy(_ => rnd.Next()).ToList();

        var panel = this.FindControl<StackPanel>("panelEquipo");
        if (panel == null) return;

        panel.Children.Clear();
        for (int i = 0; i < est.Count; i++)
        {
            var rol = roles[i % roles.Count];
            var item = new TextBlock
            {
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                Margin = new Avalonia.Thickness(0, 2, 0, 2)
            };
            item.Inlines.Add(new Avalonia.Controls.Documents.Run
            {
                Text = $"• {est[i]} — ",
                FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Avalonia.Media.Brushes.White
            });
            item.Inlines.Add(new Avalonia.Controls.Documents.Run
            {
                Text = rol,
                Foreground = Avalonia.Media.Brushes.LightGray
            });
            panel.Children.Add(item);
        }
    }

    private void Cerrar_Click(object? s, RoutedEventArgs e) => Close();
}
