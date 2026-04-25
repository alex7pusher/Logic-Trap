using UnityEngine;
using LunarConsolePlugin;

namespace SeekAndSort.Runtime.Utilities
{
    /// <summary>
    /// Ensures Lunar Console is visible on Android devices.
    /// Android often has issues with gesture recognition, so this script
    /// provides alternative ways to show the console.
    /// </summary>
    public class LunarConsoleAndroidFix : MonoBehaviour
    {
#if UNITY_ANDROID && (UNITY_EDITOR || DEVELOPMENT_BUILD)
        
        [SerializeField] private bool _autoShowOnStart = true;
        [SerializeField] private bool _enableDoubleBackButton = true;
        [SerializeField] private KeyCode _toggleKey = KeyCode.F1;
        
        private float _lastBackPressTime = 0f;
        private const float DOUBLE_PRESS_INTERVAL = 0.5f;

        private void Start()
        {
            if (_autoShowOnStart)
            {
                ShowConsole();
            }
        }

        private void Update()
        {
            // Toggle with F1 key (useful for debugging in editor)
            if (Input.GetKeyDown(_toggleKey))
            {
                ShowConsole();
            }
            
            // Double-press back button to show console
            if (_enableDoubleBackButton && Input.GetKeyDown(KeyCode.Escape))
            {
                float currentTime = Time.realtimeSinceStartup;
                
                if (currentTime - _lastBackPressTime < DOUBLE_PRESS_INTERVAL)
                {
                    ShowConsole();
                    Debug.Log("[LunarConsoleAndroidFix] Console shown via double back button");
                }
                
                _lastBackPressTime = currentTime;
            }
            
            // Alternative: Three-finger tap detection
            if (Input.touchCount == 3)
            {
                bool allTouchesBegan = true;
                for (int i = 0; i < Input.touchCount; i++)
                {
                    if (Input.GetTouch(i).phase != TouchPhase.Began)
                    {
                        allTouchesBegan = false;
                        break;
                    }
                }
                
                if (allTouchesBegan)
                {
                    ShowConsole();
                    Debug.Log("[LunarConsoleAndroidFix] Console shown via three-finger tap");
                }
            }
        }

        private void ShowConsole()
        {
            LunarConsole.Show();
        }
        
#endif
    }
}





