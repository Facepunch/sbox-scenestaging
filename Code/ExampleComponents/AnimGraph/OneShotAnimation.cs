using Sandbox;

public sealed class OneShotAnimation : Component
{
	[Property] public SkinnedModelRenderer Renderer { get; set; }

	bool _playRequested;

	public void Play() => _playRequested = true;

	protected override void OnUpdate()
	{
		Renderer.Animation.Parameters.Set( "press", _playRequested );
		_playRequested = false;
	}
}
