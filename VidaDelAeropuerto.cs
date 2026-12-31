using Godot;
using OldRealWar.Nucleo;
using System;
using System.Collections.Generic;

// Solo ambiente: vehículos que recorren el aeropuerto y la manga de viento.
// No toca ninguna regla del juego. Va como hijo de la escena del aeropuerto.
public partial class VidaDelAeropuerto : Node3D
{
	[Export] public PackedScene CamionDeBomberos;
	[Export] public PackedScene Cisterna;
	[Export] public PackedScene Tractor;
	[Export] public PackedScene Furgon;
	[Export] public PackedScene Jeep;
	[Export] public PackedScene Camioneta;

	private const float VelocidadEnRecta = 5.5f;
	private const float VelocidadEnCurva = 2.6f;
	private const float VelocidadEnPlataforma = 4f;
	private const float Carril = 1.7f;
	private const float RadioDeCurva = 6f;
	private const float LugarParaElAvion = 14f;

	// Calles: puntos (X, Z) medidos desde el centro del aeropuerto.
	private static readonly Vector2[] Nodos =
	[
		new(-452, -114),    // 0  plataforma de alerta (final de calle)
		new(-452, -190),    // 1
		new(-290, -190),    // 2
		new(-290, -295.5f), // 3
		new(-98.5f, -295.5f), // 4
		new(-98.5f, -280),  // 5
		new(-75, -280),     // 6
		new(80, -280),      // 7
		new(150, -280),     // 8
		new(324.5f, -280),  // 9
		new(324.5f, -232),  // 10 radar (de paso)
		new(-75, -220),     // 11
		new(80, -220),      // 12
		new(-255.5f, -220), // 13
		new(-255.5f, -190), // 14
		new(255.5f, -220),  // 15
		new(255.5f, -135),  // 16
		new(300, -135),     // 17 combustible (final de calle)
		new(255.5f, -30.5f), // 18
		new(383, -30.5f),   // 19 cuartel de bomberos (final de calle)
		new(150, -298),     // 20
		new(176, -298),     // 21 estacionamiento (final de calle)
		new(-175, -220),    // 22 hangares
		new(20, -220),      // 23 edificio de pilotos
		new(170, -220),     // 24 refugios
		new(255.5f, -202), new(255.5f, -126), new(255.5f, -50),    // 25 26 27 bordes de la plataforma
		new(-255.5f, -202), new(-255.5f, -126), new(-255.5f, -50), // 28 29 30
		new(0, -280),       // 31 frente de los cuarteles
	];

	private static readonly (int, int)[] Calles =
	[
		(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 31), (31, 7), (7, 8), (8, 9), (9, 10),
		(6, 11), (7, 12), (2, 14), (13, 22), (22, 11), (11, 23), (23, 12), (12, 24), (24, 15),
		(15, 25), (25, 16), (16, 17), (16, 26), (26, 27), (27, 18), (18, 19), (8, 20), (20, 21),
		(13, 28), (28, 14), (14, 29), (29, 30), (26, 29), (25, 28), (27, 30),
	];

	// Finales de calle donde se da la vuelta, con el medio ancho que hay para girar.
	private static readonly Dictionary<int, float> Vueltas = new()
	{
		[0] = 5f, [17] = 5f, [19] = 4.6f, [21] = 4f, [10] = 0f,
	};

	// Esquinas curvas de las calles de servicio, con su radio.
	private static readonly Dictionary<int, float> EsquinasAmplias = new() { [1] = 14, [3] = 14, [9] = 14, [4] = 7.75f, [5] = 7.75f };

	private static readonly int[] Paseo = [0, 17, 19, 21, 22, 23, 24, 31];

	private sealed class Vehiculo
	{
		public Node3D Cuerpo;
		public Node3D Remolque;
		public Node3D Pasajero;
		public float LargoDelRemolque = 2.5f;
		public float RumboDelRemolque;
		public float DistanciaEntreEjes;
		public readonly List<(Node3D Rueda, float Radio)> Ruedas = [];
		public List<Vector2> Camino = [];
		public List<float> Metros = [];
		public float Avance;
		public float Velocidad;
		public float Rumbo;
		public int Nodo;
		public int Anterior = -1;
		public int[] Bases;
		public bool VisitaAviones;
		public bool TocaAvion;
		public float Espera;
		public float ParadaEnAvion = -1;
		public float EntradaAPlataforma = -1;
		public float SalidaDePlataforma = -1;
		public UnidadVisual Avion;
		public float Trabado;
		public float SinMirar;
		public bool DetrasDeOtro;
		public float Corrido;
		public float Desvio;
		public Vector2 Lugar;
	}

