using UnityEngine;

namespace DigitalLove.Game.UI.Console
{
    // Places a panel as part of the console: each time the panel's content opens, its root takes the
    // console's pose and sits just under the line the console shows (or under its whole frame when no
    // line is showing), and stays there (no following the head). The boot console is placed once at
    // the seat, so the panel lands under it.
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

        private void LateUpdate()
        {
            bool open = content.gameObject.activeInHierarchy;
            if (open && !wasOpen)
                Place();
            wasOpen = open;
        }

        private void Place()
        {
            Transform anchor = console.transform;
            Vector3 offset = fallbackOffset;
            if (console.TryGetShownBottom(out Vector3 bottom))
                offset = new Vector3(0f, anchor.InverseTransformPoint(bottom).y - gap - ContentTop, 0f);

            transform.SetPositionAndRotation(anchor.TransformPoint(offset), anchor.rotation);
        }

        // The panel's top edge above this root, in metres (the content is a scaled world-space canvas).
        private float ContentTop =>
            content.localPosition.y + content.rect.yMax * content.localScale.y;
    }
}
