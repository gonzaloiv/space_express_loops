using System;
using UnityEngine;
using DigitalLove.Game.Spatial;

namespace DigitalLove.Game.SpaceShaping.Cube
{
    public class CubeView : MonoBehaviour
    {
        [SerializeField] private float falloff = 0.5f;
        [SerializeField] private float contentInsetFraction = 0.05f;
        [Tooltip("Extra volume around the content, as a fraction of its half-size, where a pinch still scales instead of grabbing the frame.")]
        [SerializeField] private float scaleMarginFraction = 0.25f;
        [Tooltip("How far the hands may stray before a scale under way freezes, over the content's half size.")]
        [SerializeField, Min(0f)] private float scaleReachFraction = 2f;
        [SerializeField] private float throbAmount = 0.5f;
        [SerializeField] private Transform contentVisual;
        [SerializeField] private CubeGrabListener listener;
        [SerializeField] private CubeVoice voice;

        private float scale = 1f;
        private bool scaling;
        private ZoneConditions conditions;

        public SpaceZone Zone => new(Centre, Size * 0.5f, scale, falloff);

        public Vector3 Centre => transform.localPosition;

        public Vector3 Size => transform.localScale;

        public float Scale => scale;

        public bool IsScaling => scaling;

        public bool IsHeld => listener.IsHeld;

        public bool CanMove => conditions.Translatable;

        public bool CanResize => conditions.Resizable;

        public event Action Moved
        {
            add => listener.MoveCompleted += value;
            remove => listener.MoveCompleted -= value;
        }

        public event Action MoveEnded
        {
            add => listener.MoveEnded += value;
            remove => listener.MoveEnded -= value;
        }

        public event Action<int> OutOfBoundsAt
        {
            add => listener.OutOfBoundsAt += value;
            remove => listener.OutOfBoundsAt -= value;
        }

        public Vector3 ConstrainMove(Vector3 centre) =>
            conditions.ClampToMoveArea(
                conditions.Planar ? new Vector3(centre.x, Centre.y, centre.z) : centre);

        public CubeMoveRefusal MoveRefusal => listener.MoveRefusal;

        public Color Danger => listener.Danger;

        // Allowed, or the endpoint index the candidate frame would swallow.
        public ZonePlacement CanPlace(Vector3 centre, Vector3 size)
        {
            if (conditions.IgnoresEndpoints || conditions.Endpoints == null)
                return ZonePlacement.Ok();

            SpaceZone candidate = new(centre, size * 0.5f, scale, falloff);
            for (int i = 0; i < conditions.Endpoints.Count; i++)
            {
                if (candidate.Contains(conditions.Endpoints[i]))
                    return ZonePlacement.BlockedBy(i);
            }

            return ZonePlacement.Ok();
        }

        // The content's share of the frame. Proportional, so the fill tracks any cube size; the old
        // absolute floor blew small cubes past the frame.
        private float ContentFraction => Mathf.Clamp(1f - contentInsetFraction, 0.01f, 1f);

        private Vector3 ContentSize => Size * ContentFraction;

        public Vector3 ToLocal(Vector3 world)
        {
            Transform parent = transform.parent;
            return parent != null ? parent.InverseTransformPoint(world) : world;
        }

        // Where a two-hand scale can start.
        public bool ScaleContains(Vector3 world) => ContentContains(world, scaleMarginFraction);

        // Where a scale under way keeps following the hands.
        public bool ScaleReaches(Vector3 world) => ContentContains(world, scaleReachFraction);

        // The frame itself, no margin: where a one-hand pinch can pick the cube up.
        public bool FrameContains(Vector3 world) => Contains(world, Size * 0.5f);

        private bool ContentContains(Vector3 world, float margin) =>
            Contains(world, ContentSize * 0.5f * (1f + Mathf.Max(margin, 0f)));

        private bool Contains(Vector3 world, Vector3 half) =>
            SpaceZone.BoxContains(ToLocal(world), Centre, half);

        private void Awake() => ApplyContentVisual();

        private void OnValidate()
        {
            if (contentVisual != null)
                ApplyContentVisual();
        }

        public void SetFrame(Vector3 centre, Vector3 size)
        {
            transform.localPosition = centre;
            transform.localScale = size;
            ApplyContentVisual();
        }

        public void Place(Vector3 centre, Vector3 size, float value)
        {
            gameObject.SetActive(true);
            listener.DropGesture();
            ResetScale();
            SetFrame(centre, size);
            SetFalloff(value);
            listener.ClearMoveRefusal();
        }

        public void SetConditions(ZoneConditions value) => conditions = value;

        public void SetFalloff(float value) => falloff = Mathf.Max(value, 0f);

        public void SetStrain(float value) => voice.SetStrain(value);

        public void SetScale(float value)
        {
            scale = Mathf.Max(value, 0.01f);
            ApplyContentVisual();
        }

        public void SetScaleEnvelope(float min, float max) => listener.SetScaleEnvelope(min, max);

        public void SetPrediction(ZoneVerdict verdict) => listener.SetPrediction(verdict);

        public void ClearPrediction() => listener.ClearPrediction();

        public event Action<ZoneRefusal> Refused
        {
            add => listener.Refused += value;
            remove => listener.Refused -= value;
        }

        public void Refuse(ZoneRefusal reason) => listener.Refuse(reason);

        public void SetInputLocked(bool value) => listener.SetLocked(value);

        public void ReleaseHands() => listener.ReleaseHands();

        // Lets go of any hand before hiding: a cube hidden mid-grab never takes a hand again.
        public void Hide()
        {
            listener.ReleaseHands();
            gameObject.SetActive(false);
        }

        public void SetDormant(bool value) => listener.SetDormant(value);

        public void SetScaling(bool value)
        {
            if (scaling == value)
                return;

            scaling = value;
            ApplyContentVisual();
        }

        public void ResetScale()
        {
            scale = 1f;
            scaling = false;
            ApplyContentVisual();
        }

        private void ApplyContentVisual()
        {
            float visualScale = scaling ? scale : 1f;
            float throb = 1f + Mathf.Abs(visualScale - 1f) * throbAmount * 0.25f;
            float fill = ContentFraction * visualScale * throb;
            contentVisual.localScale = Vector3.one * Mathf.Clamp(fill, 0.01f, ContentFraction);
        }
    }
}