	private readonly List<Vehiculo> _vehiculos = [];
	private readonly List<int>[] _vecinos = new List<int>[Nodos.Length];
	private readonly List<Vector2> _plazas = [];
	private readonly RandomNumberGenerator _azar = new();
	private readonly Node3D[] _tramosDeManga = new Node3D[4];
	private Node3D _manga;
	private float _tiempo;

	public override void _Ready()
	{
		_azar.Randomize();

		Node aeropuerto = GetParent();
		Node3D centro = Buscar(aeropuerto, "Cruce_0_centro");

		if (centro == null)
		{
			GD.PushWarning("VidaDelAeropuerto tiene que ser hijo de la escena del aeropuerto.");
			SetProcess(false);
			return;
		}

		GlobalPosition = centro.GlobalPosition + new Vector3(0, 0, 5);

		for (int i = 1; i <= 16; i++)
		{
			Node3D plaza = Buscar(aeropuerto, $"Plaza_{i:00}");

			if (plaza != null)
			{
				_plazas.Add(EnElPlano(plaza.GlobalPosition));
			}
		}

		_manga = Buscar(aeropuerto, "Manga_de_viento");

		for (int i = 0; i < 4; i++)
		{
			_tramosDeManga[i] = Buscar(aeropuerto, $"Manga_{i + 1}");
		}

		for (int i = 0; i < Nodos.Length; i++)
		{
			_vecinos[i] = [];
		}

		foreach ((int a, int b) in Calles)
		{
			_vecinos[a].Add(b);
			_vecinos[b].Add(a);
		}

		Estacionar(CamionDeBomberos, new Vector2(391.5f, -58));
		Estacionar(CamionDeBomberos, new Vector2(400.5f, -58));

		Agregar(CamionDeBomberos, 27, 18, [19], false);
		Agregar(Cisterna, 26, 16, [17], true);
		Agregar(Tractor, 13, 22, [22], true);
		Agregar(Furgon, 3, 4, [31, 21, 23], true);
		Agregar(Jeep, 22, 11, [23], true);
		Agregar(Jeep, 7, 12, [23, 0], true);
		Agregar(Jeep, 1, 2, [0, 31], false);
		Agregar(Camioneta, 24, 15, [], false);
	}

	public override void _Process(double delta)
	{
		float segundos = Mathf.Min((float)delta, 0.1f);
		_tiempo += segundos;

		MoverManga();

		foreach (Vehiculo vehiculo in _vehiculos)
		{
			Mover(vehiculo, segundos);
		}
	}

	private static Node3D Buscar(Node desde, string nombre)
	{
		return desde.FindChild(nombre, true, false) as Node3D;
	}

	private Vector2 EnElPlano(Vector3 global)
	{
		return new Vector2(global.X - GlobalPosition.X, global.Z - GlobalPosition.Z);
	}

	// ---------- Manga de viento ----------

	private void MoverManga()
	{
		if (_manga == null)
		{
			return;
		}

		float fuerza = 0.6f + 0.25f * Mathf.Sin(_tiempo * 0.31f) + 0.15f * Mathf.Sin(_tiempo * 0.83f + 1);
		float giro = 180 + 9 * Mathf.Sin(_tiempo * 0.23f) + 5 * Mathf.Sin(_tiempo * 0.71f);
		_manga.RotationDegrees = new Vector3(0, giro, 0);

		for (int i = 0; i < 4; i++)
		{
			if (_tramosDeManga[i] == null)
			{
				continue;
			}

			float caida = Mathf.Lerp(-17, -2.5f, fuerza);
			float onda = Mathf.Sin(_tiempo * 6.5f - i * 1.2f) * (1.5f + i * 1.3f);
			float costado = Mathf.Sin(_tiempo * 4.3f - i * 1.0f) * (1.5f + i * 1.6f);
			_tramosDeManga[i].RotationDegrees = new Vector3(0, costado, caida + onda);
		}
	}

	// ---------- Vehículos ----------

	private void Estacionar(PackedScene escena, Vector2 lugar)
	{
		if (escena == null)
		{
			return;
		}

		var cuerpo = escena.Instantiate<Node3D>();
		AddChild(cuerpo);
		cuerpo.Position = new Vector3(lugar.X, 0.03f, lugar.Y);
		cuerpo.RotationDegrees = new Vector3(0, 180, 0);
	}

