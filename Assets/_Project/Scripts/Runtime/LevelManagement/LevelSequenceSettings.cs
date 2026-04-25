using System;
using Newtonsoft.Json;
using UnityEngine;

namespace SeekAndSort.Runtime.LevelManagement
{
	[Serializable]
	public class LevelSequenceSettings
	{
		[SerializeField, JsonProperty("sequence_id")] private string _sequenceId;

		[JsonIgnore] public string SequenceId => _sequenceId;
	}
}