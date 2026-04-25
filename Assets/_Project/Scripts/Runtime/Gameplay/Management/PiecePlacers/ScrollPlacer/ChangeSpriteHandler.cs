using System;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.ScrollPlacer
{
	public class ChangeSpriteHandler : ScrollHandler
	{
		[SerializeField] private SpriteRenderer _renderer;
		[SerializeField] private Sprite[] _sprites;
		[SerializeField] private float _progressForSpriteChange = 0.05f;
		[SerializeField] private ParticleSystem _particleEffect;

		private float _lastProgress;
		private float _accumulatedProgress;
		private int _spriteIndex;
		private bool _lastSpriteReached;
		private bool _particleSystemCreated;

		public event Action OnLastSpriteReached;

		private void Awake()
		{
			// Автоматически создаем ParticleSystem если не задан
			if (_particleEffect == null)
			{
				CreateDefaultParticleSystem();
			}
		}

		private void CreateDefaultParticleSystem()
		{
			// Создаем GameObject для частиц
			GameObject particleObj = new GameObject("Star Particles");
			particleObj.transform.SetParent(transform);
			particleObj.transform.localPosition = Vector3.zero;

			// Добавляем ParticleSystem
			_particleEffect = particleObj.AddComponent<ParticleSystem>();
			var main = _particleEffect.main;
			main.duration = 0.5f;
			main.loop = false;
			main.playOnAwake = false;
			main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.5f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(100f, 200f);
			main.startSize = new ParticleSystem.MinMaxCurve(120f, 240f); // Увеличено в 4 раза
			main.startColor = new Color(1f, 0.9f, 0.3f); // Желтый
			main.simulationSpace = ParticleSystemSimulationSpace.World;

			// Emission
			var emission = _particleEffect.emission;
			emission.rateOverTime = 0;
			emission.SetBursts(new ParticleSystem.Burst[] {
				new ParticleSystem.Burst(0f, 40, 60) // Увеличено в 4 раза
			});

			// Shape
			var shape = _particleEffect.shape;
			shape.shapeType = ParticleSystemShapeType.Sphere;
			shape.radius = 200f; // Увеличено в 4 раза

			// Color over Lifetime
			var colorOverLifetime = _particleEffect.colorOverLifetime;
			colorOverLifetime.enabled = true;
			Gradient gradient = new Gradient();
			gradient.SetKeys(
				new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) },
				new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) }
			);
			colorOverLifetime.color = gradient;

			// Size over Lifetime
			var sizeOverLifetime = _particleEffect.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			AnimationCurve curve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
			sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

			// Renderer - используем встроенный Default-Particle материал
			var renderer = _particleEffect.GetComponent<ParticleSystemRenderer>();
			renderer.renderMode = ParticleSystemRenderMode.Billboard;

			// Используем встроенный Mobile/Particles/Additive shader для звездочек
			Material particleMaterial = new Material(Shader.Find("Mobile/Particles/Additive"));
			particleMaterial.color = new Color(1f, 0.9f, 0.3f, 1f); // Желтый

			// Создаем простую текстуру звезды программно
			Texture2D starTexture = CreateStarTexture();
			particleMaterial.mainTexture = starTexture;

			renderer.material = particleMaterial;
			renderer.sortingOrder = 100; // Поверх всего

			// Явно останавливаем ParticleSystem чтобы он не играл на старте
			_particleEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

			_particleSystemCreated = true;
			Debug.Log("[ChangeSpriteHandler] Auto-created ParticleSystem for stars effect");
		}

		private Texture2D CreateStarTexture()
		{
			// Создаем текстуру 64x64 со звездой
			int size = 64;
			Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
			Color[] pixels = new Color[size * size];

			Vector2 center = new Vector2(size / 2f, size / 2f);
			float maxDist = size / 2f;

			// Рисуем круглую звезду с градиентом
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					Vector2 pos = new Vector2(x, y);
					float dist = Vector2.Distance(pos, center);

					// Создаем звезду с мягкими краями
					float alpha = Mathf.Clamp01(1f - (dist / maxDist));
					alpha = Mathf.Pow(alpha, 2f); // Более мягкий градиент

					// Добавляем "лучи" звезды
					float angle = Mathf.Atan2(y - center.y, x - center.x);
					float starShape = Mathf.Abs(Mathf.Sin(angle * 5f)) * 0.3f + 0.7f; // 5 лучей

					alpha *= starShape;

					pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
				}
			}

			texture.SetPixels(pixels);
			texture.Apply();
			texture.wrapMode = TextureWrapMode.Clamp;

			return texture;
		}

		public override void SetProgress(float progress)
		{
			_accumulatedProgress = progress - _lastProgress;

			if (_accumulatedProgress >= _progressForSpriteChange)
			{
				_lastProgress = progress;
				_accumulatedProgress = 0;
				
				_spriteIndex++;
				
				if (_spriteIndex >= _sprites.Length)
					_spriteIndex = 0;
				
				_renderer.sprite = _sprites[_spriteIndex];


				if (_particleEffect != null)
				{
					_particleEffect.Play();
				}

				// Проверяем, достигли ли мы последнего спрайта (индекс последнего = Length - 1)
				if (_spriteIndex == _sprites.Length - 1 && !_lastSpriteReached)
				{
					_lastSpriteReached = true;
					OnLastSpriteReached?.Invoke();
				}
			}
		}
	}
}
