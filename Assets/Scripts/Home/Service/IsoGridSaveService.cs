using System;
using System.Linq;
using Home.State;
using Root.Manager;
using Root.Service;
using Root.State;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Home.Service
{
    /// IsoGridの状態をUserStateとPlayerPrefsに保存するサービス
    public class IsoGridSaveService : IStartable, IDisposable
    {
        readonly HomeState _homeState;
        readonly IsoGridState _isoGridState;
        readonly UserState _userState;
        readonly PlayerPrefsService _playerPrefsService;
        readonly RoomBaseState _roomBaseState;
        readonly AppLifecycleManager _appLifecycleManager;
        readonly IsoDragService _isoDragService;

        [Inject]
        public IsoGridSaveService(
            HomeState homeState,
            IsoGridState isoGridState,
            UserState userState,
            PlayerPrefsService playerPrefsService,
            RoomBaseState roomBaseState,
            AppLifecycleManager appLifecycleManager,
            IsoDragService isoDragService)
        {
            _homeState = homeState;
            _isoGridState = isoGridState;
            _userState = userState;
            _playerPrefsService = playerPrefsService;
            _roomBaseState = roomBaseState;
            _appLifecycleManager = appLifecycleManager;
            _isoDragService = isoDragService;
        }

        public void Start()
        {
            _homeState.OnStateChange.AddListener(OnStateChange);
            _appLifecycleManager.Suspending += OnSuspending;
        }

        public void Dispose()
        {
            _homeState.OnStateChange.RemoveListener(OnStateChange);
            // アプリ終了時は Root 側が先に破棄されていることがある
            if (_appLifecycleManager != null)
            {
                _appLifecycleManager.Suspending -= OnSuspending;
            }
        }

        void OnSuspending()
        {
            if (_homeState.Current == HomeState.State.Redecorate)
            {
                _isoDragService.CancelActiveDrag();
                Save();
            }
        }

        void OnStateChange(HomeState.State previous, HomeState.State current)
        {
            if (previous == HomeState.State.Redecorate && current != HomeState.State.Redecorate)
            {
                Save();
            }
        }

        void Save()
        {
            var fragmentedGrids = _isoGridState.FragmentedGrids
                .Select(parent => new FragmentedGridSaveEntry
                {
                    ParentUserFurnitureId = parent.Key.ParentUserFurnitureId,
                    GridIndex = parent.Key.GridIndex,
                    ObjectPositions = ToSaveEntries(parent.Value.ObjectPositions),
                })
                .ToArray();

            var saveData = new IsoGridSaveData
            {
                Floor = new GridSaveEntry { ObjectPositions = ToSaveEntries(_isoGridState.Floor.ObjectPositions) },
                LeftWall = new GridSaveEntry { ObjectPositions = ToSaveEntries(_isoGridState.LeftWall.ObjectPositions) },
                RightWall = new GridSaveEntry { ObjectPositions = ToSaveEntries(_isoGridState.RightWall.ObjectPositions) },
                FragmentedGrids = fragmentedGrids,
                BaseUserFurnitureId = _roomBaseState.PlacedBaseUserFurnitureId,
            };

            // UserStateに保存
            _userState.IsoGridSaveData = saveData;

            // PlayerPrefsに保存
            _playerPrefsService.Save(PlayerPrefsKey.IsoGrid, saveData);

            Debug.Log($"IsoGridSaveService: Saved Floor={saveData.Floor.ObjectPositions.Length}, LeftWall={saveData.LeftWall.ObjectPositions.Length}, RightWall={saveData.RightWall.ObjectPositions.Length}, FragmentedGrids={fragmentedGrids.Length}, Base={saveData.BaseUserFurnitureId}");
        }

        static ObjectPlacementSaveEntry[] ToSaveEntries(System.Collections.Generic.Dictionary<int, ObjectPlacement> positions)
        {
            return positions
                .Select(kvp => new ObjectPlacementSaveEntry
                {
                    UserFurnitureId = kvp.Key,
                    X = kvp.Value.Position.x,
                    Y = kvp.Value.Position.y,
                    Depth = kvp.Value.Depth,
                })
                .ToArray();
        }
    }
}
