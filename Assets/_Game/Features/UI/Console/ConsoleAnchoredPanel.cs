using UnityEngine;

namespace DigitalLove.Game.UI.Console
{
    // Places a panel as part of the console: when the panel's content opens, it measures where to sit
    // in the console's space (just under the line the console shows, or under its whole frame when no
    // line is showing), then keeps that spot while open. Until the seat is placed the boot console
    // re-places itself in front of the head at each new line, so the panel moves with it.
    public class ConsoleAnchoredPanel : MonoBehaviour
    {
        [Tooltip("The console whose pose and shown line the panel follows.")]
        [SerializeField] private ConsoleScreen console;
        [Tooltip("The panel content whose opening places this root.")]
        [SerializeField] private RectTransform content;
        [Tooltip("Gap between the console's line and the panel's top edge (metres).")]
        [SerializeField, Min(0f)] private float gap = 0.02f;
        [Tooltip("Where this root sits in the console's space when no line is showing: below its frame.")]
        [SerializeField] private Vector3 fallbackOffset = new(0f, -0.235f, 0f);

        private bool wasOpen;
        private bool measured;
        private Vector3 offset;

        private void LateUpdate()
        {
            bool open = content.gameObject.activeInHierarchy;
            if (open && !wasOpen)
                measured = false;
            wasOpen = open;
            if (!open)
                return;

            Measure();
            Follow();
        }

        // Under the console's line once it shows characters; under its whole frame until then. A
        // later, longer line pushes the panel down; it never climbs back over the text.
        private void Measure()
        {
            if (!console.TryGetShownBottom(out Vector3 bottom))
            {
                if (!measured)
                    offset = fallbackOffset;
                return;
            }

            float lineBottom = console.transform.InverseTransformPoint(bottom).y;
            Vector3 underLine = new(0f, lineBottom - gap - ContentTop, 0f);
            offset = measured && offset.y <= underLine.y ? offset : underLine;
            measured = true;
        }

        private void Follow()
        {
            Transform anchor = console.transform;
            transform.SetPositionAndRotation(anchor.TransformPoint(offset), anchor.rotation);
        }

        // The panel's top edge above this root, in metres (the content is a scaled world-space canvas).
        private float ContentTop =>
            content.localPosition.y + content.rect.yMax * content.localScale.y;
    }
}
