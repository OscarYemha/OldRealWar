using System.Collections.Generic;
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

		var columnas = new List<float>();
		foreach (Node nodo in FindChildren("Cruce_0_*"))
		{
			columnas.Add(PosicionEnElMapa((Node3D)nodo).X);
		}

		var lineas = new List<float>();
		foreach(Node nodo in FindChildren("Cruce_*_oeste"))
		{
			lineas.Add(PosicionEnElMapa((Node3D)nodo).Y);
		}

		float calleDeRodaje = PosicionEnElMapa((Node3D)FindChild("Cruce_0_centro")).Y;

		var calles = new CallesDeRodaje(columnas, lineas, calleDeRodaje);

        _aeropuerto = new Aeropuerto(PosicionEnElMapa(this), pista, calles);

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

		for (int i = 1; i <= 6; i++)
		{
			var entrada = (Node3D)FindChild($"Entrada_{i}");
			var rodaje = (Node3D)FindChild($"Rodaje_{i}");

			_aeropuerto.AgregarSalida(PosicionEnElMapa(entrada), PosicionEnElMapa(rodaje));
		}

		for (int i = 1; i <= 2; i++)
		{
			var enPista = (Node3D)FindChild($"Salida_rapida_{i}");
			var enRodaje = (Node3D)FindChild($"Salida_rapida_{i}_fin");

			_aeropuerto.AgregarSalida(PosicionEnElMapa(enPista), PosicionEnElMapa(enRodaje), true);
		}

		_radarRotatorio = (Node3D)FindChild("Radar");

		Callable.From(RecibirEstacionadas).CallDeferred();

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

	private void RecibirEstacionadas()
	{
		foreach (Node nodo in GetTree().GetNodesInGroup("unidades"))
		{
			if (nodo is UnidadVisual visual && visual.Unidad.EstadoDeVuelo == EstadoDeVuelo.Estacionada)
			{
				_aeropuerto.Recibir(visual.Unidad);
			}
		}
	}
}
