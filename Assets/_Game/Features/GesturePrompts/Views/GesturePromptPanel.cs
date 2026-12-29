using System.Collections;
using DigitalLove.Localization;
using DigitalLove.UI.Behaviours;
using TMPro;
using UnityEngine;

namespace DigitalLove.Game.GesturePrompts
{
    // Reusable prompt: the art and caption come from the content asset, so one prototype
    // serves every gesture and a second instance can be up at the same time.
    public class GesturePromptPanel : MonoBehaviour
    {
        [SerializeField] private GesturePromptSource source;
        [SerializeField] private SpriteRenderer art;
        [SerializeField] private TMP_Text caption;
        [SerializeField] private LineRenderer leaderLine;
        [SerializeField] private Vector3 lineStart = new(0f, -2.56f, 0f);
        [Tooltip("Drawn tiled, so resizing it keeps the border and scanlines crisp.")]
        [SerializeField] private SpriteRenderer terminalFrame;
        [SerializeField] private LookAtCameraOnY billboard;
        [Header("Caption only (a prompt with no art)")]
        [Tooltip("The frame shrinks to the caption and centres on it.")]
        [SerializeField] private Vector3 captionOnlyFramePosition = new(0f, -3f, 0f);
        [Tooltip("The frame's size around the caption, in the frame's own units.")]
        [SerializeField] private Vector2 captionOnlyFrameSize = new(0.4f, 0.109f);
        [Tooltip("The leader leaves the shrunk frame's bottom edge.")]
        [SerializeField] private Vector3 captionOnlyLineStart = new(0f, -4.5f, 0f);
        [SerializeField, Min(0f)] private float bootSecs = 0.18f;
        [SerializeField, Min(0f)] private float closeSecs = 0.18f;

        private Vector3? fullScale;
        private Vector3? frameHomePosition;
        private Vector2? frameHomeSize;
        private Vector3? captionHomePosition;
        private float captionOverflow;
        private Vector3? subject;
        private GesturePromptContent content;
        private float nextFrameAt;
        private int frame;
        private bool closing;

        public bool IsShowing => isActiveAndEnabled;

        public bool IsFree => !isActiveAndEnabled;

        public GestureKind? Kind => content != null ? content.Kind : null;

        public void Show(
            GesturePromptContent value, Vector3 position, Quaternion? facing, Vector3? leaderSubject)
        {
            content = value;
            Place(position, facing);
            if (!facing.HasValue)
                billboard.LookAtCamera();
            Follow(leaderSubject);
            gameObject.SetActive(true);
        }

        public void Follow(Vector3? leaderSubject) => subject = leaderSubject;

        // A fixed facing holds the panel (Spend and Stars on the meter); without one it turns on Y to
        // face the player.
        public void Place(Vector3 position, Quaternion? facing)
        {
            transform.position = position;
            billboard.enabled = !facing.HasValue;
            if (facing.HasValue)
                transform.rotation = facing.Value;
        }

        public void Hide()
        {
            StopAllCoroutines();
            closing = false;
            content = null;
            subject = null;
            leaderLine.enabled = false;
            transform.localScale = FullScale;
            gameObject.SetActive(false);
        }

        public void Close()
        {
            if (closing || content == null)
                return;

            closing = true;
            StopAllCoroutines();
            StartCoroutine(CutOff());
        }

        // Swaps the content of a prompt already up, keeping its place and skipping the boot animation.
        public void Replace(GesturePromptContent value)
        {
            if (closing)
                return;

            content = value;
            frame = 0;
            nextFrameAt = Time.unscaledTime;
            ShowArt();
        }

        // Captured before the first boot flattens it, so every reuse restores the authored size.
        private Vector3 FullScale => fullScale ??= transform.localScale;

        private Vector3 FrameHomePosition => frameHomePosition ??= terminalFrame.transform.localPosition;

        private Vector2 FrameHomeSize => frameHomeSize ??= terminalFrame.size;

        private Vector3 CaptionHomePosition =>
            captionHomePosition ??= caption.rectTransform.localPosition;

        private bool HasArt => content != null && content.FrameCount > 0;

        private Vector3 LineStart =>
            (HasArt ? lineStart : captionOnlyLineStart) + Vector3.down * captionOverflow;

        private void OnEnable()
        {
            if (content == null)
            {
                gameObject.SetActive(false);
                return;
            }

            closing = false;
            frame = 0;
            nextFrameAt = Time.unscaledTime;
            source.Completed += OnGestureCompleted;
            ShowArt();
            transform.localScale = CrtTransition.Flat(FullScale);
            StartCoroutine(CrtTransition.Boot(transform, FullScale, bootSecs));
        }

        private void OnDisable() => source.Completed -= OnGestureCompleted;

        private void LateUpdate() => LayoutLeader();

        // The line leaves the panel's bottom edge and finds the subject wherever it is this frame.
        private void LayoutLeader()
        {
            if (content == null || !subject.HasValue)
            {
                leaderLine.enabled = false;
                return;
            }

            leaderLine.enabled = true;
            leaderLine.positionCount = 2;
            leaderLine.SetPosition(0, ToLine(transform.TransformPoint(LineStart)));
            leaderLine.SetPosition(1, ToLine(subject.Value));
        }

        private Vector3 ToLine(Vector3 worldPoint) =>
            leaderLine.transform.InverseTransformPoint(worldPoint);

        private void Update()
        {
            if (closing)
                return;

            if (content.FrameCount > 1 && Time.unscaledTime >= nextFrameAt)
                AdvanceFrame();
        }

        private void OnGestureCompleted(GestureKind completed)
        {
            if (content != null && completed == content.Kind)
                Close();
        }

        private void ShowArt()
        {
            string text = LocalizationUtil.GetValue(content.CaptionKey);
            caption.text = text;
            caption.gameObject.SetActive(!string.IsNullOrEmpty(text));
            captionOverflow = CaptionOverflow(text);

            FitFrame();
            AdvanceFrame();
        }

        // How far a caption that wraps past its box runs below it, in the panel's local units.
        private float CaptionOverflow(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0f;

            Rect box = caption.rectTransform.rect;
            float height = caption.GetPreferredValues(text, box.width, 0f).y;
            return Mathf.Max(0f, height - box.height);
        }

        // A prompt with no art drops the art's room, so the frame fits the caption alone. A caption
        // that wraps grows downward: its first line stays put, and the frame's bottom edge (and the
        // leader leaving it) moves down by the extra lines.
        private void FitFrame()
        {
            bool hasArt = HasArt;
            // Read both before resizing: a panel first used without art must still keep its full size.
            Vector3 homePosition = FrameHomePosition;
            Vector2 homeSize = FrameHomeSize;
            Vector3 drop = Vector3.down * (captionOverflow * 0.5f);
            caption.rectTransform.localPosition = CaptionHomePosition + drop;

            Transform frameTransform = terminalFrame.transform;
            frameTransform.localPosition = (hasArt ? homePosition : captionOnlyFramePosition) + drop;
            Vector2 size = hasArt ? homeSize : captionOnlyFrameSize;
            size.y += captionOverflow / frameTransform.localScale.y;
            terminalFrame.size = size;
        }

        private void AdvanceFrame()
        {
            nextFrameAt = Time.unscaledTime + content.FrameSecs;
            art.sprite = content.FrameAt(frame++);
        }

        private IEnumerator CutOff()
        {
            yield return CrtTransition.CutOff(transform, FullScale, closeSecs);
            Hide();
        }
    }
}