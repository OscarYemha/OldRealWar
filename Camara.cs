using Godot;
using System;

public partial class Camara : Camera3D
{
	private const float PasoDeZoom = 10f;

    public override void _UnhandledInput(InputEvent evento)
    {
        if (evento is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp })
        {
            TranslateObjectLocal(new Vector3(0, 0, -PasoDeZoom));
        }

		if (evento is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown })
        {
            TranslateObjectLocal(new Vector3(0, 0, PasoDeZoom));
        }
    }
}
