using Modules.Configs;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;

namespace SeekAndSort.Runtime.Configs
{
	[CreateAssetMenu(fileName = "Gameplay Config", menuName = ProjectUtils.ConfigPath + "Gameplay Config")]
	public class GameplayConfig : Config
	{
		[field: SerializeField] public float PieceSnapping { get; private set; }
	}
}