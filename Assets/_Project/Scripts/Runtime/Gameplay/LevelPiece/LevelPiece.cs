using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeekAndSort.Runtime.Gameplay
{
    public class LevelPiece : MonoBehaviour,
        IPointerDownHandler,
        IDragHandler,
        IPointerUpHandler
    {
        [SerializeField] private List<LevelPieceModification> _modifications = new();
        [SerializeField] private Vector3 _correctLocalPosition;
        [SerializeField] private Vector3 _startLocalRotation;
        [SerializeField] private bool _hideAfterPlaced;
        [SerializeField] private bool _fixedAfterPlaced;
        [SerializeField] private bool _fixedRotationOnDrag;
        [SerializeField] private bool _fixedPositionOnDrag;
        [SerializeField] private SnapType _moveAxis = SnapType.AllAxes;
        
        private Vector3 _startLocalScale;
        private Vector3 _startLocalPosition;

        private readonly List<Transform> _children = new();
        private bool _isFixed;

        private Vector3 _pointerDownPos;
        private Vector3 _pointerDownPosOffset;
        private Camera _gameplayCamera;

        private Collider2D _collider2D;
        private SpriteRenderer _renderer;

        public Collider2D Collider2D
        {
            get 
            {
                if (_collider2D == null)
                    _collider2D = GetComponentInChildren<Collider2D>();
                return _collider2D;
            }
        }
        
        public SpriteRenderer SpriteRenderer
        {
            get 
            {
                if (_renderer == null)
                    _renderer = GetComponentInChildren<SpriteRenderer>();
                return _renderer;
            }
        }
        
        public event Action<PiecePlacementInfo> OnPiecePlaced;
        public event Action<Vector3> OnPieceDragging;
        
        #if UNITY_EDITOR
        public void CollectModifications()
        {
            _modifications.Clear();
            _modifications.AddRange(GetComponents<LevelPieceModification>());
        }
        #endif
        
        public void SetGameplayCamera(Camera gameplayCamera)
        {
            _gameplayCamera = gameplayCamera;
        }

        public void OnAwake()
        {
            _startLocalPosition = transform.localPosition;
            _startLocalRotation = transform.localEulerAngles;
            _startLocalScale = transform.localScale;

            foreach (Transform child in transform) _children.Add(child);

            foreach (LevelPieceModification modification in _modifications)
            {
                modification.SetLevelPiece(this);
                modification.OnAwake();
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_fixedPositionOnDrag)
                return;
            
            Vector2 mousePosition = _gameplayCamera.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePosition.x,  mousePosition.y, 0) + _pointerDownPosOffset;
            
            // if (_moveAxis == SnapType.OnlyX)
            //     transform.position = new Vector3(transform.localPosition.x, mousePosition.y + _pointerDownPosOffset.y, transform.localPosition.z);
            // else if (_moveAxis == SnapType.OnlyY)
            //     transform.position = new Vector3(mousePosition.x + _pointerDownPosOffset.x, transform.localPosition.y, transform.localPosition.z);
            
            OnPieceDragging?.Invoke(transform.localPosition);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            transform.DOScale(Vector3.one, 0.25f).SetLink(gameObject);
            
            Vector2 mousePosition = _gameplayCamera.ScreenToWorldPoint(Input.mousePosition);
            _pointerDownPosOffset = transform.position - new Vector3(mousePosition.x,  mousePosition.y, 0);
            _pointerDownPos = transform.localPosition;

            if (!_fixedRotationOnDrag)
                transform.localEulerAngles = Vector3.zero;

            foreach (LevelPieceModification modification in _modifications) 
                modification.HandleCaught();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            HandlePointerUp().Forget();
        }

        public void SetCorrectTransform(Vector3 position)
        {
            _correctLocalPosition = position;
            //transform.localPosition = position;
        }

        public GameObject SetupSprite(Sprite sprite, int sortingOrder)
        {
            var mainSpriteObject = new GameObject("Start Sprite");
            mainSpriteObject.transform.SetParent(transform);
            mainSpriteObject.transform.localPosition = Vector3.zero;

            var spriteRenderer = mainSpriteObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sortingOrder = sortingOrder;
            spriteRenderer.sprite = sprite;

            return mainSpriteObject;
        }

        public void RegisterModification(LevelPieceModification modification)
        {
            _modifications.Add(modification);
        }

        public async UniTask SnapToPosition(Vector3 position)
        {
            Sequence placeAnim = DOTween.Sequence();
            placeAnim.Join(transform.DOLocalMove(position, 0.1f));

            if (!_fixedRotationOnDrag)
                placeAnim.Join(transform.DOLocalRotate(Vector3.zero, 0.1f));

            await placeAnim.AsyncWaitForCompletion();
        }

        public void HandlePlacedIncorrect()
        {
            // transform.DOScale(Vector3.one, 0.25f).SetLink(gameObject);
            transform.DOScale(_startLocalScale, 0.25f).SetLink(gameObject);
            
            if (!_fixedRotationOnDrag)
                transform.localEulerAngles = _startLocalRotation;

            foreach (var modification in _modifications) 
                modification.HandlePlacedIncorrect();
        }

        public async UniTaskVoid HandlePlacedCorrect()
        {
            if (_fixedAfterPlaced || _hideAfterPlaced)
            {
                Destroy(Collider2D);
            }

            Sequence anim = DOTween.Sequence();
            
            anim.Append(transform.DOScale(Vector3.one * 1.1f, 0.15f))
               .Append(transform.DOScale(Vector3.one, 0.1f))
               .SetLink(gameObject);
            
            await anim.AsyncWaitForCompletion();
            
            if (_hideAfterPlaced)
            {
                await Hide();
            }
        }

        public async UniTask Hide()
        {
            await UniTask.WaitForSeconds(0.3f);
                
            await transform
               .DOScale(Vector3.zero, 0.3f)
               .SetEase(Ease.InBack)
               .SetLink(gameObject)
               .AsyncWaitForCompletion();
                
            gameObject.SetActive(false);
        }
        
        public PiecePlacementInfo GetPlacementInfo()
            => new PiecePlacementInfo(this,
                                      _startLocalPosition,
                                      transform.localPosition,
                                      _correctLocalPosition,
                                      transform.localEulerAngles,
                                      Vector3.zero);

        private async UniTask HandlePointerUp()
        {
            List<UniTask> modificatorTasks = new();

            if (Vector3.Distance(_pointerDownPos, transform.localPosition) < 1)
            {
                foreach (var modification in _modifications) 
                    modificatorTasks.Add(modification.HandleClicked());
            }

            await UniTask.WhenAll(modificatorTasks);
            
            OnPiecePlaced?.Invoke(GetPlacementInfo());
        }
    }
}