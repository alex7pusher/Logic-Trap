using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.Gameplay.UI
{
	public class HintButton : MonoBehaviour
	{
		[SerializeField] private Button _button;
		[SerializeField] private GameObject _rewardedBadge;

		public Button.ButtonClickedEvent OnClick => _button.onClick;
		
		public void SetVisible(bool visible) 
			=> gameObject.SetActive(visible);

		public void SetRewardedBadgeVisible(bool visible) 
			=> _rewardedBadge.SetActive(visible);
	}
}