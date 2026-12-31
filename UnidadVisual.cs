using Godot;
using OldRealWar.Nucleo;
using System;

public partial class UnidadVisual : Node3D
{
	private Aeronave _unidad;
	public Aeronave Unidad => _unidad;
	private Node3D _rotorPrincipalHelicopteroApache;
	private Node3D _rotorColaHelicopteroApache;
	private Godot.Collections.Array<Node> _helices;
	private float _rumboAnterior;
	private float _inclinacion;
	private const float NarizArribaAvion = 15f;
	private const float VelocidadDeCabeceo = 5f;
	private const float NarizEnFinal = 6f;
	private const float NarizAbajoHelicoptero = 12f;
	private float _cabeceo;
	private const float AlturaDelTren = 30f;
	private AnimationPlayer _animacion;
	private bool _trenGuardado;
	private MeshInstance3D _marcaSeleccionado;
	private MeshInstance3D _llamaTobera;
	private float _largoDeLlamaDeTobera;
	private HumoDeRuedas _humoRuedas;
	private AudioStreamPlayer3D _ruedasAvion;
	private EstadoDeVuelo _estadoAnterior;

	[Export]
	public Modelo Modelo { get; set; } = Modelo.Apache;

	[Export]
	public EstadoDeVuelo EstadoInicial { get; set; } = EstadoDeVuelo.EnVuelo;

	[Export] public AudioStream SonidoDeMotor;

	[Export] public PackedScene Paracaidas;
	[Export] public Vector3 EngancheDelParacaidas { get; set; } = new(0, 2.9f, 16.4f);
	private Node3D _paracaidas;
	private AudioStreamPlayer3D _motor;

