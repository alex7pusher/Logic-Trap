namespace Modules.Ads
{
	public record AdRevenueInfo (
		double Revenue,
		string Currency,
		string AdFormat,
		string NetworkName,
		string NetworkPlacement,
		string Placement,
		string CreativeIdentifier,
		string AdUnitId
	);
}
