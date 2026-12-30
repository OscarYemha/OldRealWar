using Godot;
using OldRealWar.Nucleo;

public partial class AeropuertoVisual : Node3D
{
    private Aeropuerto _aeropuerto;
    public Aeropuerto Aeropuerto => _aeropuerto;

    public override void _Ready()
    {
		var oeste = (Node3D)FindChild("Pista_oeste");
		var este = (Node3D)FindChild("Pista_este");

		var pista = new Pista(
			new System.Numerics.Vector2(oeste.GlobalPosition.X, oeste.GlobalPosition.Z), new System.Numerics.Vector2(este.GlobalPosition.X, este.GlobalPosition.Z));

        _aeropuerto = new Aeropuerto(new System.Numerics.Vector2(GlobalPosition.X, GlobalPosition.Z), pista);

        foreach (Node nodo in FindChildren("Helipuerto_*"))
        {
            var punto = (Node3D)nodo;

			_aeropuerto.AgregarPlaza(new System.Numerics.Vector2(punto.GlobalPosition.X, punto.GlobalPosition.Z));
        }

		AddToGroup("aeropuertos");
    }
}
