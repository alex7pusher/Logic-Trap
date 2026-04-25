using Modules.Configs;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;

namespace SeekAndSort.Runtime.Configs
{
	[CreateAssetMenu(fileName = "Legal Links", menuName = ProjectUtils.ConfigPath + "Legal Links")]
	public class LegalLinks : Config
	{
		[SerializeField] private string _termsOfUseLink;
		[SerializeField] private string _privacyPolicyLink;

		public string TermsOfUseLink    => _termsOfUseLink;
		public string PrivacyPolicyLink => _privacyPolicyLink;
	}
}