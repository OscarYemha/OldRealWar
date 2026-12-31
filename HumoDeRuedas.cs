using Godot;

// La nubecita que largan las ruedas al tocar la pista.
// Se usa asi: se crea una sola vez, se agrega como hijo, y se llama a Largar() en el momento del toque.
public partial class HumoDeRuedas : CpuParticles3D
{
	public HumoDeRuedas()
	{
		Emitting = false;
		OneShot = true;             // una sola nube por toque
		Amount = 130;               // cuantas bocanadas
		Lifetime = 2.8;             // segundos hasta borrarse
		LifetimeRandomness = 0.35;  // unas duran menos que otras
		Explosiveness = 0.88f;      // casi todas salen juntas
		LocalCoords = false;        // el humo queda atras, no viaja con el avion

		EmissionShape = EmissionShapeEnum.Points;
		EmissionPoints = PuntosDeLasRuedas();

		Direction = new Vector3(0, 0.5f, 1);    // hacia arriba y hacia atras
		Spread = 38;
		InitialVelocityMin = 2;
		InitialVelocityMax = 9;
		Gravity = new Vector3(0, 0.55f, 0);     // positiva: el humo sube
		DampingMin = 2.5f;                      // el aire lo frena
		DampingMax = 4.5f;
		AngleMin = -180;
		AngleMax = 180;
		AngularVelocityMin = -25;
		AngularVelocityMax = 25;

		ScaleAmountMin = 2.6f;
		ScaleAmountMax = 6.2f;
		ScaleAmountCurve = Crecimiento();
		ColorRamp = Desvanecimiento();
		Mesh = Bocanada();
	}

	// mitad de los puntos en la rueda derecha y mitad en la izquierda
	private static Vector3[] PuntosDeLasRuedas()
	{
		var azar = new RandomNumberGenerator { Seed = 3 };
		var puntos = new Vector3[40];

		for (int i = 0; i < puntos.Length; i++)
		{
			float rueda = i % 2 == 0 ? 1.9f : -1.9f;
			puntos[i] = new Vector3(
				rueda + azar.RandfRange(-0.45f, 0.45f),
				azar.RandfRange(-0.1f, 0.2f),
				azar.RandfRange(-0.8f, 0.8f));
		}

		return puntos;
	}

	public void Largar()
	{
		Restart();
		Emitting = true;
	}

	private static Curve Crecimiento()
	{
		var curva = new Curve();
		curva.AddPoint(new Vector2(0, 0.22f));
		curva.AddPoint(new Vector2(0.25f, 0.65f));
		curva.AddPoint(new Vector2(1, 1));
		return curva;
	}

	private static Gradient Desvanecimiento()
	{
		return new Gradient
		{
			Offsets = new[] { 0f, 0.08f, 0.35f, 1f },
			Colors = new[]
			{
				new Color(0.80f, 0.80f, 0.82f, 0f),
				new Color(0.86f, 0.86f, 0.88f, 0.55f),
				new Color(0.90f, 0.90f, 0.91f, 0.30f),
				new Color(0.94f, 0.94f, 0.94f, 0f),
			},
		};
	}

	private static QuadMesh Bocanada()
	{
		// un circulo blanco, opaco en el centro y transparente en el borde
		var textura = new GradientTexture2D
		{
			Gradient = new Gradient
			{
				Offsets = new[] { 0f, 0.35f, 0.7f, 1f },
				Colors = new[]
				{
					new Color(1, 1, 1, 0.95f),
					new Color(1, 1, 1, 0.6f),
					new Color(1, 1, 1, 0.16f),
					new Color(1, 1, 1, 0),
				},
			},
			Fill = GradientTexture2D.FillEnum.Radial,
			FillFrom = new Vector2(0.5f, 0.5f),
			FillTo = new Vector2(0.5f, 0),
		};

		var material = new StandardMaterial3D
		{
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
			VertexColorUseAsAlbedo = true,
			BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,   // siempre de frente a la camara
			BillboardKeepScale = true,
			AlbedoTexture = textura,
		};

		return new QuadMesh { Size = Vector2.One, Material = material };
	}
}
