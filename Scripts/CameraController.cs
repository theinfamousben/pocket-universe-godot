using Godot;

namespace PocketUniverse.Scripts;

public partial class CameraController : Camera2D
{
	private const float DragDeadzone = 8.0f;

	public static bool WasDragging { get; private set; }

	private bool _isPanning;
	private int _touchIndex = -1;
	private Vector2 _panStartPosition;
	private Vector2 _lastPanPosition;

	public override void _Ready()
	{
		WasDragging = false;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } mouseButton)
		{
			if (mouseButton.Pressed)
			{
				BeginPan(mouseButton.Position);
			}
			else if (_isPanning && _touchIndex == -1)
			{
				EndPan();
			}

			return;
		}

		if (@event is InputEventScreenTouch screenTouch)
		{
			if (screenTouch.Pressed)
			{
				if (!_isPanning) BeginPan(screenTouch.Position, screenTouch.Index);
			}
			else if (_isPanning && _touchIndex == screenTouch.Index)
			{
				EndPan();
			}

			return;
		}

		if (@event is InputEventMouseMotion mouseMotion && _isPanning && _touchIndex == -1)
			UpdatePan(mouseMotion.Position);

		if (@event is InputEventScreenDrag screenDrag && _isPanning && _touchIndex == screenDrag.Index)
			UpdatePan(screenDrag.Position);
	}

	private void BeginPan(Vector2 position, int touchIndex = -1)
	{
		if (_isPanning) return;

		_isPanning = true;
		_touchIndex = touchIndex;
		_panStartPosition = position;
		_lastPanPosition = position;
		WasDragging = false;
	}

	private void EndPan()
	{
		_isPanning = false;
		_touchIndex = -1;
	}

	private void UpdatePan(Vector2 position)
	{
		var delta = position - _lastPanPosition;
		if (!WasDragging)
		{
			delta = position - _panStartPosition;
			if (delta.Length() < DragDeadzone) return;
			WasDragging = true;
		}

		Position -= delta / Zoom;
		_lastPanPosition = position;
		GetViewport().SetInputAsHandled();
	}
}