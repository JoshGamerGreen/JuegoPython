using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.Threading.Tasks;

namespace JuegoPython;

public enum ResultadoDialogo { Yes, No, Cancel, Ok }

public static class Dialogos
{
    public static async Task MostrarMensaje(Window owner, string texto, string titulo, string icono = "i")
    {
        var dlg = new Window
        {
            Title = titulo, Width = 420, Height = 220,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false, Background = new SolidColorBrush(Color.Parse("#1e1e2e"))
        };
        var btn = new Button { Content = "OK", HorizontalAlignment = HorizontalAlignment.Center, Width = 100 };
        btn.Click += (_, _) => dlg.Close();
        dlg.Content = new StackPanel
        {
            Margin = new Thickness(20), Spacing = 15,
            Children =
            {
                new TextBlock { Text = texto, TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White },
                btn
            }
        };
        await dlg.ShowDialog(owner);
    }

    public static async Task<ResultadoDialogo> PreguntarYesNo(Window owner, string texto, string titulo)
    {
        ResultadoDialogo res = ResultadoDialogo.No;
        var dlg = new Window
        {
            Title = titulo, Width = 420, Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false, Background = new SolidColorBrush(Color.Parse("#1e1e2e"))
        };
        var si = new Button { Content = "Sí", Width = 90 };
        var no = new Button { Content = "No", Width = 90 };
        si.Click += (_, _) => { res = ResultadoDialogo.Yes; dlg.Close(); };
        no.Click += (_, _) => { res = ResultadoDialogo.No; dlg.Close(); };
        dlg.Content = new StackPanel
        {
            Margin = new Thickness(20), Spacing = 15,
            Children =
            {
                new TextBlock { Text = texto, TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White },
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Spacing = 20,
                    Children = { si, no }
                }
            }
        };
        await dlg.ShowDialog(owner);
        return res;
    }

    // NUEVO: pide un texto al usuario (nombre del jugador)
    public static async Task<string?> PedirTexto(Window owner, string texto, string titulo,
                                                 string porDefecto = "", int maxLen = 30)
    {
        string? resultado = null;
        var dlg = new Window
        {
            Title = titulo, Width = 440, Height = 220,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false, Background = new SolidColorBrush(Color.Parse("#1e1e2e"))
        };
        var txt = new TextBox
        {
            Text = porDefecto,
            Watermark = "Escribe tu nombre...",
            MaxLength = maxLen,
            Width = 360
        };
        var ok = new Button { Content = "Aceptar", Width = 100, Background = new SolidColorBrush(Color.Parse("#a6e3a1")) };
        var cancel = new Button { Content = "Cancelar", Width = 100 };
        ok.Click += (_, _) =>
        {
            var val = (txt.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(val))
            {
                txt.Text = "";
                return;
            }
            resultado = val;
            dlg.Close();
        };
        cancel.Click += (_, _) => { resultado = null; dlg.Close(); };

        dlg.Content = new StackPanel
        {
            Margin = new Thickness(20), Spacing = 15,
            Children =
            {
                new TextBlock { Text = texto, TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White },
                txt,
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Spacing = 20,
                    Children = { ok, cancel }
                }
            }
        };
        await dlg.ShowDialog(owner);
        return resultado;
    }
}
