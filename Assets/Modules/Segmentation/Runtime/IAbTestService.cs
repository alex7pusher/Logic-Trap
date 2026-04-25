namespace Modules.Segmentation.Core
{
	public interface IAbTestService
	{
		void Initialize (SegmentationData segmentationData, int sessionCount);

		bool TryGetAbTest (string remoteKey, out AbTest abTest);

		bool TryDistributeIntoSegment (AbTest abTest, out char segmentId);
	}
}
