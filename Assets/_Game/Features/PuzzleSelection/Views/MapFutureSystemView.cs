using DigitalLove.Localization;
using TMPro;
using UnityEngine;

namespace DigitalLove.Game.PuzzleSelection
{
    // The next chapter's slot before it exists: an authored dim cluster and title placed on the map
    // arc. It is not a job and has no puzzle data.
    public class MapFutureSystemView : MonoBehaviour
    {
        private const string TableName = "Levels";

        [SerializeField] private GameObject nodes;
        [SerializeField] private TMP_Text title;
        [Tooltip("Radius of the authored cluster at its own scale; the slot scales it to the slot's radius.")]
        [SerializeField, Min(0.01f)] private float authoredRadius = 1f;
        [SerializeField, Min(0f)] private float titleLift = 0.14f;
        [SerializeField] private string titleKey = "run_ending_unmapped_title";

        private void Awake() => Hide();

        public void Show(FutureSystem system)
        {
            if (!system.Has)
                return;

            nodes.SetActive(true);
            nodes.transform.localPosition = system.Centre;
            nodes.transform.localScale = Vector3.one * (system.Radius / authoredRadius);
            title.text = LocalizationUtil.GetValue(TableName, titleKey);
            title.transform.localPosition = system.Centre + Vector3.up * titleLift;
            title.gameObject.SetActive(true);
        }

        public void Hide()
        {
            nodes.SetActive(false);
            title.gameObject.SetActive(false);
        }
    }
}
