using Zenject;

public class ProjectInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<LevelProgressService>().AsSingle();
        // позже сюда: SceneLoaderService, AudioSettingsService, IPointerInput и т. д.
    }
}