using System.Collections;
using Meta.XR.MRUtilityKit;
using Oculus.Interaction;
using UnityEngine;

namespace LabXR.Lesson5
{
    /// <summary>
    /// Spawns the isolated PowerCell station on a TABLE, falling back to FLOOR.
    /// Reposition with the configured Touch controller button; the task is reset by
    /// replacing the station prefab instance. Existing MRUK FindSpawnPositions objects
    /// from the Lesson 5.6 placement setup are reused.
    /// </summary>
    public sealed class L5_MRPowerCellStationController : MonoBehaviour
    {
        [Header("Reused MRUK placement routes")]
        [SerializeField] private FindSpawnPositions tablePlacement;
        [SerializeField] private FindSpawnPositions floorFallback;
        [SerializeField] private GameObject stationPrefab;

        [Header("Quest reposition input")]
        [SerializeField] private OVRInput.Controller repositionController = OVRInput.Controller.LTouch;
        [SerializeField] private OVRInput.Controller alternateRepositionController = OVRInput.Controller.RTouch;
        [SerializeField] private OVRInput.Button repositionButton = OVRInput.Button.Two;

        private MRUK _mruk;
        private GameObject _currentStation;
        private bool _registered;
        private bool _isPlacing;

        private void Start()
        {
            _mruk = MRUK.Instance;
            if (_mruk == null)
            {
                Debug.LogError("[L5 PowerCell Station] MRUK.Instance is unavailable; station placement cannot start.", this);
                return;
            }

            // This callback runs immediately if MRUK already loaded a room, or after it loads.
            _mruk.RegisterSceneLoadedCallback(PlaceOnBestSurface);
            _registered = true;
        }

        private void OnDestroy()
        {
            if (_registered && _mruk != null)
            {
                _mruk.SceneLoadedEvent.RemoveListener(PlaceOnBestSurface);
            }
        }

        private void Update()
        {
            if (OVRInput.GetDown(repositionButton, repositionController)
                || OVRInput.GetDown(repositionButton, alternateRepositionController))
            {
                RequestPlacement();
            }
        }

        /// <summary>
        /// Public for an optional UnityEvent; also used by the MRUK scene-loaded callback.
        /// </summary>
        public void PlaceOnBestSurface()
        {
            RequestPlacement();
        }

        private void RequestPlacement()
        {
            if (_isPlacing || tablePlacement == null || floorFallback == null || stationPrefab == null)
            {
                if (!_isPlacing)
                {
                    Debug.LogWarning("[L5 PowerCell Station] Assign both FindSpawnPositions routes and the station prefab.", this);
                }
                return;
            }

            if (_currentStation != null && IsInteractionBusy(_currentStation))
            {
                Debug.Log("[L5 PowerCell Station] Reposition skipped while the PowerCell is grabbed or snapping.", this);
                return;
            }

            bool hadPrevious = _currentStation != null;
            Vector3 previousPosition = hadPrevious ? _currentStation.transform.position : Vector3.zero;
            Quaternion previousRotation = hadPrevious ? _currentStation.transform.rotation : Quaternion.identity;

            _isPlacing = true;
            if (hadPrevious)
            {
                bool trackedByTable = IsTracked(tablePlacement, _currentStation);
                bool trackedByFloor = IsTracked(floorFallback, _currentStation);
                if (trackedByTable || trackedByFloor)
                {
                    tablePlacement.ClearSpawnedPrefabs();
                    floorFallback.ClearSpawnedPrefabs();
                }
                else
                {
                    Destroy(_currentStation);
                }

                _currentStation = null;
                StartCoroutine(PlaceAfterClear(hadPrevious, previousPosition, previousRotation));
                return;
            }

            bool placed = TryPlaceOnBestSurface();
            if (!placed)
            {
                Debug.LogWarning("[L5 PowerCell Station] No valid TABLE or FLOOR location was found.", this);
            }
            _isPlacing = false;
        }

