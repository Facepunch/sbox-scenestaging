using System;
using Sandbox;
using Sandbox.Animation;

public sealed class NpcActionPlayer : Component
{
	[Property] public SkinnedModelRenderer Renderer { get; set; }
	[Property] public Graph ActionGraph { get; set; }
	[Property] public bool ReturnToIdleOnCompletion { get; set; } = true;

	public Graph PlayingGraph { get; private set; }
	public bool Connected => Renderer.Animation.ExternalGraphs.IsConnected( "action" );

	bool _playRequested;
	bool _blendingOut;

	public bool TryGetPlaybackInfo( out GraphExternalSlots.PlaybackInfo playback )
		=> Renderer.Animation.ExternalGraphs.TryGetPlaybackInfo( "action", out playback );

	public void Play()
	{
		if ( ActionGraph is not { IsValid: true, IsError: false } )
			throw new InvalidOperationException( "Assign a loaded action graph before playing." );

		Stop();
		_playRequested = true;
	}

	public void Stop()
	{
		_playRequested = false;
		_blendingOut = true;
		Renderer.Animation.Parameters.Set( "play_action", false );
	}

	protected override void OnUpdate()
	{
		if ( TryGetPlaybackInfo( out var playback ) )
		{
			if ( playback.IsActive || !_blendingOut )
			{
				if ( !_blendingOut && ReturnToIdleOnCompletion && playback.NormalizedTime >= 1 )
					Stop();
				return;
			}

			Renderer.Animation.ExternalGraphs.Disconnect( "action" );
		}

		if ( !_playRequested )
			return;

		Renderer.Animation.ExternalGraphs.Connect( "action", ActionGraph );
		PlayingGraph = ActionGraph;
		Renderer.Animation.Parameters.Set( "play_action", true );
		_playRequested = false;
		_blendingOut = false;
	}

	protected override void OnDisabled()
	{
		_playRequested = false;
		if ( !Renderer.IsValid() )
			return;

		if ( Renderer.Animation.IsValid )
			Renderer.Animation.Parameters.Set( "play_action", false );
		if ( Connected )
			Renderer.Animation.ExternalGraphs.Disconnect( "action" );
	}
}
