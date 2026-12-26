using Godot;
using OldRealWar.Nucleo;
using System;

public partial class UnidadVisual : Node3D
{
	private const float AlturaVuelo = 15f;

	private Unidad _unidad;
	private Node3D _rotorPrincipalHelicoptero;
	private Node3D _rotorColaHelicoptero;
	private float _rumboAnterior;
	private float _inclinacion;

	[Export]
	public Modelo Modelo { get; set; } = Modelo.Apache;

	public override void _Ready()
	{
		_unidad = new Unidad(Catalogo.Obtener(Modelo), Bando.Jugador, new System.Numerics.Vector2(Position.X, Position.Z));

		_rotorPrincipalHelicoptero = (Node3D)FindChild("Rotor_principal");
		_rotorColaHelicoptero = (Node3D)FindChild("Rotor_cola");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_unidad.Avanzar((float)delta);

		Position = new Vector3(_unidad.Posicion.X, AlturaVuelo, _unidad.Posicion.Y);

		float gradosGirados = _unidad.Rumbo - _rumboAnterior;
		_rumboAnterior = _unidad.Rumbo;

		float giroMaximo = (float)delta * Escala.GiroAEscala(_unidad.TipoDeUnidad.VelocidadDeGiro);
		float giro = gradosGirados / giroMaximo;
		float avance = _unidad.VelocidadActual / _unidad.TipoDeUnidad.VelocidadCrucero;

		float inclinacionDeseada = _unidad.TipoDeUnidad.InclinacionMaxima * giro * avance;
		_inclinacion = Mathf.Lerp(_inclinacion, inclinacionDeseada, 4 * (float)delta);

		if (_rotorPrincipalHelicoptero != null)
		{
			_rotorPrincipalHelicoptero.RotateY(20 * (float)delta);
			_rotorColaHelicoptero.RotateX(20 * (float)delta);
		}

		RotationDegrees = new Vector3(0, -_unidad.Rumbo - 90, -_inclinacion);
	}

	public override void _UnhandledInput(InputEvent evento)
	{
		if (evento is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } clic)
		{
			Camera3D camara = GetViewport().GetCamera3D();
			Vector3 origen = camara.ProjectRayOrigin(clic.Position);
			Vector3 direccion = camara.ProjectRayNormal(clic.Position);

			Plane suelo = new Plane(Vector3.Up, 0);
			Vector3? punto = suelo.IntersectsRay(origen, direccion);

			if (punto != null)
			{
				_unidad.MoverHacia(new System.Numerics.Vector2(punto.Value.X, punto.Value.Z));
			}
		}
		
	}
}