        private IEnumerator PlaceAfterClear(bool hadPrevious, Vector3 previousPosition, Quaternion previousRotation)
        {
            // FindSpawnPositions destroys tracked instances with Destroy(), so wait for end-of-frame cleanup.
            yield return null;

            bool placed = TryPlaceOnBestSurface();
            if (!placed && hadPrevious)
            {
                _currentStation = Instantiate(stationPrefab, previousPosition, previousRotation, transform);
                _currentStation.name = "L5_MRPowerCellStation_RESTORED";
                Debug.LogWarning("[L5 PowerCell Station] No new valid surface was found; restored the previous station position. The task state has reset.", this);
            }

            _isPlacing = false;
        }

        private bool TryPlaceOnBestSurface()
        {
            if (MRUK.Instance == null)
            {
                Debug.LogWarning("[L5 PowerCell Station] MRUK is unavailable.", this);
                return false;
            }

            MRUKRoom room = MRUK.Instance.GetCurrentRoom();
            if (room == null)
            {
                Debug.LogWarning("[L5 PowerCell Station] No loaded current room is available.", this);
                return false;
            }

            tablePlacement.ClearSpawnedPrefabs();
            floorFallback.ClearSpawnedPrefabs();

            if (room.HasAllLabels(MRUKAnchor.SceneLabels.TABLE))
            {
                tablePlacement.StartSpawn(room);
                if (AdoptSpawnedStation(tablePlacement, "TABLE"))
                {
                    return true;
                }

                Debug.LogWarning("[L5 PowerCell Station] TABLE anchors exist, but no location fits the whole station; trying FLOOR.", this);
            }
            else
            {
                Debug.Log("[L5 PowerCell Station] No TABLE anchor is available; trying FLOOR.", this);
            }

            if (room.HasAllLabels(MRUKAnchor.SceneLabels.FLOOR))
            {
                floorFallback.StartSpawn(room);
                if (AdoptSpawnedStation(floorFallback, "FLOOR_FALLBACK"))
                {
                    return true;
                }
            }

            return false;
        }

        private bool AdoptSpawnedStation(FindSpawnPositions placement, string surface)
        {
            if (placement.SpawnedObjects.Count == 0)
            {
                return false;
            }

            _currentStation = placement.SpawnedObjects[0];
            _currentStation.name = "L5_MRPowerCellStation_" + surface;
            _currentStation.transform.SetParent(transform, true);
            Debug.Log("[L5 PowerCell Station] Placed on " + surface + " at " + _currentStation.transform.position + ".", this);
            return true;
        }

        private static bool IsTracked(FindSpawnPositions placement, GameObject station)
        {
            foreach (GameObject spawned in placement.SpawnedObjects)
            {
                if (spawned == station)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsInteractionBusy(GameObject station)
        {
            // Inspect the controller GrabInteractable specifically. Grabbable.SelectingPointsCount
            // also includes the SnapInteractor's pointer events while the cell is docked.
            GrabInteractable controllerGrab = station.GetComponentInChildren<GrabInteractable>(true);
            if (controllerGrab != null)
            {
                foreach (IInteractorView selectingInteractor in controllerGrab.SelectingInteractorViews)
                {
                    return true;
                }
            }

            SnapInteractor snapInteractor = station.GetComponentInChildren<SnapInteractor>(true);
            L5_PowerCellTaskManager taskManager = station.GetComponentInChildren<L5_PowerCellTaskManager>(true);
            bool taskCompleted = taskManager != null
                && taskManager.CurrentState == L5_PowerCellTaskManager.TaskState.Completed;

            // A completed snap remains selected until the user grabs the cell again.
            // Allow repositioning in that settled state, but block a pending/active snap.
            if (taskCompleted || snapInteractor == null)
            {
                return false;
            }

            return snapInteractor.HasCandidate || snapInteractor.HasSelectedInteractable;
        }
    }
}
