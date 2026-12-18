using System;
using UnityEngine;
using Zenject;

public class ScoreService : IInitializable, IDisposable
{
    private readonly BlackHole _hole;

    public int Score { get; private set; }
    public event Action<int> Changed;

    public ScoreService(BlackHole hole) => _hole = hole;

    public void Initialize() => _hole.FragmentCaptured += OnCaptured;
    public void Dispose()    => _hole.FragmentCaptured -= OnCaptured;

    private void OnCaptured(Vector3 _)
    {
        Score++;
        Changed?.Invoke(Score);
    }
}