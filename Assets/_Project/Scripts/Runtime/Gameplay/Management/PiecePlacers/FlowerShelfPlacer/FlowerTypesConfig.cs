using System.Collections.Generic;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;
using UnityEngine.Serialization;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.FlowerShelfPlacer
{
	[CreateAssetMenu(fileName = "FlowerTypesConfig", menuName = ProjectUtils.ConfigPath + "FlowerTypesConfig")]
	public class FlowerTypesConfig : ScriptableObject
	{
		[SerializeField] private List<FlowerTypeConfig> _types = new List<FlowerTypeConfig>();

		public IReadOnlyList<FlowerTypeConfig> Types => _types;
		public int TypesCount => _types.Count;
	}
}
