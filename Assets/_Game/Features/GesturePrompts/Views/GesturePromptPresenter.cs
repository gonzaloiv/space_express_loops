using System;
using DigitalLove.DataAccess;
using DigitalLove.Game.PuzzleSelection;
using DigitalLove.Game.SpaceShaping;
using Reflex.Attributes;
using UnityEngine;

namespace DigitalLove.Game.GesturePrompts
{
    // Decides when a prompt is earned: shows it only while the gesture is unlearned and keeps it
    // beside its subject until the player acts, never on a timer. The recorder persists the learn.
    public class GesturePromptPresenter : MonoBehaviour
    {
        private static readonly int KindCount = Enum.GetValues(typeof(GestureKind)).Length;

        [SerializeField] private GesturePromptPool pool;
        [SerializeField] private GesturePromptContent scale;
        [SerializeField] private GesturePromptContent scaleHold;
        [SerializeField] private GesturePromptContent scaleRelease;
        [SerializeField] private GesturePromptContent enter;
        [SerializeField] private GesturePromptContent move;
        [SerializeField] private GesturePromptContent exit;
        [SerializeField] private GesturePromptContent spend;
        [SerializeField] private GesturePromptContent stars;
        [SerializeField] private GesturePromptContent goal;
        [SerializeField] private SpaceShapingController controller;
        [SerializeField] private SpaceShapingView shapingView;
        [SerializeField] private PuzzleMapView mapView;
        [SerializeField] private Vector3 scaleOffset = new(0.14f, 0.14f, 0f);
        [SerializeField] private Vector3 moveOffset = new(-0.14f, 0.14f, 0f);
        [SerializeField] private Vector3 enterOffset = new(0.14f, 0.14f, 0f);
        [SerializeField] private Vector3 exitOffset = new(0f, 0.25f, 0f);
        [SerializeField] private Vector3 spendOffset = new(-0.16f, 0.14f, 0f);
        [SerializeField] private Vector3 starsOffset = new(-0.16f, 0.02f, 0f);
        [SerializeField] private Vector3 goalOffset = new(0f, 0.16f, 0f);

        [Inject] private MemoryDataClient memoryDataClient;

        private readonly PinchLesson lesson = new();
        private readonly PinchSteps pinchSteps = new();
        private PinchSteps.Step shownStep = PinchSteps.Step.Pinch;

        public bool SpendShown => lesson.SpendShown;

        // The middle of the entropy post on the grid's meter edge, where Spend and Stars point and sit.
        private Vector3 MeterPost =>
            shapingView.transform.TransformPoint(
                shapingView.FieldCentre + FieldFrame.OnMeterEdge(shapingView.FieldHalf, 0f, 0f));

        public void Show(GestureKind kind)
        {
            if (IsLearned(kind))
                return;

            ShowAlways(kind);
        }

        public void ShowAlways(GestureKind kind)
        {
            if (pool.IsShowing(kind))
                return;

            pool.Show(Content(kind), Position(kind), Facing(kind), Subject(kind));
            if (kind == GestureKind.Spend)
                lesson.MarkSpendShown();
            if (kind == GestureKind.Scale)
            {
                pinchSteps.Reset();
                shownStep = PinchSteps.Step.Pinch;
            }
        }

        // Exit, Stars and a Spend already up close on the player's edit. A Spend this pinch queues
        // appears later, so the same pinch never closes it.
        public void PinchCommitted(bool canFail)
        {
            for (int i = 0; i < KindCount; i++)
            {
                GestureKind kind = (GestureKind)i;
                if (PinchLesson.ClosesOnPinch(kind))
                    pool.Close(kind);
            }

            lesson.PinchCommitted(canFail);
        }

        public void HideAll()
        {
            lesson.Reset();
            pinchSteps.Reset();
            shownStep = PinchSteps.Step.Pinch;
            pool.HideAll();
        }

        private void LateUpdate()
        {
            bool spendHeld = false;
            for (int i = 0; i < KindCount; i++)
            {
                GestureKind kind = (GestureKind)i;
                if (!pool.IsShowing(kind))
                    continue;

                pool.Move(kind, Position(kind), Facing(kind), Subject(kind));
                spendHeld |= PinchLesson.HoldsSpend(kind);
            }

            if (pool.IsShowing(GestureKind.Scale))
                ApplyPinchStep();

            if (lesson.TakeSpend(spendHeld))
                Show(GestureKind.Spend);
        }

        private void ApplyPinchStep()
        {
            PinchSteps.Step step = pinchSteps.Update(controller.PathArrives, Time.unscaledTime);
            if (step == shownStep)
                return;

            shownStep = step;
            if (step == PinchSteps.Step.Closed)
            {
                pool.Close(GestureKind.Scale);
                return;
            }

            GesturePromptContent content = StepContent(step);
            if (content != null)
                pool.Replace(content);
        }

        private GesturePromptContent StepContent(PinchSteps.Step step)
        {
            switch (step)
            {
                case PinchSteps.Step.Hold:
                    return scaleHold;
                case PinchSteps.Step.LetGo:
                    return scaleRelease;
                case PinchSteps.Step.Pinch:
                    return scale;
                default:
                    return null;
            }
        }

        private bool IsLearned(GestureKind kind)
        {
            PlayerData playerData = memoryDataClient.Get<PlayerData>();
            return playerData != null && GestureLearning.IsLearned(playerData, kind);
        }

        private Vector3 Position(GestureKind kind)
        {
            switch (kind)
            {
                case GestureKind.Scale:
                    return shapingView.CubePosition + FieldOffset(scaleOffset);
                case GestureKind.Move:
                    return shapingView.CubePosition + FieldOffset(moveOffset);
                case GestureKind.Exit:
                    return shapingView.CubePosition + FieldOffset(exitOffset);
                case GestureKind.Spend:
                    return MeterPost + FieldOffset(spendOffset);
                case GestureKind.Stars:
                    return MeterPost + FieldOffset(starsOffset);
                case GestureKind.Goal:
                    return shapingView.DestinationPosition + FieldOffset(goalOffset);
                default:
                    return mapView.SelectionCubePosition + MapOffset(enterOffset);
            }
        }

        // Spend and Stars stand upright beside the meter post (perpendicular to the floor), turned with
        // the field so they face the seat however the field is yawed.
        private Quaternion? Facing(GestureKind kind)
        {
            if (kind != GestureKind.Spend && kind != GestureKind.Stars)
                return null;

            return shapingView.transform.rotation;
        }

        private Vector3 FieldOffset(Vector3 offset) => shapingView.transform.TransformVector(offset);

        private Vector3 MapOffset(Vector3 offset) => mapView.transform.TransformVector(offset);

        private Vector3? Subject(GestureKind kind)
        {
            switch (kind)
            {
                case GestureKind.Scale:
                case GestureKind.Move:
                    return shapingView.CubePosition;
                case GestureKind.Enter:
                    return mapView.SelectionCubePosition;
                case GestureKind.Spend:
                case GestureKind.Stars:
                    return MeterPost;
                case GestureKind.Goal:
                    return shapingView.DestinationPosition;
                default:
                    return null;
            }
        }

        private GesturePromptContent Content(GestureKind kind)
        {
            switch (kind)
            {
                case GestureKind.Scale:
                    return scale;
                case GestureKind.Enter:
                    return enter;
                case GestureKind.Exit:
                    return exit;
                case GestureKind.Spend:
                    return spend;
                case GestureKind.Stars:
                    return stars;
                case GestureKind.Goal:
                    return goal;
                default:
                    return move;
            }
        }
    }
}
