using System.Collections.Generic;
using System.IO;
using SeekAndSort.Runtime.Gameplay;
using UnityEditor;
using UnityEditor.Sprites;
using UnityEngine;

namespace SeekAndSort.Editor
{
    public class LevelPreparer
    {
        private static LevelAsset _levelAsset;

        public static void PrepareLevel(GameObject psdObject, string levelDirectory)
        {
            string levelId = psdObject.name;
            
            GameObject levelInstance = Object.Instantiate(psdObject);
            levelInstance.name = levelId;
            
            _levelAsset = levelInstance.AddComponent<LevelAsset>();
            
            TryFindChild(levelInstance, "Foreground", out GameObject foreground);
            TryFindChild(levelInstance, "Background", out GameObject background);
            TryFindChild(levelInstance, "Objects", out GameObject piecesRoot);

            SetupPieces(piecesRoot);
            
            if (TryFindChild(levelInstance, "Background_color", out GameObject backgroundColor))
            {
                Texture2D spriteTexture = backgroundColor.GetComponent<SpriteRenderer>().sprite.texture;
                Color color = spriteTexture.GetPixel(2, 2);
                GetColor(levelDirectory);
                _levelAsset.SetBgColor(GetColor(levelDirectory));
                //Object.DestroyImmediate(backgroundColor);
            }
            
            string folderPath = Path.GetDirectoryName(levelDirectory);
            PrefabUtility.SaveAsPrefabAsset(_levelAsset.gameObject, $"{folderPath}/{levelId}.prefab");
            AssetDatabase.SaveAssets();
			
            //Object.DestroyImmediate(_levelAsset.gameObject);
        }

        private static Color GetColor(string levelDirectory)
        {
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(levelDirectory))
            {
                if (obj is Sprite sprite && obj.name == "Background_color")
                {
                    Color color = sprite.texture.GetPixel(0, 0);
                    Debug.Log(color);
                }
            }

            return Color.black;
        }

        private static void SetupPieces(GameObject piecesRoot)
        {
            List<LevelPiece> pieces   = new();
            
            foreach (Transform pieceRoot in piecesRoot.transform)
            {
                string startName = LevelObjectNames.StartPiece;
                string finalName = LevelObjectNames.FinishPiece;
                LevelPiece levelPiece = pieceRoot.gameObject.AddComponent<LevelPiece>();
                //levelPiece.SaveOriginTransform();
                
                pieces.Add(levelPiece);
                
                if (!TryFindChild(pieceRoot.gameObject, startName, out GameObject startSprite))
                {
                    Debug.LogError($"Can not find object with name {startName}");
                    continue;
                }

                startSprite.AddComponent<PolygonCollider2D>();
                
                if (pieceRoot.transform.childCount == 1)
                    continue;
                
                if (!TryFindChild(pieceRoot.gameObject, finalName, out GameObject finalSprite))
                {
                    Debug.LogError($"Can not find object with name {finalName}");
                    continue;
                }
                
                finalSprite.AddComponent<PolygonCollider2D>();
                
                FinalSpritePieceModification spriteModification =
                    pieceRoot.gameObject.AddComponent<FinalSpritePieceModification>();
                
                spriteModification.SetStartSprite(startSprite);
                //spriteModification.SetFinalSprite(finalSprite);
                
                levelPiece.RegisterModification(spriteModification);
            }
            
            _levelAsset.SetPieces(pieces);
        }
        
        private static bool TryFindChild(GameObject parent, string childName, out GameObject childObject)
        {
            childObject = null;

            foreach (Transform child in parent.transform)
            {
                string nameLower = child.name.ToLower();
                if (nameLower.Contains(childName.ToLower()))
                {
                    childObject = child.gameObject;
                    return true;
                }
            }

            Debug.LogWarning($"Can not find child: {childName}");
            return false;
        }
    }
}