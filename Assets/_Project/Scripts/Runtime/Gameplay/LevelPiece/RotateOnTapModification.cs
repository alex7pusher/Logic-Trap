using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay
{
    public class RotateOnTapModification : LevelPieceModification
    {
        public override void HandleCaught()
        {
            
        }

        public override void HandlePlacedIncorrect()
        {
            
        }

        public override async UniTask HandleClicked()
        {
            await LevelPiece.transform
                .DOLocalRotate(new Vector3(0, 0, 90), 0.1f, RotateMode.LocalAxisAdd)
                .AsyncWaitForCompletion();
        }
    }
}