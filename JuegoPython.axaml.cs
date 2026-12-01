using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Linq;

namespace JuegoPython;

public partial class JuegoPythonWindow : Window
{
    private List<Pregunta> banco = new();
    private List<Pregunta> actuales = new();
    private int indice = 0;
    private int puntos = 0;
    private int aciertos = 0;
    private const int TOTAL_PREGUNTAS = 20;
    private const int TIEMPO_LIMITE = 20;
    private DispatcherTimer timer = new();
    private int tiempoRestante;
    private bool partidaTerminada = false;

    public string NombreJugador { get; set; } = "Jugador";

    public JuegoPythonWindow()
    {
        InitializeComponent();
        CargarBancoPreguntas();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += Timer_Tick;
        btnA.Click += (_, _) => Responder(0);
        btnB.Click += (_, _) => Responder(1);
        btnC.Click += (_, _) => Responder(2);
        btnD.Click += (_, _) => Responder(3);
        btnSalirJuego.Click += BtnSalirJuego_Click;
        try
        {
            var uri = new Uri("avares://JuegoPython/imagenes/personaje_trivia.png");
            imgPersonaje.Source = new Bitmap(AssetLoader.Open(uri));
        }
        catch { }
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        txtJugador.Text = "👤 " + NombreJugador;
        PrepararPartida();
    }

    private void CargarBancoPreguntas()
    {
        banco = new List<Pregunta>
        {
            new("¿Qué palabra clave define una función en Python?", new[]{"def","func","function","define"}, 0,
                "Se usa 'def' para definir funciones."),
            new("¿Cuál es el tipo de dato de 3.14?", new[]{"int","float","str","bool"}, 1,
                "3.14 es un float (número decimal)."),
            new("¿Cómo se imprime en consola?", new[]{"echo()","print()","console.log()","printf()"}, 1,
                "print() muestra en consola."),
            new("¿Qué estructura es inmutable?", new[]{"list","dict","tuple","set"}, 2,
                "Las tuplas no se pueden modificar."),
            new("¿Cuál es el operador de potencia?", new[]{"^","**","//","%%"}, 1,
                "** es potencia. Ej: 2**3 = 8."),
            new("¿Qué devuelve len([1,2,3])?", new[]{"2","3","4","Error"}, 1,
                "len cuenta elementos: 3."),
            new("¿Cuál es un comentario válido?", new[]{"// comentario","# comentario","/* */","-- comentario"}, 1,
                "Python usa #."),
            new("¿Qué palabra se usa para heredar?", new[]{"extends","inherits","class Hijo(Padre):","derives"}, 2,
                "La herencia se indica con class Hijo(Padre)."),
            new("¿Qué tipo devuelve input()?", new[]{"int","float","str","bool"}, 2,
                "input() siempre devuelve string."),
            new("¿Qué hace 'break' en un bucle?", new[]{"Continúa","Sale del bucle","Reinicia","Ignora"}, 1,
                "break sale del bucle inmediatamente."),
            new("¿Cuál es el índice del último elemento de [10,20,30]?", new[]{"0","1","2","3"}, 2,
                "Los índices empiezan en 0, así que el último es 2."),
            new("¿Qué estructura guarda clave-valor?", new[]{"list","tuple","dict","set"}, 2,
                "dict guarda pares clave-valor."),
            new("¿Qué módulo se usa para matemáticas?", new[]{"math","numeric","calc","numbers"}, 0,
                "El módulo math trae funciones matemáticas."),
            new("¿Qué devuelve 10 // 3?", new[]{"3.33","3","4","Error"}, 1,
                "// es división entera: 3."),
            new("¿Cuál es la forma correcta de un bucle for?",
                new[]{"for i in range(5):","for (i=0;i<5;i++)","foreach i in 5","loop i to 5"}, 0,
                "for i in range(5): es la sintaxis correcta."),
            new("¿Qué hace 'import'?", new[]{"Exporta","Importa módulos","Borra","Crea variable"}, 1,
                "import trae módulos externos."),
            new("¿Qué tipo es True?", new[]{"int","str","bool","float"}, 2,
                "True y False son booleanos."),
            new("¿Cómo se crea una lista vacía?", new[]{"[]","()","{}","<>"}, 0,
                "[] crea una lista vacía."),
            new("¿Qué es None en Python?", new[]{"0","Cadena vacía","Ausencia de valor","Lista vacía"}, 2,
                "None representa ausencia de valor."),
            new("¿Qué palabra maneja errores?", new[]{"catch","try/except","handle","error"}, 1,
                "try/except maneja excepciones."),
            new("¿Qué hace append() en listas?", new[]{"Borra","Agrega al final","Ordena","Invierte"}, 1,
                "append() añade un elemento al final."),
            new("¿Cuál es la salida de print(2**3)?", new[]{"6","8","9","23"}, 1,
                "2**3 = 8."),
            new("¿Qué tipo es 'hola'?", new[]{"int","str","bool","list"}, 1,
                "Las cadenas son tipo str."),
            new("¿Qué hace range(3)?", new[]{"[1,2,3]","[0,1,2]","[0,1,2,3]","[3]"}, 1,
                "range(3) genera 0,1,2."),
            new("¿Qué palabra define una clase?", new[]{"object","class","struct","def"}, 1,
                "class define una clase."),
        };
    }

