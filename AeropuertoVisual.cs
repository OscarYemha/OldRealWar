using Godot;
using OldRealWar.Nucleo;

public partial class AeropuertoVisual : Node3D
{
    private Aeropuerto _aeropuerto;
    public Aeropuerto Aeropuerto => _aeropuerto;

    public override void _Ready()
    {
        _aeropuerto = new Aeropuerto(new System.Numerics.Vector2(GlobalPosition.X, GlobalPosition.Z));

        foreach (Node nodo in FindChildren("Helipuerto_*"))
        {
            var punto = (Node3D)nodo;

			_aeropuerto.AgregarPlaza(new System.Numerics.Vector2(punto.GlobalPosition.X, punto.GlobalPosition.Z));
        }

		AddToGroup("aeropuertos");
    }
}
