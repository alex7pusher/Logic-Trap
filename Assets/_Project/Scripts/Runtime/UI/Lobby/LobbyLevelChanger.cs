using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.UI.Lobby
{
    public class LobbyLevelChanger : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _inputField;
        [SerializeField] private Button _applyButton;

        public event Action<int> OnApplied;

        private void Awake()
        {
            _applyButton.onClick.AddListener(HandleApplied);
        }

        private void OnDestroy()
        {
            _applyButton.onClick.RemoveListener(HandleApplied);
        }

        private void HandleApplied()
        {
            if (int.TryParse(_inputField.text, out int levelIndex))
            {
                OnApplied?.Invoke(levelIndex - 1);
            }
        }
    }
}