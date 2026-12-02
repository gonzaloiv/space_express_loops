using UnityEngine;

namespace DigitalLove.Game.UI.Console
{
    // Places a panel as part of the console: each time the panel's content opens, its root takes the
    // console's pose plus an offset in the console's own space, and stays there (no following the
    // head). The boot console is placed once at the seat, so the panel lands under it.
    public class ConsoleAnchoredPanel : MonoBehaviour
    {
        [Tooltip("The console's placed root: the transform that follows the head to its spot.")]
        [SerializeField] private Transform console;
        [Tooltip("The panel content whose opening places this root.")]
        [SerializeField] private GameObject content;
        [Tooltip("Where this root sits in the console's space (metres): below the console's frame.")]
        [SerializeField] private Vector3 offset = new(0f, -0.235f, 0f);

        private bool wasOpen;

        private void LateUpdate()
        {
            bool open = content.activeInHierarchy;
            if (open && !wasOpen)
                Place();
            wasOpen = open;
        }

        private void Place() =>
            transform.SetPositionAndRotation(console.TransformPoint(offset), console.rotation);
    }
}
