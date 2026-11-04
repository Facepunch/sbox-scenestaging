using Sandbox;

public sealed class LocomotionBlendExample : Component
{
	[Property] public SkinnedModelRenderer Renderer { get; set; }
	[Property, Range( 0, 1 )] public float Speed { get; set; }

	protected override void OnUpdate()
	{
		Renderer.Animation.Parameters.Set( "speed", Speed );
	}
}
