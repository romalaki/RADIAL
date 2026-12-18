using UnityEngine;
using Zenject;

[CreateAssetMenu(menuName = "Installers/GameConfigInstaller")]
public class GameConfigInstaller : ScriptableObjectInstaller<GameConfigInstaller>
{
    [SerializeField] private LevelDatabase _levelDatabase;

    public override void InstallBindings()
    {
        Container.BindInstance(_levelDatabase);
    }
}