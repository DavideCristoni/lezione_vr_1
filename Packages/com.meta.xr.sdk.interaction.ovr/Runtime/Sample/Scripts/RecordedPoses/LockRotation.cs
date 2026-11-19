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

using UnityEngine;

namespace Oculus.Interaction.Samples
{
    /// <summary>
    /// Forces the first child of this GameObject to maintain a fixed local rotation every frame.
    /// </summary>
    public class LockRotation : MonoBehaviour
    {
        [SerializeField]
        private Vector3 _lockedEulerRotation;

        private Quaternion _lockedQuaternionRotation;
        private Transform _firstChild;

        private void Start()
        {
            if (transform.childCount == 0) return;

            _firstChild = transform.GetChild(0);

            _lockedQuaternionRotation = Quaternion.Euler(_lockedEulerRotation);
        }

        private void LateUpdate()
        {
            if (_firstChild == null)
                return;

            _firstChild.localRotation = _lockedQuaternionRotation;
        }
    }
}
