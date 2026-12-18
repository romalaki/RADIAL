using System;
using UnityEngine;

/// Анимация чёрной дыры без сторонних библиотек:
/// появление с отскоком, вращение двух спиралей, пульсация свечения,
/// "толчок" и ускорение вращения при поглощении, растяжение по направлению движения.
public class BlackHoleVisual : MonoBehaviour
{
    [Header("Links")]
    [SerializeField] private BlackHole _hole;
    [SerializeField] private BlackHoleController _controller;
    [SerializeField] private Transform _glow;
    [SerializeField] private Transform _stretch;      // контейнер, который тянется по скорости
    [SerializeField] private Transform _swirlOuter;
    [SerializeField] private Transform _swirlInner;
    [SerializeField] private Transform _core;
    

    [Header("Idle")]
    [SerializeField] private float _outerSpin = -70f;     // градусы/сек, минус = по часовой
    [SerializeField] private float _innerSpin = -160f;
    [SerializeField] private float _pulseAmplitude = 0.05f;
    [SerializeField] private float _pulseSpeed = 2.2f;

    [Header("Absorb")]
    [SerializeField] private float _punchPerFragment = 0.05f;
    [SerializeField] private float _maxPunch = 0.3f;
    [SerializeField] private float _punchDecay = 8f;
    [SerializeField] private float _spinBoostPerFragment = 0.25f;
    [SerializeField] private float _maxSpinBoost = 3f;
    [SerializeField] private float _spinBoostDecay = 3f;

    [Header("Movement")]
    [SerializeField] private float _stretchPerSpeed = 0.025f;
    [SerializeField] private float _maxStretch = 0.22f;
    [SerializeField] private float _stretchSmoothing = 12f;

    [Header("Intro")]
    [SerializeField] private float _introDuration = 0.6f;

    private Vector3 _glowScale, _outerScale, _innerScale, _coreScale;
    private float _outerAngle, _innerAngle, _stretchAngle;
    private float _punch, _spinBoost, _stretchAmount, _time, _intro;

    private void Awake()
    {
        _glowScale = _glow.localScale;
        _outerScale = _swirlOuter.localScale;
        _innerScale = _swirlInner.localScale;
        _coreScale = _core.localScale;
    }

    private void OnEnable()  => _hole.Absorbed += OnAbsorbed;
    private void OnDisable() => _hole.Absorbed -= OnAbsorbed;

    private void OnAbsorbed(int count)
    {
        _punch = Mathf.Min(_punch + _punchPerFragment * Mathf.Sqrt(count), _maxPunch);
        _spinBoost = Mathf.Min(_spinBoost + _spinBoostPerFragment * count, _maxSpinBoost);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        _time += dt;

        // плавное затухание эффектов (экспонента не зависит от FPS)
        _punch *= Mathf.Exp(-_punchDecay * dt);
        _spinBoost *= Mathf.Exp(-_spinBoostDecay * dt);

        // появление с отскоком
        _intro = Mathf.Min(_intro + dt / _introDuration, 1f);
        float appear = EaseOutBack(_intro);

        // вращение спиралей, при поглощении закручиваются быстрее
        float spinMul = 1f + _spinBoost;
        _outerAngle += _outerSpin * spinMul * dt;
        _innerAngle += _innerSpin * spinMul * dt;

        // растяжение в сторону движения
        Vector2 vel = _controller != null ? _controller.Velocity : Vector2.zero;
        float speed = vel.magnitude;
        float targetStretch = Mathf.Min(speed * _stretchPerSpeed, _maxStretch);
        _stretchAmount = Mathf.Lerp(_stretchAmount, targetStretch, 1f - Mathf.Exp(-_stretchSmoothing * dt));
        if (speed > 0.05f)
            _stretchAngle = Mathf.LerpAngle(_stretchAngle, Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg,
                                            1f - Mathf.Exp(-_stretchSmoothing * dt));

        _stretch.localRotation = Quaternion.Euler(0, 0, _stretchAngle);
        _stretch.localScale = new Vector3(1f + _stretchAmount, 1f - _stretchAmount * 0.5f, 1f) * appear;

        // спирали крутятся в мировом смысле независимо от поворота контейнера
        _swirlOuter.localRotation = Quaternion.Euler(0, 0, _outerAngle - _stretchAngle);
        _swirlInner.localRotation = Quaternion.Euler(0, 0, _innerAngle - _stretchAngle);

        float pulse = 1f + Mathf.Sin(_time * _pulseSpeed) * _pulseAmplitude;
        _glow.localScale = _glowScale * ((pulse + _punch * 1.5f) * appear);
        _swirlOuter.localScale = _outerScale * (1f + _punch * 0.6f);
        _swirlInner.localScale = _innerScale * (1f + _punch);
        _core.localScale = _coreScale * (1f + _punch * 0.4f + (pulse - 1f) * 0.3f);
        
        
    }

    private static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float p = t - 1f;
        return 1f + c3 * p * p * p + c1 * p * p;
    }
}
