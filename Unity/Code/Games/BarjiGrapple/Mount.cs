namespace Unity.BarjiGrapple;

public sealed class Mount : GameMount
{
	public override string Ident => "barjigrapple";
	public override string Title => "Grapple!";
	public override long? SteamAppId => 1428870;
	protected override string DataFolder => "Grapple_Data";

	internal static Mount Current => Sandbox.Mounting.Directory.Get( "barjigrapple" ) as Mount;

	internal override bool IsMap( string scene ) => true;
}