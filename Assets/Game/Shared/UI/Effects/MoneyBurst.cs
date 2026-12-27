using System;
using System.Collections.Generic;
using DG.Tweening;
using Shared.Tools.Pooling;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Shared.UI.Effects
{
    [DisallowMultipleComponent]
    public class MoneyBurst : MonoBehaviour
    {
        public float SpawnRadius
        {
            get => _spawnRadius;
            set => _spawnRadius = value;
        }

        public float SpreadAngle
        {
            get => _spreadAngle;
            set => _spreadAngle = value;
        }

        public Vector2 SpeedRange
        {
            get => _speedRange;
            set => _speedRange = value;
        }

        [SerializeField] private Image _template;
        [SerializeField] private RectTransform _container;
        [SerializeField] private MoneyBurstVariant[] _variants = Array.Empty<MoneyBurstVariant>();

        [Header("Emission")]
        [SerializeField] private Vector2 _origin;
        [SerializeField] private float _spawnRadius = 96f;
        [SerializeField] private float _directionAngle = 90f;
        [SerializeField, Range(0f, 180f)] private float _spreadAngle = 70f;
        [SerializeField] private Vector2 _speedRange = new Vector2(320f, 560f);
        [SerializeField] private float _gravity = -1100f;
        [SerializeField, Min(0f)] private float _drag;
        [SerializeField] private Vector2 _spinRange = new Vector2(-360f, 360f);

        [Header("Lifetime")]
        [SerializeField] private Vector2 _lifetimeRange = new Vector2(0.55f, 0.8f);
        [SerializeField] private Vector2 _startScaleRange = new Vector2(0.8f, 1.1f);
        [SerializeField] private float _endScale = 0.6f;
        [SerializeField, Range(0f, 1f)] private float _fadeStartShare = 0.55f;
        [SerializeField, Range(0f, 1f)] private float _fadeInShare;

        private ComponentPool<Image> _itemsPool;
        private readonly Dictionary<Image, Tween> _activeItems = new Dictionary<Image, Tween>();

        private void OnDisable()
        {
            foreach (var pair in _activeItems)
            {
                pair.Value.Kill();
                _itemsPool.Release(pair.Key);
            }

            _activeItems.Clear();
        }

        public void Play(int count)
        {
            for (var index = 0; index < count; index++)
            {
                Spawn(_origin, Color.white);
            }
        }

        public void PlayAt(RectTransform source, int count)
        {
            PlayAt(source, count, Color.white);
        }

        public void PlayAt(RectTransform source, int count, Color tint)
        {
            var center = source.TransformPoint(source.rect.center);
            var origin = (Vector2)_container.InverseTransformPoint(center);

            for (var index = 0; index < count; index++)
            {
                Spawn(origin, tint);
            }
        }

        private void Spawn(Vector2 origin, Color tint)
        {
            var variant = _variants[Random.Range(0, _variants.Length)];
            var angle = (_directionAngle + Random.Range(-_spreadAngle, _spreadAngle)) * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            var particle = new Particle()
            {
                Item = TakeItem(),
                Color = variant.IgnoresTint == true ? variant.Color : variant.Color * tint,
                StartPosition = origin + direction * _spawnRadius,
                Velocity = direction * Random.Range(_speedRange.x, _speedRange.y),
                StartRotation = Random.Range(0f, 360f),
                Spin = Random.Range(_spinRange.x, _spinRange.y),
                StartScale = Random.Range(_startScaleRange.x, _startScaleRange.y),
                Lifetime = Random.Range(_lifetimeRange.x, _lifetimeRange.y),
            };

            var rect = particle.Item.rectTransform;
            particle.Item.sprite = variant.Sprite;
            rect.sizeDelta = variant.Size;
            rect.SetAsLastSibling();

            ApplyState(particle, 0f);

            var tween = DOVirtual
                .Float(0f, particle.Lifetime, particle.Lifetime, time => ApplyState(particle, time))
                .SetEase(Ease.Linear)
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnComplete(() => ReturnItem(particle.Item));

            _activeItems.Add(particle.Item, tween);
        }

        private void ApplyState(Particle particle, float time)
        {
            var rect = particle.Item.rectTransform;
            var progress = time / particle.Lifetime;
            var fadeProgress = Mathf.InverseLerp(_fadeStartShare, 1f, progress);
            var fadeIn = _fadeInShare > 0f ? Mathf.Clamp01(progress / _fadeInShare) : 1f;
            var scale = Mathf.Lerp(particle.StartScale, _endScale, progress);
            var color = particle.Color;

            rect.anchoredPosition = GetPosition(particle, time);
            rect.localRotation = Quaternion.Euler(0f, 0f, particle.StartRotation + particle.Spin * time);
            rect.localScale = new Vector3(scale, scale, 1f);

            color.a *= fadeIn * (1f - fadeProgress);
            particle.Item.color = color;
        }

        private Vector2 GetPosition(Particle particle, float time)
        {
            var travel = _drag > 0f
                ? particle.Velocity * ((1f - Mathf.Exp(-_drag * time)) / _drag)
                : particle.Velocity * time;
            var fall = new Vector2(0f, 0.5f * _gravity * time * time);

            return particle.StartPosition + travel + fall;
        }

        private Image TakeItem()
        {
            _itemsPool ??= new ComponentPool<Image>(_template, _container);

            return _itemsPool.Get(_container);
        }

        private void ReturnItem(Image item)
        {
            _activeItems.Remove(item);
            _itemsPool.Release(item);
        }

        private struct Particle
        {
            public Image Item;
            public Color Color;
            public Vector2 StartPosition;
            public Vector2 Velocity;
            public float StartRotation;
            public float Spin;
            public float StartScale;
            public float Lifetime;
        }
    }
}