	private void Agregar(PackedScene escena, int desde, int hasta, int[] bases, bool visitaAviones)
	{
		if (escena == null)
		{
			return;
		}

		var cuerpo = escena.Instantiate<Node3D>();
		AddChild(cuerpo);

		var vehiculo = new Vehiculo
		{
			Cuerpo = cuerpo,
			Remolque = Buscar(cuerpo, "Remolque"),
			Pasajero = Buscar(cuerpo, "Pasajero"),
			Bases = bases,
			VisitaAviones = visitaAviones,
			TocaAvion = visitaAviones,
			Nodo = hasta,
			Anterior = desde,
		};

		float adelante = 0;
		float atras = 0;

		foreach (Node nodo in cuerpo.FindChildren("Rueda_*", "", true, false))
		{
			var rueda = (Node3D)nodo;
			vehiculo.Ruedas.Add((rueda, Mathf.Max(0.2f, rueda.Position.Y)));

			if (rueda.GetParent() != vehiculo.Remolque)
			{
				adelante = Mathf.Min(adelante, rueda.Position.Z);
				atras = Mathf.Max(atras, rueda.Position.Z);
			}
		}

		vehiculo.DistanciaEntreEjes = Mathf.Max(1.5f, atras - adelante);
		List<Vector2> inicio = PorLaDerecha([Nodos[desde], Nodos[hasta]]);
		FrenarAntesDeLaEsquina(inicio);
		PonerCamino(vehiculo, inicio);
		vehiculo.Avance = vehiculo.Metros[^1] * _azar.RandfRange(0.2f, 0.6f);
		_vehiculos.Add(vehiculo);
		Ubicar(vehiculo, 0);
		vehiculo.RumboDelRemolque = vehiculo.Rumbo;
	}

	private void Mover(Vehiculo vehiculo, float segundos)
	{
		vehiculo.SinMirar = Mathf.Max(0, vehiculo.SinMirar - segundos);

		if (vehiculo.Espera > 0)
		{
			vehiculo.Espera -= segundos;

			// Si el avión se va, el vehículo le deja lugar.
			if (vehiculo.Avion != null && !EstaEstacionado(vehiculo.Avion))
			{
				vehiculo.Espera = 0;
			}

			if (vehiculo.Espera > 0)
			{
				return;
			}

			if (vehiculo.Avion != null && vehiculo.Pasajero != null)
			{
				vehiculo.Pasajero.Visible = !vehiculo.Pasajero.Visible;
			}

			vehiculo.Avion = null;
		}

		float final = vehiculo.Metros[^1];

		if (vehiculo.Avance >= final - 0.05f)
		{
			ElegirDestino(vehiculo);
			final = vehiculo.Metros[^1];
		}

		bool enPlataforma = vehiculo.Avance >= vehiculo.EntradaAPlataforma && vehiculo.Avance <= vehiculo.SalidaDePlataforma && vehiculo.EntradaAPlataforma >= 0;
		float deseada = enPlataforma ? VelocidadEnPlataforma : VelocidadEnRecta;

		float curva = Mathf.Abs(Mathf.AngleDifference(RumboEn(vehiculo, vehiculo.Avance), RumboEn(vehiculo, vehiculo.Avance + 7)));
		deseada = Mathf.Lerp(deseada, VelocidadEnCurva, Mathf.Clamp(curva / 0.7f, 0, 1));
		deseada = Mathf.Min(deseada, FrenarPara(final - vehiculo.Avance));

		if (vehiculo.ParadaEnAvion >= 0)
		{
			deseada = Mathf.Min(deseada, FrenarPara(vehiculo.ParadaEnAvion - vehiculo.Avance));

			if (vehiculo.Avance >= vehiculo.ParadaEnAvion - 0.05f)
			{
				vehiculo.ParadaEnAvion = -1;
				vehiculo.Velocidad = 0;
				vehiculo.Espera = _azar.RandfRange(9, 18);
				return;
			}
		}

		// Antes de meterse en la plataforma espera a que no haya aviones rodando ahí.
		float hastaLaEntrada = vehiculo.EntradaAPlataforma - vehiculo.Avance;

		if (hastaLaEntrada > 0 && hastaLaEntrada < 25 && HayAvionesRodando())
		{
			deseada = Mathf.Min(deseada, FrenarPara(hastaLaEntrada - 1));
		}

		if (vehiculo.SinMirar <= 0)
		{
			float libre = MetrosLibres(vehiculo);
			deseada = Mathf.Min(deseada, Mathf.Max(0, libre * 0.7f));

			vehiculo.Trabado = libre < 0.5f && !vehiculo.DetrasDeOtro ? vehiculo.Trabado + segundos : 0;

			if (vehiculo.Trabado > 9)
			{
				vehiculo.Trabado = 0;
				vehiculo.SinMirar = 5;
			}
		}

		// Si viene un avión por la misma calle se corre al hormigón y espera que pase.
		bool apartarse = enPlataforma && EstaEnCalleDeAviones(vehiculo) && HayUnAvionCerca(vehiculo, 80);
		float corridoAntes = vehiculo.Corrido;
		vehiculo.Corrido = Mathf.MoveToward(vehiculo.Corrido, apartarse ? LugarParaElAvion : 0, 2.6f * segundos);

		if (apartarse)
		{
			deseada = vehiculo.Corrido < LugarParaElAvion ? VelocidadEnPlataforma : 0;
		}
		else if (vehiculo.Corrido > 0)
		{
			deseada = Mathf.Min(deseada, VelocidadEnPlataforma);
		}
		else if (enPlataforma && VieneUnAvion(vehiculo))
		{
			deseada = 0;
		}

		vehiculo.Velocidad = Mathf.MoveToward(vehiculo.Velocidad, deseada, (deseada < vehiculo.Velocidad ? 5f : 1.6f) * segundos);

		float paso = Mathf.Min(vehiculo.Velocidad * segundos, final - vehiculo.Avance);

		if (vehiculo.ParadaEnAvion >= 0)
		{
			paso = Mathf.Min(paso, vehiculo.ParadaEnAvion - vehiculo.Avance);
		}

		vehiculo.Avance += Mathf.Max(0, paso);
		Ubicar(vehiculo, paso, vehiculo.Corrido - corridoAntes);
	}

