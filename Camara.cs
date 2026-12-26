using Godot;
using System;

public partial class Camara : Camera3D
{
	private const float PasoDeZoom = 10f;
	private const float Sensibilidad = 0.003f;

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

		if (evento is InputEventMouseMotion movimiento && movimiento.ButtonMask.HasFlag(MouseButtonMask.Middle))
		{
			Vector2 arrastre = movimiento.Relative * Sensibilidad * Position.Y;
			Position -= new Vector3(arrastre.X, 0, arrastre.Y);
		}
    }
}
