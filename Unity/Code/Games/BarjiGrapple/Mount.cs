namespace Unity.BarjiGrapple;

public sealed class Mount : GameMount
{
	public override string Ident => "barjigrapple";
	public override string Title => "Grapple!";
	public override long? SteamAppId => 1428870;
	protected override string DataFolder => "Grapple_Data";

	internal static Mount Current => Sandbox.Mounting.Directory.Get( "barjigrapple" ) as Mount;

//// maps
	internal override bool IsMap( string scene ) => true;

//variables
	protected override void Shutdown()
	{
		sounds = null;
		base.Shutdown();
	}

	//// sounds
	
	ILookup<string, ResourceLoader> sounds;

	internal string SoundPath( string name )
	{
		sounds ??= GetAll( ResourceType.Sound ).ToLookup( r => SoundGroup( r.Name ) );
		var options = sounds[SoundGroup( name )];
		if ( options.Count() == 0 ) return null;
		return options.ElementAt( Game.Random.Int( options.Count() - 1 ) ).Path;

		static string SoundGroup( string value ) => value.AsSpan().TrimEnd( " _0123456789" ).ToString();
	}

//// material
		internal override Material CreateMaterial( string path, MaterialData data ) => ShaderName( data.Shader ) switch
	{
		//// "LKBC/lkbc_default" => BarjiGrappleMaterial.Create( this, path, data ),
		"Water" => BarjiGrappleMaterial.CreateWater( this, path, data ),
		_ => base.CreateMaterial( path, data )
	};
}