	private static float FrenarPara(float metros)
	{
		return metros <= 0.05f ? 0 : Mathf.Max(0.35f, Mathf.Sqrt(2 * 1.4f * metros));
	}

	private void Ubicar(Vehiculo vehiculo, float paso, float alCostado = 0)
	{
		// Los dos ejes van sobre el camino, así dobla como un vehículo de verdad.
		float medio = vehiculo.DistanciaEntreEjes / 2;
		Vector2 delante = PuntoEn(vehiculo, vehiculo.Avance + medio);
		Vector2 detras = PuntoEn(vehiculo, vehiculo.Avance - medio);
		Vector2 direccion = delante - detras;

		vehiculo.Lugar = (delante + detras) / 2;
		vehiculo.Rumbo = Mathf.Atan2(-direccion.X, -direccion.Y);

		if (vehiculo.Corrido > 0 || Mathf.Abs(vehiculo.Desvio) > 0.001f)
		{
			Vector2 derecha = Derecha(direccion.Normalized());
			vehiculo.Lugar += derecha * vehiculo.Corrido;

			float desvio = paso > 0.001f ? Mathf.Clamp(Mathf.Atan2(alCostado, paso), -0.7f, 0.7f) : 0;
			vehiculo.Desvio = Mathf.Lerp(vehiculo.Desvio, desvio, 0.08f);
			vehiculo.Rumbo -= vehiculo.Desvio;
		}

		vehiculo.Cuerpo.Position = new Vector3(vehiculo.Lugar.X, 0.02f, vehiculo.Lugar.Y);
		vehiculo.Cuerpo.Rotation = new Vector3(0, vehiculo.Rumbo, 0);

		if (vehiculo.Remolque != null)
		{
			float diferencia = Mathf.AngleDifference(vehiculo.RumboDelRemolque, vehiculo.Rumbo);
			vehiculo.RumboDelRemolque += paso / vehiculo.LargoDelRemolque * Mathf.Sin(diferencia);
			vehiculo.Remolque.Rotation = new Vector3(0, vehiculo.RumboDelRemolque - vehiculo.Rumbo, 0);
		}

		foreach ((Node3D rueda, float radio) in vehiculo.Ruedas)
		{
			rueda.RotateX(-paso / radio);
		}
	}

