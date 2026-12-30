using Godot;

public partial class HumoDeRuedas : CpuParticles3D
	{
		public HumoDeRuedas()
		{
			Emitting = false;
			OneShot = true;             // una sola nube por toque
			Amount = 70;                // cuantas bocanadas
			Lifetime = 2.4;             // segundos hasta borrarse
			Explosiveness = 0.75f;      // casi todas salen juntas
			LocalCoords = false;        // el humo queda atras, no viaja con el avion

			EmissionShape = EmissionShapeEnum.Box;
			EmissionBoxExtents = new Vector3(1.8f, 0.1f, 0.8f);

			Direction = new Vector3(0, 0.6f, 1);    // hacia arriba y hacia atras
			Spread = 50;
			InitialVelocityMin = 1;
			InitialVelocityMax = 5;
			Gravity = new Vector3(0, 0.7f, 0);      // positiva: el humo sube
			DampingMin = 1;
			DampingMax = 2;

			ScaleAmountMin = 2.2f;
			ScaleAmountMax = 4.6f;
			ScaleAmountCurve = Crecimiento();
			ColorRamp = Desvanecimiento();
			Mesh = Bocanada();
		}

		public void Largar()
		{
			Restart();
			Emitting = true;
		}

		private static Curve Crecimiento()
		{
			var curva = new Curve();
			curva.AddPoint(new Vector2(0, 0.35f));
			curva.AddPoint(new Vector2(1, 1));
			return curva;
		}

		private static Gradient Desvanecimiento()
		{
			return new Gradient
			{
				Offsets = new[] { 0f, 0.25f, 1f },
				Colors = new[]
				{
					new Color(0.92f, 0.92f, 0.92f, 0.62f),
					new Color(0.88f, 0.88f, 0.88f, 0.42f),
					new Color(0.85f, 0.85f, 0.85f, 0f),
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
					Offsets = new[] { 0f, 1f },
					Colors = new[] { new Color(1, 1, 1, 1), new Color(1, 1, 1, 0) },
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
