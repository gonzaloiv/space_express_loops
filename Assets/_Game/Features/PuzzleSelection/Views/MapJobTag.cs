using DigitalLove.Game.SpaceShaping;
using DigitalLove.UI.Behaviours;
using TMPro;
using UnityEngine;

namespace DigitalLove.Game.PuzzleSelection
{
    // One job's tag on the map: its number and its stars on a single panel over its sun. Its slot
    // fades it with distance from the map cube, the way the planets fade, so sliding the cube
    // reveals the jobs around it before one is picked. It turns on Y to face the player, so the tags at
    // the sides read as well as the ones in front.
    public class MapJobTag : MonoBehaviour
    {
        [SerializeField] private TMP_Text number;
        [SerializeField] private StarStampView stars;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private LookAtCameraOnY facing;
        [Tooltip("The number's x beside its stars; with no stars it sits at the tag's centre.")]
        [SerializeField] private float numberBesideStarsX = -75f;

        private bool placed;

        private void OnEnable() => placed = false;

        // It appears already facing the player; after that it turns gently as the head moves.
        public void PlaceAt(Vector3 world)
        {
            transform.position = world;
            if (placed)
                return;

            placed = true;
            facing.LookAtCamera();
        }

        public void Show(int jobNumber, bool showStars, int earned, Color color)
        {
            gameObject.SetActive(true);
            number.text = jobNumber.ToString();
            number.color = color;
            if (showStars)
                stars.ShowStatic(earned);
            else
                stars.Hide();

            RectTransform rect = number.rectTransform;
            rect.anchoredPosition = new Vector2(showStars ? numberBesideStarsX : 0f, rect.anchoredPosition.y);
        }

        public void SetNumberColor(Color color) => number.color = color;

        public void SetAlpha(float alpha) => group.alpha = Mathf.Clamp01(alpha);

        public void SetVisible(bool visible) => gameObject.SetActive(visible);
    }
}