	// Metros libres hasta el vehículo de adelante.
	private float MetrosLibres(Vehiculo vehiculo)
	{
		float libres = 100;
		vehiculo.DetrasDeOtro = false;
		var frente = new Vector2(-Mathf.Sin(vehiculo.Rumbo), -Mathf.Cos(vehiculo.Rumbo));

		foreach (Vehiculo otro in _vehiculos)
		{
			if (otro == vehiculo)
			{
				continue;
			}

			Vector2 hacia = otro.Lugar - vehiculo.Lugar;
			float adelante = hacia.Dot(frente);
			float alCostado = Mathf.Abs(hacia.Cross(frente));
			float largos = (vehiculo.DistanciaEntreEjes + otro.DistanciaEntreEjes) / 2 + 5 + (otro.Remolque != null ? 4 : 0);

			if (adelante > 0 && adelante < 30 && alCostado < 2.2f)
			{
				libres = Mathf.Min(libres, Mathf.Max(0, adelante - largos));
				vehiculo.DetrasDeOtro |= Mathf.Abs(Mathf.AngleDifference(vehiculo.Rumbo, otro.Rumbo)) < 0.6f;
			}

			// En los cruces: si el otro ya está sobre mi camino y no viene de frente, lo dejo pasar.
			if (Mathf.Abs(Mathf.AngleDifference(vehiculo.Rumbo, otro.Rumbo)) < 2.6f)
			{
				for (float metros = 6; metros <= 16; metros += 2.5f)
				{
					if (PuntoEn(vehiculo, vehiculo.Avance + metros).DistanceTo(otro.Lugar) < 3)
					{
						libres = Mathf.Min(libres, Mathf.Max(0, metros - 6));
						break;
					}
				}
			}
		}

		return libres;
	}

	// ---------- Aviones ----------

	private static bool EstaEstacionado(UnidadVisual visual)
	{
		return IsInstanceValid(visual) && visual.Unidad != null && visual.Unidad.EstadoDeVuelo == EstadoDeVuelo.Estacionada;
	}

	private bool EstaRodando(UnidadVisual visual)
	{
		if (visual.Unidad == null || visual.Unidad.EstadoDeVuelo != EstadoDeVuelo.Rodando)
		{
			return false;
		}

		Vector2 lugar = EnElPlano(visual.GlobalPosition);

		return Mathf.Abs(lugar.X) < 262 && lugar.Y < -12 && lugar.Y > -228;
	}

	private bool HayAvionesRodando()
	{
		foreach (Node nodo in GetTree().GetNodesInGroup("unidades"))
		{
			if (nodo is UnidadVisual visual && EstaRodando(visual))
			{
				return true;
			}
		}

		return false;
	}

	private static bool EstaEnCalleDeAviones(Vehiculo vehiculo)
	{
		// Las tres calles de la plataforma: Z = -50, -126 y -202.
		float hastaLaCalle = Mathf.Abs(Mathf.PosMod(-vehiculo.Lugar.Y - 50 + 38, 76) - 38);
		float corrido = vehiculo.Corrido;

		return Mathf.Abs(vehiculo.Lugar.X) < 245 && hastaLaCalle < 4 + corrido && Mathf.Abs(Mathf.Sin(vehiculo.Rumbo)) > 0.6f;
	}

	private bool HayUnAvionCerca(Vehiculo vehiculo, float metros)
	{
		foreach (Node nodo in GetTree().GetNodesInGroup("unidades"))
		{
			if (nodo is UnidadVisual visual && EstaRodando(visual) && EnElPlano(visual.GlobalPosition).DistanceTo(vehiculo.Lugar) < metros)
			{
				return true;
			}
		}

		return false;
	}

	private bool VieneUnAvion(Vehiculo vehiculo)
	{
		foreach (Node nodo in GetTree().GetNodesInGroup("unidades"))
		{
			if (nodo is not UnidadVisual visual || !EstaRodando(visual))
			{
				continue;
			}

			Vector2 avion = EnElPlano(visual.GlobalPosition);
			float margen = visual.Unidad.TipoDeUnidad.Envergadura / 2 + 12;

			// Frena si lo tiene adelante; si ya lo tiene encima, sigue para salir del paso.
			if (avion.DistanceTo(vehiculo.Lugar) > margen
				&& (avion.DistanceTo(PuntoEn(vehiculo, vehiculo.Avance + 14)) < margen || avion.DistanceTo(PuntoEn(vehiculo, vehiculo.Avance + 26)) < margen))
			{
				return true;
			}
		}

		return false;
	}

	// ---------- Recorridos ----------

