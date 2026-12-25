using Godot;
using OldRealWar.Nucleo;
using System;

public partial class UnidadVisual : MeshInstance3D
{
	private Unidad _unidad;
	public override void _Ready()
	{
		_unidad = new Unidad(Catalogo.Apache, Bando.Jugador, System.Numerics.Vector2.Zero);

		_unidad.MoverHacia(new System.Numerics.Vector2(200, 0));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_unidad.Avanzar((float)delta);
		Position = new Vector3(_unidad.Posicion.X, 15, _unidad.Posicion.Y);
	}
}
