using Meta.XR.MRUtilityKit;
using UnityEngine;

namespace LabXR.Lesson5
{
    /// <summary>
    /// Toggles the Lesson 5 MRUK EffectMesh visualization with the left Touch thumbstick click.
    /// </summary>
    public sealed class L5_EffectMeshToggle : MonoBehaviour
    {
        [SerializeField] private EffectMesh[] effectMeshes;
        [SerializeField] private bool visibleAtStartup = true;

        private bool _isVisible;

        private void Awake()
        {
            _isVisible = visibleAtStartup;
            ApplyVisibility();
        }

        private void Update()
        {
            if (OVRInput.GetDown(OVRInput.Button.PrimaryThumbstick, OVRInput.Controller.LTouch))
            {
                _isVisible = !_isVisible;
                ApplyVisibility();
                Debug.Log($"[L5_EffectMeshToggle] Room visualization {(_isVisible ? "shown" : "hidden")}.", this);
            }
        }

        private void ApplyVisibility()
        {
            if (effectMeshes == null)
            {
                return;
            }

            foreach (EffectMesh effectMesh in effectMeshes)
            {
                if (effectMesh != null)
                {
                    // Setting HideMesh also applies to meshes created later after the room-load event.
                    effectMesh.HideMesh = !_isVisible;
                }
            }
        }
    }
}