	private void ElegirDestino(Vehiculo vehiculo)
	{
		vehiculo.EntradaAPlataforma = -1;
		vehiculo.SalidaDePlataforma = -1;
		vehiculo.ParadaEnAvion = -1;

		if (vehiculo.TocaAvion)
		{
			vehiculo.TocaAvion = false;

			if (IrAUnAvion(vehiculo))
			{
				return;
			}
		}
		else
		{
			vehiculo.TocaAvion = vehiculo.VisitaAviones;
		}

		int[] opciones = vehiculo.Bases.Length > 0 && _azar.Randf() < 0.75f ? vehiculo.Bases : Paseo;
		int destino = opciones[_azar.RandiRange(0, opciones.Length - 1)];

		if (destino == vehiculo.Nodo)
		{
			destino = Paseo[_azar.RandiRange(0, Paseo.Length - 1)];
		}

		List<int> ruta = BuscarRuta(vehiculo.Anterior, vehiculo.Nodo, destino);

		if (ruta == null || ruta.Count < 2)
		{
			vehiculo.Espera = 1;
			return;
		}

		List<Vector2> puntos = PuntosDe(vehiculo.Anterior, ruta);

		List<Vector2> camino = PorLaDerecha(puntos);

		if (Vueltas.TryGetValue(destino, out float ancho) && ancho > 0)
		{
			DarLaVuelta(camino, puntos[^2], puntos[^1], ancho);
			vehiculo.Anterior = -1;
		}
		else
		{
			FrenarAntesDeLaEsquina(camino);
			vehiculo.Anterior = ruta[^2];
		}

		vehiculo.Nodo = destino;
		Continuar(vehiculo, camino);
		vehiculo.Espera = _azar.RandfRange(2, 9);
	}

	private bool IrAUnAvion(Vehiculo vehiculo)
	{
		var candidatos = new List<(UnidadVisual Avion, Vector2 Plaza)>();

		foreach (Node nodo in GetTree().GetNodesInGroup("unidades"))
		{
			if (nodo is not UnidadVisual visual || !EstaEstacionado(visual))
			{
				continue;
			}

			Vector2 lugar = EnElPlano(visual.GlobalPosition);

			foreach (Vector2 plaza in _plazas)
			{
				if (plaza.DistanceTo(lugar) < 6 && !_vehiculos.Exists(otro => otro.Avion == visual))
				{
					candidatos.Add((visual, plaza));
				}
			}
		}

		if (candidatos.Count == 0)
		{
			return false;
		}

		(UnidadVisual avion, Vector2 lugarDelAvion) = candidatos[_azar.RandiRange(0, candidatos.Count - 1)];
		bool primeraFila = lugarDelAvion.Y > -126;
		(int entradaEste, int entradaOeste) = primeraFila ? (27, 30) : (26, 29);
		(int salidaEste, int salidaOeste) = primeraFila ? (26, 29) : (25, 28);
		int entrada = lugarDelAvion.X > 0 ? entradaEste : entradaOeste;
		int salida = lugarDelAvion.X > 0 ? salidaEste : salidaOeste;

		List<int> ruta = BuscarRuta(vehiculo.Anterior, vehiculo.Nodo, entrada);

		if (ruta == null || ruta.Count < 2 || EsCalleDeAviones(ruta[^2], entrada))
		{
			return false;
		}

		List<Vector2> puntos = PuntosDe(vehiculo.Anterior, ruta);

		// Entra por delante del avión, para al costado de la nariz y sale por el hueco entre dos plazas.
		float frente = Nodos[entrada].Y;
		float fondo = Nodos[salida].Y;
		int enLaEntrada = puntos.Count - 1;
		var parada = new Vector2(lugarDelAvion.X + 9, lugarDelAvion.Y + 13);
		puntos.Add(new Vector2(parada.X, frente));
		puntos.Add(parada);
		puntos.Add(new Vector2(lugarDelAvion.X + 9, lugarDelAvion.Y + 8));
		puntos.Add(new Vector2(lugarDelAvion.X + 23, lugarDelAvion.Y - 12));
		puntos.Add(new Vector2(lugarDelAvion.X + 23, fondo));
		puntos.Add(Nodos[salida]);

		// Al salir sigue por el borde de la plataforma, sin volver hacia atrás.
		int[] despues = salida switch { 26 => [16, 25], 25 => [15], 29 => [14], _ => [13] };

		foreach (int nodo in despues)
		{
			puntos.Add(Nodos[nodo]);
		}

		List<Vector2> camino = PorLaDerecha(puntos);
		Vector2 entradaReal = camino[enLaEntrada];
		Vector2 paradaReal = camino[enLaEntrada + 2];
		Vector2 salidaReal = camino[^(despues.Length + 1)];
		FrenarAntesDeLaEsquina(camino);

		Continuar(vehiculo, camino);
		vehiculo.EntradaAPlataforma = MetroMasCercano(vehiculo, entradaReal) - 3;
		vehiculo.ParadaEnAvion = MetroMasCercano(vehiculo, paradaReal);
		vehiculo.SalidaDePlataforma = MetroMasCercano(vehiculo, salidaReal) + 6;
		vehiculo.Avion = avion;
		vehiculo.Anterior = despues.Length > 1 ? despues[^2] : salida;
		vehiculo.Nodo = despues[^1];

		return true;
	}

