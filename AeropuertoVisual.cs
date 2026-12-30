using Godot;
using OldRealWar.Nucleo;

public partial class AeropuertoVisual : Node3D
{
    private Aeropuerto _aeropuerto;
    public Aeropuerto Aeropuerto => _aeropuerto;
	private Node3D _radarRotatorio;

    public override void _Ready()
    {
		var oeste = (Node3D)FindChild("Pista_oeste");
		var este = (Node3D)FindChild("Pista_este");

		var pista = new Pista(PosicionEnElMapa(oeste), PosicionEnElMapa(este));

        _aeropuerto = new Aeropuerto(PosicionEnElMapa(this), pista);

        foreach (Node nodo in FindChildren("Helipuerto_*"))
        {
            var punto = (Node3D)nodo;

			_aeropuerto.AgregarPlaza(PosicionEnElMapa(punto));
        }

		foreach (Node nodo in FindChildren("Plaza_*"))
		{
			var punto = (Node3D)nodo;

			_aeropuerto.AgregarPlaza(PosicionEnElMapa(punto), TipoDePlaza.Avion);
		}

		_radarRotatorio = (Node3D)FindChild("Radar");

		AddToGroup("aeropuertos");
    }

	public override void _Process(double delta)
	{
		float giroDeRadar = 1.2f * (float)delta;

		if (_radarRotatorio != null)
		{
			_radarRotatorio.RotateY(giroDeRadar);
		}
	}

	private static System.Numerics.Vector2 PosicionEnElMapa(Node3D nodo)
	{
		return new System.Numerics.Vector2(nodo.GlobalPosition.X, nodo.GlobalPosition.Z);
	}
}
