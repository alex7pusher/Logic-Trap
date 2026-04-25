using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using SeekAndSort.Runtime.Gameplay;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace SeekAndSort.Editor
{
	public static class LevelExtractor
	{
		private static LevelAsset   _levelAsset;
		private static string       _piecesDir;
		private static string       _commonDir;

		private static Vector3 _yOffset;

		public static void ExtractLevel(GameObject psdObject, string levelDirectory)
		{
			TryFindChild(psdObject, out GameObject foreground, "Foreground");
			TryFindChild(psdObject, out GameObject background, "Background");
			TryFindChild(psdObject, out GameObject piecesRoot, "Objects");

			_yOffset = Vector3.down * background.transform.position.y;

			string levelId = psdObject.name;
			_levelAsset = new GameObject(levelId).AddComponent<LevelAsset>();
			
			string folderPath = Path.GetDirectoryName(levelDirectory);
			
			_piecesDir = Path.Combine(folderPath, "Pieces");
			AssetsUtils.DeleteAllAssetsInFolder<Texture2D>(_piecesDir);
			Directory.CreateDirectory(_piecesDir);
			
			_commonDir = Path.Combine(folderPath, "Common");
			AssetsUtils.DeleteAllAssetsInFolder<Texture2D>(_commonDir);
			Directory.CreateDirectory(_commonDir);

			CreateForeground(foreground);
			CreateBackground(background);
			SetBackgroundColor(psdObject);
			
			List<LevelPiece> pieces   = new();
			int              pieceNum = 0;

			foreach (Transform piece in piecesRoot.transform)
			{
				pieceNum++;

				LevelPiece levelPiece = CreatePiece(piece, _levelAsset, pieceNum);
				pieces.Add(levelPiece);
			}

			_levelAsset.SetPieces(pieces);
			_levelAsset.SetupId();

			PrefabUtility.SaveAsPrefabAsset(_levelAsset.gameObject, $"{folderPath}/{levelId}.prefab");
			AssetDatabase.SaveAssets();
			
			Object.DestroyImmediate(_levelAsset.gameObject);

			// EditorApplication.delayCall += () =>
			// 	SpriteAtlasUtility.PackAtlases(new[] { piecesAtlas }, EditorUserBuildSettings.activeBuildTarget);
		}

		private static void SetBackgroundColor(GameObject psdObject)
		{
			if (!TryFindChild(psdObject, out GameObject bgColor, "Background_color", "Background_colour"))
			{
				return;
			}
			
			SpriteRenderer spriteRendererOrigin = bgColor.GetComponent<SpriteRenderer>();
			
			Sprite savedSprite = SpriteSaver.SaveSpriteToAssets(spriteRendererOrigin.sprite,
				_commonDir, $"BackgroundColor.png");
			
			Color color = savedSprite.texture.GetPixel(0, 0);
			_levelAsset.SetBgColor(color);
		}

		private static void CreateForeground(GameObject foregroundOrigin)
		{
			GameObject foreground = new("Foreground");
			foreground.transform.SetParent(_levelAsset.transform);
			foreground.transform.position = foregroundOrigin.transform.position;

			SpriteRenderer spriteRendererOrigin = foregroundOrigin.GetComponent<SpriteRenderer>();
			
			Sprite savedSprite = SpriteSaver.SaveSpriteToAssets(spriteRendererOrigin.sprite,
				_commonDir, $"Foreground.png");

			SpriteRenderer spriteRenderer = foreground.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite       = savedSprite;
			spriteRenderer.sortingOrder = spriteRendererOrigin.sortingOrder;
		}

		private static void CreateBackground(GameObject backgroundOrigin)
		{
			GameObject background = new("Background");
			background.transform.SetParent(_levelAsset.transform);
			background.transform.position = backgroundOrigin.transform.position;

			SpriteRenderer bgRendererOrigin = backgroundOrigin.GetComponent<SpriteRenderer>();
			
			Sprite savedSprite = SpriteSaver.SaveSpriteToAssets(bgRendererOrigin.sprite,
				_commonDir, "Background.png");

			SpriteRenderer bgRenderer = background.AddComponent<SpriteRenderer>();
			bgRenderer.sprite       = savedSprite;
			bgRenderer.sortingOrder = bgRendererOrigin.sortingOrder;
		}

		private static LevelPiece CreatePiece(Transform pieceOriginRoot, LevelAsset levelAsset, int pieceNum)
		{
			string startName = LevelObjectNames.StartPiece;
			string finishName = LevelObjectNames.FinishPiece;
			string finalPosName = LevelObjectNames.FinalPiece;
			
			LevelPiece levelPiece = new GameObject($"Piece {pieceNum}").AddComponent<LevelPiece>();
			levelPiece.transform.SetParent(levelAsset.transform);
			
			if (!TryFindChild(pieceOriginRoot.gameObject, out GameObject pieceOrigin, startName))
			{
				Debug.LogError($"Can not find object with name {startName}");
				return null;
			}

			// GameObject pieceOrigin = pieceOriginRoot.GetChild(0).gameObject;
			
			SpriteRenderer spriteRenderer = pieceOrigin.GetComponent<SpriteRenderer>();
			
			Sprite savedSprite = SpriteSaver.SaveSpriteToAssets(spriteRenderer.sprite,
				_piecesDir, $"Piece {pieceNum}.png");
			
			levelPiece.SetCorrectTransform(pieceOrigin.transform.localPosition);
			levelPiece.transform.localPosition = pieceOrigin.transform.localPosition;
			GameObject startSprite = levelPiece.SetupSprite(savedSprite, spriteRenderer.sortingOrder);
			startSprite.transform.position = pieceOrigin.transform.position;
			startSprite.AddComponent<PolygonCollider2D>();

			if (pieceOriginRoot.transform.childCount == 1)
				return levelPiece;

			if (TryFindChild(pieceOriginRoot.gameObject, out GameObject piecePos, finalPosName))
			{
				levelPiece.transform.localPosition = pieceOrigin.transform.localPosition;
				levelPiece.SetCorrectTransform(piecePos.transform.localPosition);
				startSprite.transform.localPosition = Vector3.zero;
				
				SpriteRenderer spriteRenderer1 = piecePos.GetComponent<SpriteRenderer>();
			
				Sprite savedSprite1 = SpriteSaver.SaveSpriteToAssets(spriteRenderer1.sprite,
				                                                     _piecesDir, $"Piece {pieceNum}.png");

				startSprite.GetComponent<SpriteRenderer>().sprite = savedSprite1;
				
				GameObject.DestroyImmediate(startSprite.GetComponent<PolygonCollider2D>());
				startSprite.AddComponent<PolygonCollider2D>();
			}
			
			if (!TryFindChild(pieceOriginRoot.gameObject, out GameObject modificatorOrigin, finishName))
			{
				return levelPiece;
			}
			
			SpriteRenderer finishSpriteRenderer = modificatorOrigin.GetComponent<SpriteRenderer>();
			Sprite savedFinishSprite = SpriteSaver.SaveSpriteToAssets(finishSpriteRenderer.sprite,
				_piecesDir, $"Piece {pieceNum} Finish.png");
			
			
			FinalSpritePieceModification spriteModification = levelPiece.gameObject.AddComponent<FinalSpritePieceModification>();
			
			spriteModification.SetStartSprite(startSprite);
			GameObject finishSprite = spriteModification.SetupSprite(savedFinishSprite, finishSpriteRenderer.sortingOrder);
			finishSprite.transform.position = modificatorOrigin.transform.position;
			finishSprite.AddComponent<PolygonCollider2D>();

			levelPiece.RegisterModification(spriteModification);

			return levelPiece;
		}

		private static bool TryFindChild(GameObject parent, out GameObject childObject, params string[] childNames)
		{
			childObject = null;

			foreach (Transform child in parent.transform)
			{
				string nameLower = child.name.ToLower();
				foreach (string childName in childNames)
				{
					if (nameLower.Contains(childName.ToLower()))
					{
						childObject = child.gameObject;
						return true;
					}
				}
				
			}

			Debug.LogWarning($"Can not find child: {childNames[0]}");
			return false;
		}
	}
}