	// Dijkstra sobre las calles, sin volver por donde vino: ningún vehículo pega la vuelta en el lugar.
	private List<int> BuscarRuta(int anterior, int desde, int hasta)
	{
		var costos = new Dictionary<(int, int), float> { [(anterior, desde)] = 0 };
		var previos = new Dictionary<(int, int), (int, int)>();
		var cola = new PriorityQueue<(int Previo, int Actual), float>();
		cola.Enqueue((anterior, desde), 0);

		while (cola.TryDequeue(out (int Previo, int Actual) paso, out float costo))
		{
			if (costo > costos[paso])
			{
				continue;
			}

			if (paso.Actual == hasta && paso != (anterior, desde))
			{
				var ruta = new List<int> { paso.Actual };

				while (previos.TryGetValue(paso, out (int, int) previo))
				{
					paso = previo;
					ruta.Add(paso.Actual);
				}

				ruta.Reverse();
				return ruta;
			}

			foreach (int vecino in _vecinos[paso.Actual])
			{
				if (vecino == paso.Previo || (Vueltas.ContainsKey(vecino) && vecino != hasta))
				{
					continue;
				}

				// Las calles de los aviones se usan solo si no hay otra.
				float peso = EsCalleDeAviones(paso.Actual, vecino) ? 6 : 1;
				float nuevo = costo + Nodos[paso.Actual].DistanceTo(Nodos[vecino]) * peso;
				(int, int) clave = (paso.Actual, vecino);

				if (!costos.TryGetValue(clave, out float conocido) || nuevo < conocido)
				{
					costos[clave] = nuevo;
					previos[clave] = paso;
					cola.Enqueue(clave, nuevo);
				}
			}
		}

		return null;
	}

	private static bool EsCalleDeAviones(int a, int b)
	{
		return a >= 25 && a <= 30 && b >= 25 && b <= 30 && Mathf.IsEqualApprox(Nodos[a].Y, Nodos[b].Y);
	}

	private static Vector2 Derecha(Vector2 direccion)
	{
		return new Vector2(-direccion.Y, direccion.X);
	}

	private static List<Vector2> PorLaDerecha(List<Vector2> puntos)
	{
		var resultado = new List<Vector2>();

		for (int i = 0; i < puntos.Count; i++)
		{
			Vector2 antes = i > 0 ? (puntos[i] - puntos[i - 1]).Normalized() : (puntos[1] - puntos[0]).Normalized();
			Vector2 despues = i < puntos.Count - 1 ? (puntos[i + 1] - puntos[i]).Normalized() : antes;
			Vector2 normal = (Derecha(antes) + Derecha(despues)).Normalized();
			float estirar = Mathf.Max(0.5f, normal.Dot(Derecha(antes)));

			resultado.Add(puntos[i] + normal * (Carril / estirar));
		}

		return resultado;
	}

	private static void DarLaVuelta(List<Vector2> camino, Vector2 desde, Vector2 final, float ancho)
	{
		Vector2 adelante = (final - desde).Normalized();
		Vector2 derecha = Derecha(adelante);

		camino.Add(final + adelante * 4 + derecha * ancho);
		camino.Add(final + adelante * 12 + derecha * ancho);
		camino.Add(final + adelante * 12 - derecha * ancho);
		camino.Add(final + adelante * 4 - derecha * ancho);
		camino.Add(final - derecha * Carril);
		camino.Add(final - adelante * 12 - derecha * Carril);
	}

	// Si venía por una calle, la incluye: así la curva de la esquina sale entera.
	private static List<Vector2> PuntosDe(int anterior, List<int> ruta)
	{
		var puntos = new List<Vector2>();

		if (anterior >= 0)
		{
			puntos.Add(Nodos[anterior]);
		}

		foreach (int nodo in ruta)
		{
			puntos.Add(Nodos[nodo]);
		}

		return puntos;
	}

	private static void FrenarAntesDeLaEsquina(List<Vector2> camino)
	{
		Vector2 tramo = camino[^1] - camino[^2];
		camino[^1] -= tramo.Normalized() * Mathf.Min(10, tramo.Length() * 0.6f);
	}