	public override void _Ready()
	{
		AddToGroup("unidades");

		_unidad = new Aeronave(Catalogo.Obtener(Modelo), Bando.Jugador, new System.Numerics.Vector2(Position.X, Position.Z), EstadoInicial);

		_humoRuedas = new HumoDeRuedas();
		AddChild(_humoRuedas);
		_humoRuedas.Position = new Vector3(0, 0.5f, 1.4f);

		_rotorPrincipalHelicopteroApache = (Node3D)FindChild("Rotor_principal");
		_rotorColaHelicopteroApache = (Node3D)FindChild("Rotor_cola");

		_helices = FindChildren("Helice_*");

		float radio = _unidad.TipoDeUnidad.Envergadura * 0.75f;
		_marcaSeleccionado = new MeshInstance3D
		{
			Mesh = new TorusMesh { InnerRadius = radio, OuterRadius = radio * 1.1f },
			MaterialOverride = new StandardMaterial3D
			{
				AlbedoColor = Colors.LimeGreen,
				ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded
			},
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
			Visible = false
		};
		AddChild(_marcaSeleccionado);

		_animacion = FindChild("AnimationPlayer") as AnimationPlayer;

		_llamaTobera = FindChild("Llama") as MeshInstance3D;

		if (_llamaTobera != null)
		{
			_llamaTobera.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
		}

		_motor = new AudioStreamPlayer3D();
		if (SonidoDeMotor is AudioStreamOggVorbis ogg)
		{
			ogg.Loop = true;
		}
		_motor.Stream = SonidoDeMotor;
		_motor.UnitSize = 60;
		_motor.MaxDistance = 2000;
		AddChild(_motor);
		_motor.Play();

		_ruedasAvion = new AudioStreamPlayer3D();
		_ruedasAvion.Stream = GD.Load<AudioStream>("res://Sonidos/toque-pista.ogg");
		_ruedasAvion.UnitSize = 60;
		_ruedasAvion.MaxDistance = 2000;
		AddChild(_ruedasAvion);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_unidad.Avanzar((float)delta);

		Position = new Vector3(_unidad.Posicion.X, _unidad.Altura, _unidad.Posicion.Y);

		float gradosGirados = _unidad.Rumbo - _rumboAnterior;
		_rumboAnterior = _unidad.Rumbo;

		float giroMaximo = (float)delta * Escala.GiroAEscala(_unidad.TipoDeUnidad.VelocidadDeGiro);
		float giro = giroMaximo > 0 ? gradosGirados / giroMaximo : 0;
		float avance = _unidad.VelocidadActual / _unidad.TipoDeUnidad.VelocidadCrucero;
		float giroDeRotoresYHelices = 20 * _unidad.Potencia * (float)delta;

		float inclinacionDeseada = _unidad.TipoDeUnidad.InclinacionMaxima * giro * avance;
		_inclinacion = Mathf.Lerp(_inclinacion, inclinacionDeseada, 4 * (float)delta);


		if (_rotorPrincipalHelicopteroApache != null)
		{
			_rotorPrincipalHelicopteroApache.RotateY(giroDeRotoresYHelices);
			_rotorColaHelicopteroApache.RotateX(giroDeRotoresYHelices);
		}

		foreach (Node3D helice in _helices)
		{
			helice.RotateZ(giroDeRotoresYHelices);
		}


		float cabeceoDeseado = 0;
		if (_unidad.TipoDeUnidad.PuedeDetenerse)
		{
			cabeceoDeseado = -NarizAbajoHelicoptero * avance;
		}
		else if (_unidad.EstadoDeVuelo == EstadoDeVuelo.Despegando && _unidad.VelocidadActual >= _unidad.TipoDeUnidad.VelocidadDeDespegue * 0.95f)
		{
			cabeceoDeseado = NarizArribaAvion;
		}
		else if (_unidad.Tramo == TramoDeCircuitoDeAterrizaje.Final)
		{
			cabeceoDeseado = NarizEnFinal;
		}

		if (_unidad.TipoDeUnidad.PuedeDetenerse)
		{
			_cabeceo = Mathf.Lerp(_cabeceo, cabeceoDeseado, 2f * (float)delta);
		}
		else
		{
			_cabeceo = Mathf.MoveToward(_cabeceo, cabeceoDeseado, VelocidadDeCabeceo * (float)delta);
		}

		RotationDegrees = new Vector3(_cabeceo, -_unidad.Rumbo - 90, -_inclinacion);

		_marcaSeleccionado.GlobalRotation = Vector3.Zero;

		bool deberiaRetraerTrenAterrizaje = _unidad.Altura > AlturaDelTren;
		if (_animacion != null && deberiaRetraerTrenAterrizaje != _trenGuardado)
		{
			if (deberiaRetraerTrenAterrizaje)
			{
				_animacion.Play("Guardar_tren");
			}
			else
			{
				_animacion.PlayBackwards("Guardar_tren");
			}

			_trenGuardado = deberiaRetraerTrenAterrizaje;
		}

		if (_llamaTobera != null)
		{
			float largoDeseado = _unidad.EstadoDeVuelo == EstadoDeVuelo.Despegando && _unidad.Potencia == 1 ? 1 : 0;
			_largoDeLlamaDeTobera = Mathf.Lerp(_largoDeLlamaDeTobera, largoDeseado, 5f * (float)delta);

			_llamaTobera.Visible = _largoDeLlamaDeTobera > 0.05f;
			_llamaTobera.Scale = new Vector3(1, 1, MathF.Max(0.05f, _largoDeLlamaDeTobera));
		}

		_motor.VolumeDb = Mathf.LinearToDb(Mathf.Max(0.001f, _unidad.Potencia));
		_motor.PitchScale = Mathf.Lerp(0.5f, 1f, _unidad.Potencia);

		if (!_unidad.TipoDeUnidad.PuedeDetenerse && _unidad.EstadoDeVuelo == EstadoDeVuelo.Aterrizando && _estadoAnterior != EstadoDeVuelo.Aterrizando)
		{
			_ruedasAvion.Play();
			_humoRuedas.Largar();
			AbrirParacaidas();
		}

		if (_estadoAnterior == EstadoDeVuelo.Aterrizando && _unidad.EstadoDeVuelo != EstadoDeVuelo.Aterrizando)
		{
			SoltarParacaidas();
		}

		_estadoAnterior = _unidad.EstadoDeVuelo;
	}

	public void MostrarMarcaSeleccionado(bool mostrar)
	{
		_marcaSeleccionado.Visible = mostrar;
	}

	private void AbrirParacaidas()
	{
		if (Paracaidas == null)
		{
			return;
		}

		_paracaidas = Paracaidas.Instantiate<Node3D>();
		AddChild(_paracaidas);
		_paracaidas.Position = EngancheDelParacaidas;

		var animacion = (AnimationPlayer)_paracaidas.FindChild("AnimationPlayer");
		animacion.Play("Abrir");
		animacion.Seek(0, true);
	}

	private void SoltarParacaidas()
	{
		if (_paracaidas == null)
		{
			return;
		}

		Node3D suelto = _paracaidas;
		_paracaidas = null;

		suelto.Reparent(GetParent());

		var animacion = (AnimationPlayer)suelto.FindChild("AnimationPlayer");
		animacion.Play("Desinflar");

		Tween espera = suelto.CreateTween();
		espera.TweenInterval(8);
		espera.TweenCallback(Callable.From(suelto.QueueFree));
	}
}
