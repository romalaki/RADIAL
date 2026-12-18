using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<FragmentPool>().AsSingle();
        Container.Bind<ObstacleRegistry>().AsSingle();
        Container.Bind<LevelGenerator>().AsSingle();
        Container.BindInterfacesTo<LevelBuilder>().AsSingle();
        Container.Bind<GameFlow>().AsSingle();
        Container.Bind<Balloon>().FromComponentInHierarchy().AsSingle();
        Container.Bind<BlackHole>().FromComponentInHierarchy().AsSingle();
        Container.BindInterfacesAndSelfTo<ScoreService>().AsSingle();
    }
}