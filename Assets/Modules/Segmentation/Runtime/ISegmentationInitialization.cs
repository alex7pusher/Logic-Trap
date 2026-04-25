using System.Threading;
using Cysharp.Threading.Tasks;


namespace Modules.Segmentation.Core
{
	public interface ISegmentationInitialization
	{
		event ParticipatedInAbTestHandler ParticipatedInAbTest;

		UniTask InitializeAsync (
			SegmentationData segmentationData,
			int sessionCount,
			CancellationToken cancellationToken = default
		);
	}
}
