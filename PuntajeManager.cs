using System.IO;

namespace JuegoPython;

public class RegistroPuntaje
{
    public string Nombre { get; set; } = "";
    public int Puntos { get; set; }
    public int Aciertos { get; set; }
    public int Total { get; set; }
    public string Fecha { get; set; } = "";
    public string Nivel { get; set; } = "";
}

public static class PuntajeManager
{
    private static string Ruta = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "JuegoPython", "puntajes.txt");

    public static List<RegistroPuntaje> Cargar()
    {
        var lista = new List<RegistroPuntaje>();
        if (!File.Exists(Ruta)) return lista;
        foreach (var linea in File.ReadAllLines(Ruta))
        {
            var p = linea.Split('|');
            if (p.Length >= 6)
                lista.Add(new RegistroPuntaje
                {
                    Nombre = p[0], Puntos = int.Parse(p[1]),
                    Aciertos = int.Parse(p[2]), Total = int.Parse(p[3]),
                    Fecha = p[4], Nivel = p[5]
                });
        }
        return lista.OrderByDescending(x => x.Puntos).ToList();
    }

    public static void Guardar(RegistroPuntaje r)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Ruta)!);
        File.AppendAllText(Ruta, $"{r.Nombre}|{r.Puntos}|{r.Aciertos}|{r.Total}|{r.Fecha}|{r.Nivel}\n");
    }
}
