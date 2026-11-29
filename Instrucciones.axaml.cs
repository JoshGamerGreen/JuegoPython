using Avalonia.Controls;
using Avalonia.Interactivity;
namespace JuegoPython;
public partial class Instrucciones : Window
{
    public Instrucciones() => InitializeComponent();
    private void Cerrar_Click(object? s, RoutedEventArgs e) => Close();
}
