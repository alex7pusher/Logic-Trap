using System.IO;
using UnityEngine;
using UnityEngine.U2D;

namespace SeekAndSort.Editor
{
    public static class SpritesExtractor
    {
        private static string _piecesDir;

        public static void Extract(GameObject psdObject, string levelDirectory)
        {
            TryFindChild(psdObject, "Objects", out GameObject piecesRoot);
            
            string folderPath = Path.GetDirectoryName(levelDirectory);
            AssetsUtils.DeleteAllAssetsInFolder<Sprite>(folderPath);
            AssetsUtils.DeleteAllAssetsInFolder<SpriteAtlas>(folderPath);
            _piecesDir = Path.Combine(folderPath, "Pieces");
            
            int              pieceNum = 0;
            
            foreach (Transform piece in piecesRoot.transform)
            {
                pieceNum++;

                Transform      pieceOrigin    = piece.GetChild(0);
                SpriteRenderer spriteRenderer = pieceOrigin.GetComponent<SpriteRenderer>();
                var s = $"Piece {pieceNum}.png";
                Sprite savedSprite = SpriteSaver.SaveSpriteToAssets(spriteRenderer.sprite, _piecesDir, s);
            }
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