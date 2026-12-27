using Godot;
using OldRealWar.Nucleo;

public partial class ComandanteVisual : Node
{
    private const float RadioDeClic = 40f;
    private readonly Comandante _comandante = new();

    private UnidadVisual BuscarUnidad(Vector2 clic)
    {
        Camera3D camara = GetViewport().GetCamera3D();

        foreach (UnidadVisual visual in GetTree().GetNodesInGroup("unidades"))
        {
            Vector2 enPantalla = camara.UnprojectPosition(visual.GlobalPosition);
            if (enPantalla.DistanceTo(clic) <= RadioDeClic)
            {
                return visual;
            }
        }

        return null;
    }

    public override void _UnhandledInput(InputEvent evento)
	{
		if (evento is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } clic)
		{
			UnidadVisual visual = BuscarUnidad(clic.Position);

			if (visual != null)
			{
				_comandante.Seleccionar(visual.Unidad);
				return;
			}

			Camera3D camara = GetViewport().GetCamera3D();
			Vector3 origen = camara.ProjectRayOrigin(clic.Position);
			Vector3 direccion = camara.ProjectRayNormal(clic.Position);

			Plane suelo = new Plane(Vector3.Up, 0);
			Vector3? punto = suelo.IntersectsRay(origen, direccion);

			if (punto != null)
			{
				_comandante.OrdenarMover(new System.Numerics.Vector2(punto.Value.X, punto.Value.Z));
			}
		}

		if (evento is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right})
		{
			_comandante.Deseleccionar();
			return;
		}
		
	}

	public override void _Process(double delta)
	{
		UnidadVisual debajoDelMouse = BuscarUnidad(GetViewport().GetMousePosition());

		Input.CursorShape puntero = debajoDelMouse != null ? Input.CursorShape.PointingHand : Input.CursorShape.Arrow;
		Input.SetDefaultCursorShape(puntero);

		foreach (UnidadVisual visual in GetTree().GetNodesInGroup("unidades"))
		{
			visual.MostrarMarcaSeleccionado(_comandante.EstaSeleccionada(visual.Unidad));
		}
	}
}
