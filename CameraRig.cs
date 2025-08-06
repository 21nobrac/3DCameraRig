using Godot;
using System;
using System.Linq;

public partial class CameraRig : Node3D
{
	public float CamSpeed = 1f;
	public float CamScrollSpeed = 1f;
	public float CamMaxHeight = 10f;
	public float CamMinHeight = 1f;
	public float CamLookSens = 1f;
	public Camera3D camera;
	Vector2 mouseMovement = Vector2.Zero;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		camera = (Camera3D)FindChildren("*", "Camera3D").First();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Position += GetMovementVector() * (float)delta;
		float clampedHeight = Mathf.Clamp(Position.Y, CamMinHeight, CamMaxHeight);
		Position = new Vector3(Position.X, clampedHeight, Position.Z);

		if (Input.IsActionPressed("cam_free_look"))
		{
			Input.MouseMode = Input.MouseModeEnum.Captured;
			camera.RotateX(mouseMovement.X * CamLookSens);
			RotateZ(mouseMovement.Y * CamLookSens);
			GD.Print("In Freelook. MouseMovement: " + mouseMovement);
		}
		else
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}

		GD.Print("Position: " + Position + " Rotation: " + Rotation + " Camera Rotation: " + camera.Rotation);
	}

	public override void _Input(InputEvent @event)
    {
		if (@event is not InputEventMouseMotion motion) return;
		mouseMovement = motion.Relative;
    }

	Vector3 GetMovementVector()
	{
		Vector3 horizontalVelocity = Vector3.Zero;
		if (Input.IsActionPressed("cam_forward"))
		{
			horizontalVelocity.X++;
			// GD.Print("Moving Forward");
		}
		if (Input.IsActionPressed("cam_backward"))
		{
			horizontalVelocity.X--;
			// GD.Print("Moving Backward");
		}
		if (Input.IsActionPressed("cam_right"))
		{
			horizontalVelocity.Z++;
			// GD.Print("Moving Right");
		}
		if (Input.IsActionPressed("cam_left"))
		{
			horizontalVelocity.Z--;
			// GD.Print("Moving Left");
		}

		Vector3 verticalVelocity = Vector3.Zero;
		if (Input.IsActionJustReleased("cam_up"))
		{
			verticalVelocity.Y++;
			// GD.Print("Moving Up");
		}
		if (Input.IsActionJustReleased("cam_down"))
		{
			verticalVelocity.Y--;
			// GD.Print("Moving Down");
		}

		Vector3 velocity = (horizontalVelocity.Normalized() * CamSpeed) + (verticalVelocity.Normalized() * CamScrollSpeed);

		return velocity;
	}
}