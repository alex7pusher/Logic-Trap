using System;
using System.Collections.Generic;
using System.IO;
using Modules.ApplicationVersioning;
using Modules.Persistence.Handlers;
using Modules.Segmentation.Core;
using Newtonsoft.Json;
using UnityEngine;

namespace SeekAndSort.Runtime.PersistentData
{
	public class UserData
	{
		public readonly string FilePath = Path.Combine(Application.persistentDataPath, "user_data.sav");

		[JsonProperty("app_version")] private string _appVersion = AppVersion.Current;

		[JsonProperty("current_level_index")] private int _currentLevelIndex;

		[JsonProperty("finished_levels")] private List<string> _finishedLevels = new();

		[JsonProperty("finished_levels_count")] private int _finishedLevelsCount;

		[JsonProperty("hint_progress")] private Dictionary<string, LevelHintProgress> _hintProgress = new();
		[JsonProperty("inters_count")] private int _interstitialsShowsCount;

		[JsonProperty("level_start_count")] private int _levelsStartCount;

		[JsonProperty("play_time")] private long _playTime;
		[JsonProperty("segmentation_info")] private SegmentationData _segmentationData = new();

		[JsonProperty("session_count")] private int _sessionCount;

		[JsonIgnore] public int SessionCount => _sessionCount;
		[JsonIgnore] public int LevelsStartCount => _levelsStartCount;
		[JsonIgnore] public int CurrentLevelIndex => _currentLevelIndex;
		[JsonIgnore] public long PlayTimeSeconds => _playTime;
		[JsonIgnore] public long PlayTimeMinutes => _playTime / 60;
		[JsonIgnore] public bool IsFirstLevelStart => _levelsStartCount == 1;
		[JsonIgnore] public bool IsFirstSession => _sessionCount == 1;
		[JsonIgnore] public SegmentationData SegmentationData => _segmentationData;

		public event Action<UserData> OnBeforeSave;
		public event Action<UserData> OnBeforeClear;

		public void Reset()
		{
			OnBeforeClear?.Invoke(this);

			UserData cleanData = new();
			string json = JsonConvert.SerializeObject(cleanData);
			_finishedLevels.Clear();
			JsonConvert.PopulateObject(json, this);
			Save();
		}

		public bool TryLoad()
		{
			if (FilePersistenceHandler.TryLoad(FilePath, out string data) == false)
			{
				return false;
			}

			JsonConvert.PopulateObject(data, this);

			return true;
		}

		public void Save()
		{
			OnBeforeSave?.Invoke(this);

			string json = JsonConvert.SerializeObject(this, Formatting.Indented);

			FilePersistenceHandler.Save(FilePath, json);
		}

		public void IncreaseLevelStartCount()
		{
			_levelsStartCount++;
		}

		public void IncrementLevelIndex()
		{
			_currentLevelIndex++;
		}

		public void IncrementSessionCount()
		{
			_sessionCount++;
		}

		public void IncreasePlayTime(int seconds)
		{
			_playTime += seconds;
		}

		public void SetLevelIndex(int levelIndex)
		{
			if (levelIndex < 0)
			{
				return;
			}

			_currentLevelIndex = levelIndex;
		}

		public void IncreaseInterShowCount()
		{
			_interstitialsShowsCount++;
		}

		public LevelHintProgress GetHintProgress(string levelId)
		{
			if (!_hintProgress.ContainsKey(levelId))
			{
				_hintProgress[levelId] = new LevelHintProgress(levelId);
			}

			return _hintProgress[levelId];
		}

		public void SaveHintProgress(LevelHintProgress progress)
		{
			_hintProgress[progress.LevelId] = progress;
			Save();
		}
	}
}