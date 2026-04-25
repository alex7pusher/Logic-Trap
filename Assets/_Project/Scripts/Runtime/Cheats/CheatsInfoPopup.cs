using TMPro;
using UnityEngine;

namespace PieceOfArt.Runtime.Cheats
{
    public class CheatsInfoPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text _messageText;
        
        public void Show(string message)
        {
            _messageText.text = message;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}