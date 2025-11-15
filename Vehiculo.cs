namespace Practicando;

public abstract class Vehiculo
{
    protected string Marca { get; set; }
    protected string Modelo { get; set; }

}

public class Auto : Vehiculo
{
    protected string CantPuertas { get; set; }
}