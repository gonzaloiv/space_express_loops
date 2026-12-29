using System;
using UnityEngine;
using UnityEngine.UI;

namespace DigitalLove.Game.SpaceShaping
{
    // Draws the entropy bar along the field's back, just above its planets (decided
    // 2026-12-29; it was a post at the back left). Its foot is the left end and its top the right end:
    // one line between them, a notch at each star limit with the stars it is worth above it, plus a second line past
    // the foot for what goes below zero. The owner supplies the colours; this only lays out and tints
    // authored objects.
    public class FieldEdgeMeterView : MonoBehaviour
    {
        // Enough vertices for the fixed gradient's band edges to land close to their heights.
        private const int Points = 65;

        [SerializeField] private LineRenderer post;
        [Tooltip("Right to left: the 3-star limit, then the 2-star limit.")]
        [SerializeField] private LineRenderer[] notches;
        [Tooltip("Runs left from the bar's foot while the spend is past zero.")]
        [SerializeField] private LineRenderer belowZero;
        [Tooltip("The line past the foot at its longest, in bar lengths.")]
        [SerializeField, Min(0f)] private float belowZeroMax = 0.15f;
        [SerializeField] private RectTransform starsRoot;
        [Tooltip("Right to left: three stars, two stars, one star.")]
        [SerializeField] private StarGroup[] starGroups;
        [SerializeField, Min(0f)] private float notchLength = 0.018f;
        [SerializeField, Min(0f)] private float starSide = 0.033f;
        [Tooltip("Between the middles of two stars in a group (field metres).")]
        [SerializeField, Min(0f)] private float starSpacing = 0.028f;

        private readonly Vector3[] points = new Vector3[Points];
        private readonly GradientColorKey[] colorKeys = new GradientColorKey[4];
        private readonly GradientAlphaKey[] alphaKeys = new GradientAlphaKey[4];
        private Gradient gradient;
        private Vector3 laidCentre;
        private float laidHalf = -1f;
        private float laidHeight;
        private Vector3 foot;
        private float belowFoot;

        private Gradient Gradient => gradient ??= new Gradient { mode = GradientMode.Fixed };

        // starHeights: one per group, right to left, as shares of the bar from its foot (0) to its top (1).
        public void Layout(Vector3 centre, float half, float barHeight, float[] starHeights)
        {
            if (centre == laidCentre && Mathf.Approximately(half, laidHalf)
                && Mathf.Approximately(barHeight, laidHeight))
                return;

            laidCentre = centre;
            laidHalf = half;
            laidHeight = barHeight;
            transform.localPosition = centre;
            foot = FieldFrame.OnMeterBar(half, barHeight, -half, 0f);
            LayBelowZero();
            LayPost(foot, half * 2f);
            LayNotches(foot, half * 2f, starHeights);
            LayStars(foot, half * 2f, starHeights);
        }

        // The stops must be in ascending height order.
        public void SetBands(in MeterBands bands)
        {
            SetKey(0, bands.First);
            SetKey(1, bands.Second);
            SetKey(2, bands.Third);
            SetKey(3, bands.Fourth);
            Gradient.SetKeys(colorKeys, alphaKeys);
            post.colorGradient = Gradient;
        }

        // share: how much of the line shows, from none (0) to its longest (1).
        public void SetBelowZero(float share, Color color)
        {
            belowFoot = share;
            belowZero.enabled = share > 0f;
            belowZero.startColor = color;
            belowZero.endColor = color;
            LayBelowZero();
        }

        private void LayBelowZero()
        {
            float length = Mathf.Max(laidHalf, 0f) * 2f * belowZeroMax * belowFoot;
            belowZero.positionCount = 2;
            belowZero.SetPosition(0, foot);
            belowZero.SetPosition(1, foot + Vector3.left * length);
        }

        // A noGrade job cannot award stars, so the stars and the notches that mark their limits go.
        public void SetStarsVisible(bool visible)
        {
            starsRoot.gameObject.SetActive(visible);
            for (int i = 0; i < notches.Length; i++)
                notches[i].gameObject.SetActive(visible);
        }

        public void SetStars(int group, Color color)
        {
            RawImage[] stars = starGroups[group].Stars;
            for (int i = 0; i < stars.Length; i++)
                stars[i].color = color;
        }

        private void SetKey(int index, MeterBand band)
        {
            colorKeys[index] = new GradientColorKey(band.Color, band.At);
            alphaKeys[index] = new GradientAlphaKey(band.Alpha, band.At);
        }

        private void LayPost(Vector3 foot, float length)
        {
            for (int i = 0; i < Points; i++)
                points[i] = foot + Vector3.right * (length * i / (Points - 1f));

            post.positionCount = Points;
            post.SetPositions(points);
        }

        private void LayNotches(Vector3 foot, float length, float[] starHeights)
        {
            for (int i = 0; i < notches.Length; i++)
            {
                Vector3 at = foot + Vector3.right * (length * starHeights[i]);
                notches[i].positionCount = 2;
                notches[i].SetPosition(0, at);
                notches[i].SetPosition(1, at + Vector3.up * notchLength);
            }
        }

        private void LayStars(Vector3 foot, float length, float[] starHeights)
        {
            starsRoot.localPosition = foot;
            float unit = Mathf.Max(starsRoot.localScale.x, 0.000001f);
            for (int i = 0; i < starGroups.Length; i++)
                LayGroup(starGroups[i].Stars, new Vector3(length * starHeights[i], starSide, 0f), unit);
        }

        // Side by side, centred on the group's notch.
        private void LayGroup(RawImage[] stars, Vector3 middle, float unit)
        {
            for (int i = 0; i < stars.Length; i++)
            {
                float offset = (i - (stars.Length - 1) * 0.5f) * starSpacing;
                stars[i].rectTransform.localPosition = (middle + Vector3.right * offset) / unit;
            }
        }
    }

    // The stars above one notch: as many as finishing in that band earns.
    [Serializable]
    public struct StarGroup
    {
        [SerializeField] private RawImage[] stars;

        public RawImage[] Stars => stars;
    }

    // One stop in the bar's gradient: its share of the bar's length, colour, and alpha.
    public readonly struct MeterBand
    {
        public readonly float At;
        public readonly Color Color;
        public readonly float Alpha;

        public MeterBand(float at, Color color, float alpha)
        {
            At = Mathf.Clamp01(at);
            Color = color;
            Alpha = Mathf.Clamp01(alpha);
        }
    }

    // The four stops the bar's gradient uses.
    public readonly struct MeterBands
    {
        public readonly MeterBand First;
        public readonly MeterBand Second;
        public readonly MeterBand Third;
        public readonly MeterBand Fourth;

        public MeterBands(MeterBand first, MeterBand second, MeterBand third, MeterBand fourth)
        {
            First = first;
            Second = second;
            Third = third;
            Fourth = fourth;
        }
    }
}
