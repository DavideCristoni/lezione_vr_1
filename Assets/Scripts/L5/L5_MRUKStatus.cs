using System.Collections;
using Meta.XR.MRUtilityKit;
using UnityEngine;
using UnityEngine.Android;

namespace LabXR.Lesson5
{
    /// <summary>
    /// Reports MRUK scene-load completion and room/anchor counts for the Lesson 5 Quest test.
    /// It observes MRUK; it never requests Android permissions itself.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class L5_MRUKStatus : MonoBehaviour
    {
        private const string ScenePermission = "com.oculus.permission.USE_SCENE";

        [SerializeField, Min(5f)]
        private float startupTimeoutSeconds = 45f;

        private MRUK _mruk;
        private Coroutine _timeoutRoutine;
        private bool _sceneLoaded;

        private void OnEnable()
        {
            _mruk = GetComponent<MRUK>();
            if (_mruk == null)
            {
                Debug.LogError("[L5_MRUKStatus] MRUK component is missing from this GameObject.", this);
                enabled = false;
                return;
            }

            _mruk.RegisterSceneLoadedCallback(OnSceneLoaded);
            _mruk.RoomCreatedEvent.AddListener(OnRoomListChanged);
            _mruk.RoomUpdatedEvent.AddListener(OnRoomListChanged);
            _mruk.RoomRemovedEvent.AddListener(OnRoomListChanged);

            if (!_mruk.IsInitialized)
            {
                _timeoutRoutine = StartCoroutine(ReportIfSceneLoadTimesOut());
            }
        }

        private void OnDisable()
        {
            if (_mruk != null)
            {
                _mruk.SceneLoadedEvent.RemoveListener(OnSceneLoaded);
                _mruk.RoomCreatedEvent.RemoveListener(OnRoomListChanged);
                _mruk.RoomUpdatedEvent.RemoveListener(OnRoomListChanged);
                _mruk.RoomRemovedEvent.RemoveListener(OnRoomListChanged);
            }

            if (_timeoutRoutine != null)
            {
                StopCoroutine(_timeoutRoutine);
                _timeoutRoutine = null;
            }
        }

        private void OnSceneLoaded()
        {
            _sceneLoaded = true;
            if (_timeoutRoutine != null)
            {
                StopCoroutine(_timeoutRoutine);
                _timeoutRoutine = null;
            }

            ReportCounts("SceneLoadedEvent");
        }

        private void OnRoomListChanged(MRUKRoom room)
        {
            if (_sceneLoaded)
            {
                ReportCounts("RoomListChanged");
            }
        }

        private void ReportCounts(string source)
        {
            int roomCount = _mruk != null && _mruk.Rooms != null ? _mruk.Rooms.Count : 0;
            int anchorCount = 0;

            if (_mruk != null && _mruk.Rooms != null)
            {
                foreach (MRUKRoom room in _mruk.Rooms)
                {
                    if (room != null && room.Anchors != null)
                    {
                        anchorCount += room.Anchors.Count;
                    }
                }
            }

            if (roomCount == 0 || anchorCount == 0)
            {
                Debug.LogWarning($"[L5_MRUKStatus] {source} fired, but loaded data is empty: rooms={roomCount}, anchors={anchorCount}. Check the Quest Scene permission and room capture.", this);
            }
            else
            {
                Debug.Log($"[L5_MRUKStatus] {source}: scene model loaded; rooms={roomCount}, anchors={anchorCount}.", this);
            }
        }

        private IEnumerator ReportIfSceneLoadTimesOut()
        {
            yield return new WaitForSecondsRealtime(startupTimeoutSeconds);
            _timeoutRoutine = null;

            if (_sceneLoaded || _mruk == null)
            {
                yield break;
            }

            string reason = "MRUK has not raised SceneLoadedEvent";
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Permission.HasUserAuthorizedPermission(ScenePermission))
            {
                reason = $"Scene permission is not granted ({ScenePermission})";
            }
            else if (_mruk.Rooms == null || _mruk.Rooms.Count == 0)
            {
                reason = "Scene permission is granted, but MRUK has no room data; check that a room was captured and is available on this Quest";
            }
#endif
            Debug.LogWarning($"[L5_MRUKStatus] Timed out after {startupTimeoutSeconds:0}s: {reason}. Check MRUK's own Console messages for the underlying load result.", this);
        }
    }
}
