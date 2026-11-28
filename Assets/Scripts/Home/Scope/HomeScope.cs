using Cat.Character;
using Home.Service;
using Home.Starter;
using Home.State;
using Home.View;
using Root.Scope;
using Root.Starter;
using UnityEngine;
using Tutorial.Starter;
using Tutorial.State;
using VContainer;
using VContainer.Unity;

namespace Home.Scope
{
    public class HomeScope : SceneScope
    {
        [SerializeField] CharacterView _characterView;
        [SerializeField] HomeUiView _homeUiView;
        [SerializeField] ClosetUiView _closetUiView;
        [SerializeField] RedecorateUiView _redecorateUiView;
        [SerializeField] CameraView _cameraView;
        [SerializeField] IsoGridSettingsView _isoGridSettingsView;
        [SerializeField] RoomBackGroundView _roomBackGroundView;
        [SerializeField] FurnitureStowView _furnitureStowView;
        [SerializeField] OutfitChangeEffectView _outfitChangeEffectView;
        [SerializeField] FurniturePlaceEffectView _furniturePlaceEffectView;

        protected override void Configure(IContainerBuilder builder)
        {
            // View
            builder.RegisterInstance(_characterView);
            builder.RegisterComponent(_homeUiView);
            builder.RegisterComponent(_closetUiView);
            builder.RegisterComponent(_redecorateUiView);
            builder.RegisterComponent(_cameraView);
            builder.RegisterComponent(_isoGridSettingsView);
            builder.RegisterComponent(_roomBackGroundView);
            builder.RegisterComponent(_furnitureStowView);
            builder.RegisterComponent(_outfitChangeEffectView);
            builder.RegisterComponent(_furniturePlaceEffectView);

            // State
            builder.Register<HomeState>(Lifetime.Scoped);
            builder.Register<FurnitureAssetState>(Lifetime.Scoped);
            builder.Register<IsoGridState>(Lifetime.Scoped);
            builder.Register<ClosetTabState>(Lifetime.Scoped);
            builder.Register<RedecorateTabState>(Lifetime.Scoped);
            builder.Register<RoomBaseState>(Lifetime.Scoped);

            // Service
            builder.Register<HomeStateSetService>(Lifetime.Scoped);
            builder.Register<IsoGridService>(Lifetime.Scoped);
            builder.Register<FurniturePlacementService>(Lifetime.Scoped);
            builder.Register<ClosetTabService>(Lifetime.Scoped);
            builder.Register<RedecorateTabService>(Lifetime.Scoped);
            builder.Register<RoomBaseDefaultService>(Lifetime.Scoped);
            builder.Register<FurnitureStowService>(Lifetime.Scoped);
            builder.Register<GridPreviewService>(Lifetime.Scoped);

            // EntryPoint & Service
            // 本来であれば、EntryPointとなるServiceは、他のServiceなどから参照されるべきではない
            // Stateを通したデータの受け渡しであったり、中間Serviceを作るのが設計思想に合っている
            // ただ、今回は実装速度優先で一旦許容しておく
            builder.Register<IsoInputService>(Lifetime.Scoped).AsImplementedInterfaces().AsSelf();
            builder.Register<RedecorateTinyService>(Lifetime.Scoped).AsImplementedInterfaces().AsSelf();
            builder.Register<RedecorateCameraService>(Lifetime.Scoped).AsImplementedInterfaces().AsSelf();
            builder.Register<IsoDragService>(Lifetime.Scoped).AsImplementedInterfaces().AsSelf();

            // EntryPoint
            builder.RegisterEntryPoint<OutfitAssetStarter>();
            builder.RegisterEntryPoint<TutorialStarter>().WithParameter(TutorialId.Home);
            builder.RegisterEntryPoint<FurnitureAssetStarter>();
            builder.RegisterEntryPoint<IsoDraggableStarter>();
            builder.RegisterEntryPoint<ClosetScrollerService>();
            builder.RegisterEntryPoint<RedecorateScrollerService>();
            builder.RegisterEntryPoint<HomeViewService>();
            builder.RegisterEntryPoint<CharacterOutfitStarter>();
            builder.RegisterEntryPoint<IsoGridLoadService>();
            builder.RegisterEntryPoint<IsoGridSaveService>();
        }
    }
}