    private void PrepararPartida()
    {
        var rnd = new Random();
        actuales = banco.OrderBy(_ => rnd.Next()).Take(TOTAL_PREGUNTAS).ToList();
        indice = 0; puntos = 0; aciertos = 0;
        partidaTerminada = false;
        MostrarPregunta();
    }

    private void MostrarPregunta()
    {
        if (indice >= actuales.Count) { TerminarJuego(); return; }

        var p = actuales[indice];
        txtProgreso.Text = $"Pregunta {indice + 1} / {TOTAL_PREGUNTAS}";
        txtPuntos.Text = $"⭐ {puntos} pts";
        txtPregunta.Text = p.Enunciado;
        btnA.Content = "A) " + p.Opciones[0];
        btnB.Content = "B) " + p.Opciones[1];
        btnC.Content = "C) " + p.Opciones[2];
        btnD.Content = "D) " + p.Opciones[3];
        panelFeedback.IsVisible = false;
        HabilitarBotones(true);
        IniciarTimer();
    }

    private void IniciarTimer()
    {
        tiempoRestante = TIEMPO_LIMITE;
        txtTiempo.Text = $"⏱ {tiempoRestante}s";
        pbTiempo.Value = TIEMPO_LIMITE;
        timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        tiempoRestante--;
        txtTiempo.Text = $"⏱ {tiempoRestante}s";
        pbTiempo.Value = tiempoRestante;
        if (tiempoRestante <= 0)
        {
            timer.Stop();
            MostrarFeedback(false, "¡Tiempo agotado!");
        }
    }

    private void Responder(int opcion)
    {
        if (partidaTerminada) return;
        timer.Stop();
        var p = actuales[indice];
        bool correcta = opcion == p.IndiceCorrecto;
        MostrarFeedback(correcta, correcta ? "✅ ¡Correcto!" : "❌ Incorrecto");
    }

    private async void MostrarFeedback(bool correcta, string titulo)
    {
        HabilitarBotones(false);
        var p = actuales[indice];
        panelFeedback.IsVisible = true;
        txtFeedback.Text = titulo;
        txtFeedback.Foreground = correcta ? Brushes.LightGreen : Brushes.OrangeRed;
        txtExplicacion.Text = $"Respuesta correcta: {p.Opciones[p.IndiceCorrecto]}\n{p.Explicacion}";

        if (correcta) { puntos += 5; aciertos++; txtPuntos.Text = $"⭐ {puntos} pts"; }

        await System.Threading.Tasks.Task.Delay(2500);
        indice++;
        MostrarPregunta();
    }

    private void HabilitarBotones(bool h) =>
        btnA.IsEnabled = btnB.IsEnabled = btnC.IsEnabled = btnD.IsEnabled = h;

    private async void BtnSalirJuego_Click(object? sender, RoutedEventArgs e)
    {
        if (partidaTerminada) return;
        timer.Stop();
        var r = await Dialogos.PreguntarYesNo(this,
            "¿Seguro que quieres salir de la partida?\nSe perderá el progreso actual.",
            "Salir del juego");
        if (r == ResultadoDialogo.Yes)
        {
            partidaTerminada = true;
            new VentanaBienvenida().Show();
            Close();
        }
        else
        {
            if (tiempoRestante > 0) timer.Start();
        }
    }

    private async void TerminarJuego()
    {
        if (partidaTerminada) return;
        partidaTerminada = true;
        timer.Stop();
        double porcentaje = (double)aciertos / TOTAL_PREGUNTAS * 100;
        string nivel = porcentaje >= 90 ? "Maestro 🏆" :
                       porcentaje >= 75 ? "Avanzado 🥇" :
                       porcentaje >= 50 ? "Intermedio 🥈" : "Básico 🥉";

        PuntajeManager.Guardar(new RegistroPuntaje
        {
            Nombre = NombreJugador, Puntos = puntos,
            Aciertos = aciertos, Total = TOTAL_PREGUNTAS,
            Fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm"), Nivel = nivel
        });

        await Dialogos.MostrarMensaje(this,
            $"🎮 Fin del juego\n\n" +
            $"Jugador: {NombreJugador}\n" +
            $"Puntaje: {puntos} pts\n" +
            $"Aciertos: {aciertos} / {TOTAL_PREGUNTAS}\n" +
            $"Porcentaje: {porcentaje:F1}%\n" +
            $"Nivel: {nivel}",
            "Resultado Final");

        new MenuPrincipal().Show();
        Close();
    }
}
