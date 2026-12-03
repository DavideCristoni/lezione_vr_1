using Oculus.Interaction;
using UnityEngine;
using UnityEngine.Events;

namespace LabXR.Lesson5
{
    /// <summary>
    /// Controller-only task state for the Lesson 5 MR PowerCell station.
    /// Completion fires when the SnapInteractor begins selecting the configured dock.
    /// </summary>
    public sealed class L5_PowerCellTaskManager : MonoBehaviour
    {
        public enum TaskState { NotStarted, InProgress, Completed }

        [SerializeField] private GrabInteractable controllerGrabInteractable;
        [SerializeField] private SnapInteractor snapInteractor;
        [SerializeField] private SnapInteractable batteryDock;
        [SerializeField] private UnityEvent onInProgress = new UnityEvent();
        [SerializeField] private UnityEvent onCompleted = new UnityEvent();

        public TaskState CurrentState { get; private set; } = TaskState.NotStarted;
        public UnityEvent OnInProgress => onInProgress;
        public UnityEvent OnCompleted => onCompleted;

        private void OnEnable()
        {
            if (controllerGrabInteractable != null)
            {
                controllerGrabInteractable.WhenSelectingInteractorAdded.Action += HandleControllerGrabStarted;
            }

            if (snapInteractor != null)
            {
                snapInteractor.WhenInteractableSelected.Action += HandleSnapCompleted;
            }
        }

        private void OnDisable()
        {
            if (controllerGrabInteractable != null)
            {
                controllerGrabInteractable.WhenSelectingInteractorAdded.Action -= HandleControllerGrabStarted;
            }

            if (snapInteractor != null)
            {
                snapInteractor.WhenInteractableSelected.Action -= HandleSnapCompleted;
            }
        }

        private void HandleControllerGrabStarted(GrabInteractor interactor)
        {
            if (CurrentState != TaskState.NotStarted)
            {
                return;
            }

            CurrentState = TaskState.InProgress;
            onInProgress.Invoke();
        }

        private void HandleSnapCompleted(SnapInteractable interactable)
        {
            if (interactable != batteryDock || CurrentState == TaskState.Completed)
            {
                return;
            }

            if (CurrentState == TaskState.NotStarted)
            {
                CurrentState = TaskState.InProgress;
                onInProgress.Invoke();
            }

            CurrentState = TaskState.Completed;
            onCompleted.Invoke();
        }
    }
}
