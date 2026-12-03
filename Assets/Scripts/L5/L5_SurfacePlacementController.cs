using Meta.XR.MRUtilityKit;
using UnityEngine;

namespace LabXR.Lesson5
{
    /// <summary>
    /// Places one MRUK prefab on a TABLE surface, then falls back to FLOOR.
    /// Press the configured Touch-controller face button to reposition the same demo object.
    /// </summary>
    public sealed class L5_SurfacePlacementController : MonoBehaviour
    {
        [Header("MRUK placement routes")]
        [SerializeField] private FindSpawnPositions tablePlacement;
        [SerializeField] private FindSpawnPositions floorFallback;

        [Header("Quest reposition input")]
        [SerializeField] private OVRInput.Controller repositionController = OVRInput.Controller.LTouch;
        [SerializeField] private OVRInput.Button repositionButton = OVRInput.Button.Two;

        [Header("Surface status colors")]
        [SerializeField] private Color tableColor = new Color(0.10f, 0.82f, 0.88f, 1f);
        [SerializeField] private Color floorFallbackColor = new Color(1f, 0.48f, 0.08f, 1f);

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private MaterialPropertyBlock _propertyBlock;
        private bool _registered;
        private bool _isPlacing;

        private void Start()
        {
            if (MRUK.Instance == null)
            {
                Debug.LogError("[L5 Surface Placement] MRUK.Instance is unavailable; placement will not start.", this);
                return;
            }

            // MRUK invokes this immediately when room data has already loaded, or after it loads.
            MRUK.Instance.RegisterSceneLoadedCallback(PlaceOnBestSurface);
            _registered = true;
        }

        private void OnDestroy()
        {
            if (_registered && MRUK.Instance != null)
            {
                MRUK.Instance.SceneLoadedEvent.RemoveListener(PlaceOnBestSurface);
            }
        }

        private void Update()
        {
            if (OVRInput.GetDown(repositionButton, repositionController))
            {
                PlaceOnBestSurface();
            }
        }

        /// <summary>
        /// Clears the previous placement, tries TABLE first, then FLOOR, and keeps at most one instance.
        /// </summary>
        public void PlaceOnBestSurface()
        {
            if (_isPlacing)
            {
                return;
            }

            if (MRUK.Instance == null || tablePlacement == null || floorFallback == null)
            {
                Debug.LogWarning("[L5 Surface Placement] MRUK or placement references are missing.", this);
                return;
            }

            MRUKRoom room = MRUK.Instance.GetCurrentRoom();
            if (room == null)
            {
                Debug.LogWarning("[L5 Surface Placement] No current room is available yet.", this);
                return;
            }

            _isPlacing = true;
            try
            {
                tablePlacement.ClearSpawnedPrefabs();
                floorFallback.ClearSpawnedPrefabs();

                if (room.HasAllLabels(MRUKAnchor.SceneLabels.TABLE))
                {
                    tablePlacement.StartSpawn(room);
                    if (ApplySurfaceStatus(tablePlacement, tableColor, "TABLE"))
                    {
                        return;
                    }

                    Debug.LogWarning("[L5 Surface Placement] A TABLE anchor exists, but MRUK found no valid spawn point on it; trying FLOOR.", this);
                }
                else
                {
                    Debug.Log("[L5 Surface Placement] No TABLE label in the loaded room; trying FLOOR.", this);
                }

                if (room.HasAllLabels(MRUKAnchor.SceneLabels.FLOOR))
                {
                    floorFallback.StartSpawn(room);
                    if (ApplySurfaceStatus(floorFallback, floorFallbackColor, "FLOOR FALLBACK"))
                    {
                        return;
                    }
                }

                Debug.LogWarning("[L5 Surface Placement] No valid TABLE or FLOOR spawn position was found. No object remains placed.", this);
            }
            finally
            {
                _isPlacing = false;
            }
        }

        private bool ApplySurfaceStatus(FindSpawnPositions placement, Color color, string surfaceName)
        {
            if (placement.SpawnedObjects.Count == 0)
            {
                return false;
            }

            GameObject placedObject = placement.SpawnedObjects[0];
            placedObject.name = surfaceName == "TABLE" ? "L5_PlacementCube_TABLE" : "L5_PlacementCube_FLOOR_FALLBACK";

            Renderer targetRenderer = placedObject.GetComponentInChildren<Renderer>();
            if (targetRenderer != null)
            {
                _propertyBlock ??= new MaterialPropertyBlock();
                targetRenderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetColor(BaseColorId, color);
                targetRenderer.SetPropertyBlock(_propertyBlock);
            }

            Debug.Log($"[L5 Surface Placement] Placed {placedObject.name} on {surfaceName} at {placedObject.transform.position}.", this);
            return true;
        }
    }
}
