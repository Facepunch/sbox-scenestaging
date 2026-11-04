using Sandbox;

public enum AnimationChoice
{
	Wave,
	Examine,
	Fidget
}

public sealed class AnimationSelectorExample : Component
{
	[Property] public SkinnedModelRenderer Renderer { get; set; }
	[Property] public AnimationChoice Selected { get; set; }

	bool _playRequested;

	public void Play() => _playRequested = true;

	protected override void OnUpdate()
	{
		if ( _playRequested )
			Renderer.Animation.Parameters.Set( "animation", Selected.ToString() );

		Renderer.Animation.Parameters.Set( "press", _playRequested );
		_playRequested = false;
	}
}
