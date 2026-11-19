/*
 * Copyright (c) Meta Platforms, Inc. and affiliates.
 * All rights reserved.
 *
 * Licensed under the Oculus SDK License Agreement (the "License");
 * you may not use the Oculus SDK except in compliance with the License,
 * which is provided at the time of installation or download, or which
 * otherwise accompanies this software in either electronic or hard copy form.
 *
 * You may obtain a copy of the License at
 *
 * https://developer.oculus.com/licenses/oculussdk/
 *
 * Unless required by applicable law or agreed to in writing, the Oculus SDK
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System.Collections.Generic;
using UnityEngine;

namespace Oculus.Interaction.Samples
{
    /// <summary>
    /// Moves the first child of the GameObject in a loop, synchronized with an Animator found in a child.
    /// Supports any number of position transitions, each with configurable start/end local positions and time range.
    /// All transitions use smooth ease-in/ease-out (SmoothStep) interpolation.
    /// </summary>
    public class AnimatedModelMover : MonoBehaviour
    {
        /// <summary>
        /// A transition that can be applied over a subset of the animation timeline.
        /// </summary>
        [System.Serializable]
        public class PositionTransition
        {
            public bool enabled = true;
            public Vector3 startLocalPosition;
            public Vector3 endLocalPosition;

            /// <summary>
            /// A specific normalized time position within the animation in which to start the transition.
            /// </summary>
            [Range(0f, 1f)]
            public float timeStart = 0f;

            /// <summary>
            /// A specific normalized time position within the animation in which to end the transition.
            /// </summary>
            [Range(0f, 1f)]
            public float timeEnd = 1f;
        }

        [Header("Transitions")]
        [SerializeField]
        private List<PositionTransition> _transitions = new List<PositionTransition>();

        private Animator _animator;
        private Transform _targetChild;
        private float _animationLength = 1f;

        private void Start()
        {
            _animator = GetComponentInChildren<Animator>();

            if (_animator == null)
            {
                Debug.LogWarning("[AnimatedModelMover] No Animator found in children.", this);
            }
            else
            {
                var clips = _animator.runtimeAnimatorController?.animationClips;
                if (clips != null && clips.Length > 0 && clips[0].length > 0)
                {
                    _animationLength = clips[0].length;
                }
            }

            if (transform.childCount > 0)
            {
                _targetChild = transform.GetChild(0);
            }
            else
            {
                Debug.LogWarning("[AnimatedModelMover] No child found to move.", this);
            }
        }

        private void LateUpdate()
        {
            if (_targetChild == null || _transitions == null || _transitions.Count == 0)
                return;

            // Get the current normalized time position within the animation.
            float normalizedTime = GetNormalizedTime();
            Vector3 resultPosition = _targetChild.localPosition;
            bool positionSet = false;
            int count = _transitions.Count;

            for (int i = 0; i < count; i++)
            {
                var transition = _transitions[i];
                if (!transition.enabled) continue;
                if (transition.timeEnd <= transition.timeStart) continue;

                // Apply transition if animation is within the time range of it.
                if (normalizedTime >= transition.timeStart && normalizedTime <= transition.timeEnd)
                {
                    float range = transition.timeEnd - transition.timeStart;
                    float timeLocalToTransition = (normalizedTime - transition.timeStart) / range;
                    float smoothTransitionTime = Mathf.SmoothStep(0f, 1f, timeLocalToTransition);
                    resultPosition =
                        Vector3.Lerp(transition.startLocalPosition, transition.endLocalPosition, smoothTransitionTime);
                    positionSet = true;

                    break;
                }
            }

            if (positionSet)
            {
                _targetChild.localPosition = resultPosition;
            }
        }

        /// <summary>
        /// Gets the current time position within the animation as a normalized value where zero is
        /// the beginning and one is the end.
        /// </summary>
        /// <returns>The normalized time position.</returns>
        private float GetNormalizedTime()
        {
            // If we don't have a running animator, calculate the normalized time from application
            // run time.
            if (_animator == null || !_animator.isActiveAndEnabled)
                return (Time.time % _animationLength) / _animationLength;

            // Otherwise calculated from the animator directly.
            var stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.normalizedTime % 1f;
        }
    }
}
