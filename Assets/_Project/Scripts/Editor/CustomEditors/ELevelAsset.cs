using System.Collections.Generic;
using System.Linq;
using SeekAndSort.Runtime.Gameplay;
using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor.CustomEditors
{
    [CustomEditor(typeof(LevelAsset))]
    public class ELevelAsset : UnityEditor.Editor
    {
        private LevelAsset _levelAsset;
        private int _minColliderSize = 100;

        private void OnEnable()
        {
            _levelAsset = (LevelAsset)target;
        }
        
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.Space();

            if (GUILayout.Button("Collect Modifications"))
            {
                CollectModifications();
            }
            
            _minColliderSize = EditorGUILayout.IntField("Minimal Collider Size", _minColliderSize);
            
            if (GUILayout.Button("Resize Piece Colliders to minimal 100px"))
            {
                ResizePieceColliders();
            }
            
            if (GUILayout.Button("Rotate Pieces 90 degrees"))
            {
                RotatePieces90Degrees();
            }
        }

        private void CollectModifications()
        {
            foreach (LevelPiece piece in _levelAsset.AllPieces)
            {
                piece.CollectModifications();
            }

            EditorUtility.SetDirty(_levelAsset);
        }

        private void ResizePieceColliders()
        {
            foreach (LevelPiece piece in _levelAsset.AllPieces)
            {
                Collider2D pieceCollider2D = piece.Collider2D;
                BoxCollider2D boxCollider2D = pieceCollider2D as BoxCollider2D;
                if (!boxCollider2D)
                    continue;

                float minSize = _minColliderSize;
                if (boxCollider2D.size.x < minSize)
                {
                    boxCollider2D.size = new Vector2(minSize, boxCollider2D.size.y);
                }
                
                if (boxCollider2D.size.y < minSize)
                {
                    boxCollider2D.size = new Vector2(boxCollider2D.size.x, minSize);
                }
            }

            EditorUtility.SetDirty(_levelAsset);
        }

        private void RotatePieces90Degrees()
        {
            int[] rotations = {0, 90, -90, 180};
            
            foreach (LevelPiece piece in _levelAsset.AllPieces)
            {
                int degreeIndex = Random.Range(0, rotations.Length);
                piece.transform.Rotate(0, 0, rotations[degreeIndex]);
            }
            
            EditorUtility.SetDirty(_levelAsset);
        }
    }
}