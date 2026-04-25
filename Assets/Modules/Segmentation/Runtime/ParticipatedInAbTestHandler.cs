namespace Modules.Segmentation.Core
{
	public delegate void ParticipatedInAbTestHandler (string testId, bool newcomersOnly, char[] segmentIds, char issuedSegmentId);
}
