using DG.Tweening;
using Modules.UISystem;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.UI
{
    [AddressableAutoKey("Splashscreen")]
    public class LoadingScreen : UIScreen
    {
        [SerializeField] private Slider _progressBar;

        public void SetLoadingStagesCount (int stagesCount)
        {
            _progressBar.maxValue = stagesCount - 1;
        }

        public void SetStageIndex (int stageIndex)
        {
            _progressBar.DOKill();
            _progressBar.DOValue(stageIndex + 1, 0.5f);
        }
    }
}