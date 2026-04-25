using System.IO;
using SeekAndSort.Runtime.PersistentData;
using SeekAndSort.Runtime.Utilities;
using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor
{
    public static class PersistentDataTools
    {
        private const string MenuPath = ProjectUtils.ProjectName + "/Persistent Data";

        [MenuItem(MenuPath + "/Open User Data", priority = 0)]
        private static void OpenUserData ()
        {
            UserData userData = new();

            if (File.Exists(userData.FilePath) == false)
            {
                Debug.Log("User data file not found");
                return;
            }

            EditorUtility.OpenWithDefaultApp(userData.FilePath);
        }

        [MenuItem(MenuPath + "/Clear User Data", priority = 12)]
        private static void ClearUserData ()
        {
            UserData userData = new();

            if (File.Exists(userData.FilePath) == false)
            {
                Debug.Log("User data file not found");
                return;
            }

            const string dialogTitle   = "Clear User Data";
            const string dialogMessage = "Are you sure you want to clear user data?";

            if (EditorUtility.DisplayDialog(dialogTitle, dialogMessage, "Yes", "No"))
            {
                File.Delete(userData.FilePath);
                Debug.Log("Player data cleared");
            }
        }
    }
}