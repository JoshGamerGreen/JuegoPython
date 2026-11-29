namespace JuegoPython;

public class Pregunta
{
    public string Enunciado { get; set; } = "";
    public string[] Opciones { get; set; } = new string[4];
    public int IndiceCorrecto { get; set; }
    public string Explicacion { get; set; } = "";

    public Pregunta(string enunciado, string[] opciones, int indiceCorrecto, string explicacion = "")
    {
        Enunciado = enunciado;
        Opciones = opciones;
        IndiceCorrecto = indiceCorrecto;
        Explicacion = explicacion;
    }
}
