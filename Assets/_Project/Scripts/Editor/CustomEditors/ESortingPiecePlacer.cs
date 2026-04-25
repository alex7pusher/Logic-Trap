using System;
using System.Collections.Generic;
using System.Linq;
using SeekAndSort.Runtime.Gameplay;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SortingPlacer;
using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor.CustomEditors
{
    [CustomEditor(typeof(SortingPiecePlacer))]
    public class ESortingPiecePlacer : UnityEditor.Editor
    {
        private SortingPiecePlacer _sortingPiecePlacer;

        private void OnEnable()
        {
            _sortingPiecePlacer = (SortingPiecePlacer)target;
        }
        
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.Space();

            if (GUILayout.Button("Collect Mutually Correct Pieces Groups"))
            {
                CollectMutuallyCorrectPiecesGroups();
                EditorUtility.SetDirty(_sortingPiecePlacer);
            }
        }

        private void CollectMutuallyCorrectPiecesGroups()
        {
            Dictionary<Vector3, List<LevelPiece>> sortedPieces = new();
            
            foreach (LevelPiece levelPiece in _sortingPiecePlacer.gameObject.GetComponentsInChildren<LevelPiece>())
            {
                Vector3 correctPosition = levelPiece.GetPlacementInfo().CorrectPosition;

                bool wasAdded = false;
                foreach ((Vector3 position, List<LevelPiece> pieces) in sortedPieces)
                {
                    if (Mathf.Abs(correctPosition.y - position.y) < 10f)
                    {
                        sortedPieces[position].Add(levelPiece);
                        wasAdded = true;
                        break;
                    }
                }
                
                if (!wasAdded)
                    sortedPieces.Add(correctPosition, new List<LevelPiece>() { levelPiece });
            }

            _sortingPiecePlacer.RegisterGroups(sortedPieces.Select(x => x.Value).ToList());
        }
    }
}