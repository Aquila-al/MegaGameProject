using UnityEngine;
using Zenject;
using Biobreach.CreatureLab;
using Biobreach.Player;

namespace Biobreach.LV1
{
    public sealed class LevelInstaller : MonoInstaller
    {
        public LabSession world;
        public GameObject[] blaster;
        public Texture2D atlas,crateAtlas;
        public GameObject crate;
        public GameObject[] doors, targets;
        public Transform terrain;
        public Material[] paint;
        public AudioClip[] audioClips;
        public override void InstallBindings()
        {
            world.BeginLevel();
            Container.BindInstance(this);
            Container.BindInstance(world);
            Container.BindInstance(world.player);
            Container.BindInstance(world.playerBody.GetComponent<PlayerMovement>());
            Container.BindInstance(world.playerBody.GetComponent<PlayerInputReader>());
            Container.Bind<Augments>().AsSingle();
            Container.Bind<Inventory>().AsSingle();
            Container.Bind<LevelRoute>().AsSingle();
            Container.Bind<SupplyPool>().AsSingle();
            Container.Bind<EnemyPool>().AsSingle();
            Container.Bind<BeamSystem>().AsSingle();
            Container.Bind<Mission>().AsSingle();
            Container.BindInterfacesTo<LevelLoop>().AsSingle();
        }
    }

    // Порядок симуляции фиксирован независимо от порядка объектов сцены.
    public sealed class LevelLoop : IInitializable, ITickable, System.IDisposable
    {
        readonly Augments aug;
        readonly Mission game;
        readonly BeamSystem beams;
        readonly LevelRoute route;
        readonly SupplyPool loot;
        public LevelLoop(Augments aug,Mission game, BeamSystem beams, LevelRoute route, SupplyPool loot)
        {
            this.aug=aug; this.game=game; this.beams=beams; this.route=route; this.loot=loot;
        }
        public void Initialize()
        {
            aug.Setup(); beams.PrepareDeck(); StageGeometry.Prepare(aug.Map); route.Build(); beams.Setup(); loot.Setup(); game.Begin();
        }
        public void Tick()
        {
            game.Step();
            if(game.Stopped)return;
            aug.Step(); loot.Step();
            beams.Step();
        }
        public void Dispose()
        {
            aug.Dispose(); beams.Dispose(); Deck.Clear(); route.Clear(); Time.timeScale=1;
        }
    }
}
