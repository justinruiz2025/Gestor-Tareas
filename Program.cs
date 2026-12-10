var tareas = new List<(string Nombre, int Prioridad)>
{
    ("Repasar Git", 1),
    ("Hacer el deber", 2)
};
foreach (var t in tareas.OrderBy(t => t.Prioridad))
{
    Console.WriteLine($"[{t.Prioridad}] {t.Nombre}");
}
Console.WriteLine("Probando Pull Request");