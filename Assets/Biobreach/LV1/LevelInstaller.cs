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
            Container.Bind<CalistoAudio>().AsSingle();
            Container.Bind<Inventory>().AsSingle();
            Container.Bind<LevelRoute>().AsSingle();
            Container.Bind<SupplyPool>().AsSingle();
            Container.Bind<EnemyPool>().AsSingle();
            Container.Bind<BeamSystem>().AsSingle();
            Container.Bind<Mission>().AsSingle();
            Container.Bind<SessionMenu>().AsSingle();
            Container.BindInterfacesTo<LevelLoop>().AsSingle();
        }
    }

    // Порядок симуляции фиксирован независимо от порядка объектов сцены.
    public sealed class LevelLoop : IInitializable, ITickable, System.IDisposable
    {
        readonly SessionMenu menu;
        readonly Augments aug;
        readonly Mission game;
        readonly CalistoAudio audio;
        readonly BeamSystem beams;
        readonly LevelRoute route;
        readonly SupplyPool loot;
        public LevelLoop(SessionMenu menu, CalistoAudio audio, Augments aug,Mission game, BeamSystem beams, LevelRoute route, SupplyPool loot)
        {
            this.menu=menu; this.audio=audio; this.aug=aug; this.game=game; this.beams=beams; this.route=route; this.loot=loot;
        }
        public void Initialize()
        {
            aug.Setup(); beams.PrepareDeck(); StageGeometry.Prepare(aug.Map); route.Build(); beams.Setup(); loot.Setup(); game.Begin(); audio.Setup();
        }
        public void Tick()
        {
            if(menu.Handle()){beams.CancelGesture();return;}
            if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.F1))
            {
                beams.CancelGesture(); audio.Toggle(); return;
            }
            if(audio.Paused)return;
            game.Step();
            if(game.Stopped){beams.CancelGesture();menu.ShowResult();return;}
            aug.Step(); loot.Step();
            beams.Step(); audio.Step();
        }
        public void Dispose()
        {
            audio.Dispose(); aug.Dispose(); beams.Dispose(); Deck.Clear(); route.Clear(); Time.timeScale=1;
        }
    }
}