	private static List<Vector2> Redondear(List<Vector2> puntos)
	{
		var resultado = new List<Vector2> { puntos[0] };

		for (int i = 1; i < puntos.Count - 1; i++)
		{
			Vector2 entrada = puntos[i - 1] - puntos[i];
			Vector2 salida = puntos[i + 1] - puntos[i];
			float amplitud = RadioDeCurva;

			foreach ((int nodo, float ancho) in EsquinasAmplias)
			{
				if (Nodos[nodo].DistanceTo(puntos[i]) < 3)
				{
					// El carril de adentro dobla más cerrado que el de afuera.
					amplitud = ancho + (entrada.Cross(salida) < 0 ? -Carril : Carril);
				}
			}

			float radio = Mathf.Min(amplitud, Mathf.Min(entrada.Length(), salida.Length()) / 2);
			Vector2 a = puntos[i] + entrada.Normalized() * radio;
			Vector2 b = puntos[i] + salida.Normalized() * radio;

			for (int k = 0; k <= 10; k++)
			{
				float t = k / 10f;

				if (amplitud != RadioDeCurva)
				{
					Vector2 centro = a + b - puntos[i];
					float angulo = t * Mathf.Pi / 2;
					resultado.Add(centro + (a - centro) * Mathf.Cos(angulo) + (b - centro) * Mathf.Sin(angulo));
					continue;
				}

				resultado.Add(a.Lerp(puntos[i], t).Lerp(puntos[i].Lerp(b, t), t));
			}
		}

		resultado.Add(puntos[^1]);
		return resultado;
	}

	// Une el camino nuevo con los últimos metros del anterior, para que no haya saltos.
	private void Continuar(Vehiculo vehiculo, List<Vector2> nuevo)
	{
		var camino = new List<Vector2>();
		float final = vehiculo.Metros[^1];
		Vector2 lugar = PuntoEn(vehiculo, final);

		for (float metro = final - 14; metro < final - 0.5f; metro += 1)
		{
			camino.Add(PuntoEn(vehiculo, metro));
		}

		camino.Add(lugar);
		int recorridos = camino.Count;

		PonerCamino(vehiculo, Redondear(nuevo));
		float desde = MetroMasCercano(vehiculo, lugar);

		for (int i = 0; i < vehiculo.Camino.Count; i++)
		{
			if (vehiculo.Metros[i] > desde + 0.3f)
			{
				camino.Add(vehiculo.Camino[i]);
			}
		}

		PonerCamino(vehiculo, camino);
		vehiculo.Avance = vehiculo.Metros[recorridos - 1];
	}

	private static void PonerCamino(Vehiculo vehiculo, List<Vector2> camino)
	{
		vehiculo.Camino = camino;
		vehiculo.Metros = [0];

		for (int i = 1; i < camino.Count; i++)
		{
			vehiculo.Metros.Add(vehiculo.Metros[^1] + camino[i].DistanceTo(camino[i - 1]));
		}

		vehiculo.Avance = 0;
	}

	private static Vector2 PuntoEn(Vehiculo vehiculo, float metro)
	{
		List<float> metros = vehiculo.Metros;
		List<Vector2> camino = vehiculo.Camino;

		if (metro <= 0)
		{
			return camino[0] + (camino[0] - camino[1]).Normalized() * -metro;
		}

		if (metro >= metros[^1])
		{
			int ultimo = camino.Count - 1;

			while (ultimo > 1 && camino[ultimo].DistanceTo(camino[ultimo - 1]) < 0.01f)
			{
				ultimo--;
			}

			return camino[ultimo] + (camino[ultimo] - camino[ultimo - 1]).Normalized() * (metro - metros[^1]);
		}

		int i = metros.BinarySearch(metro);
		i = Math.Clamp(i < 0 ? ~i : i, 1, metros.Count - 1);
		float largo = metros[i] - metros[i - 1];

		return largo < 0.0001f ? camino[i] : camino[i - 1].Lerp(camino[i], (metro - metros[i - 1]) / largo);
	}

	private static float RumboEn(Vehiculo vehiculo, float metro)
	{
		Vector2 direccion = PuntoEn(vehiculo, metro + 1) - PuntoEn(vehiculo, metro - 1);

		return Mathf.Atan2(-direccion.X, -direccion.Y);
	}

	private static float MetroMasCercano(Vehiculo vehiculo, Vector2 punto)
	{
		float mejor = 0;
		float menorDistancia = float.MaxValue;

		for (float metro = vehiculo.Avance; metro <= vehiculo.Metros[^1]; metro += 0.25f)
		{
			float distancia = PuntoEn(vehiculo, metro).DistanceTo(punto);

			if (distancia < menorDistancia)
			{
				menorDistancia = distancia;
				mejor = metro;
			}
		}

		return mejor;
	}
}
