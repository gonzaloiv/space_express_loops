using System;
using System.Collections;
using System.Collections.Generic;
using DigitalLove.UI.Behaviours;
using TMPro;
using UnityEngine;

namespace DigitalLove.Game.UI.Console
{
    // The floating console screen: one line in the room at a time, in front of the player. It powers
    // on like a CRT, types each line in, holds it, swaps it for the next in the same place, and cuts
    // off. The launch boot drives it line by line; other moments (a fail restart) play a short message.
    public class ConsoleScreen : MonoBehaviour
    {
        // Far beyond any real line, in the text's own units: TMP's "no characters" box sits out here.
        private const float MaxTextExtent = 100000f;

        [SerializeField] private SubtitlesLikeFollow view;
        [SerializeField] private Transform content;
        [Tooltip("The line a message is typed on.")]
        [SerializeField] private TMP_Text message;

        [Header("Timing")]
        [SerializeField, Min(0f)] private float charsPerSec = 60f;
        [Tooltip("Shortest time a finished line stays before the next one replaces it.")]
        [SerializeField, Min(0f)] private float lineHoldSecs = 0.4f;
        [Tooltip("Shortest time a message's last line stays before the screen cuts off.")]
        [SerializeField, Min(0f)] private float messageHoldSecs = 0.6f;
        [Tooltip("Reading speed a finished line is held for; longer lines stay longer.")]
        [SerializeField, Min(0.1f)] private float wordsPerSec = 3f;
        [SerializeField, Min(0f)] private float bootSecs = 0.18f;
        [SerializeField, Min(0f)] private float cutOffSecs = 0.12f;

        private Vector3 fullScale = Vector3.one;
        private bool hasFullScale;
        private TMP_Text current;

        // For the console's sound: the CRT power-on, characters typing, the cut.
        public event Action Booted;
        public event Action Typed;
        public event Action CuttingOff;

        public bool IsOpen { get; private set; }

        // Re-place the screen in front of the head at each new line. The boot uses it until the
        // seat is placed: it opens before the headset is worn, so its first spot can be anywhere.
        public bool PlaceEachLine { get; set; }

        // Clears the screen and places it where the player is looking; Boot powers it on.
        public void Open()
        {
            if (!hasFullScale)
            {
                fullScale = content.localScale;
                hasFullScale = true;
            }

            IsOpen = true;
            current = null;
            message.gameObject.SetActive(false);
            content.gameObject.SetActive(true);
            view.ShowInCameraView();
        }

        public void ShowInCameraView() => view.ShowInCameraView();

        // The bottom of the line on screen, in world space, so a panel can sit under what the console
        // shows rather than under its whole frame. False when no line is showing.
        public bool TryGetShownBottom(out Vector3 bottom)
        {
            bottom = default;
            if (current == null || !current.gameObject.activeInHierarchy)
                return false;

            // The line may have changed this frame; its bounds are only rebuilt on the mesh update.
            // They hold only the visible characters: a line that has just started typing has none,
            // and TMP then reports a bogus box, so there is nothing to measure yet.
            current.ForceMeshUpdate();
            if (current.maxVisibleCharacters <= 0 || current.textInfo.characterCount == 0)
                return false;

            Bounds bounds = current.textBounds;
            if (bounds.size.y <= 0f || Mathf.Abs(bounds.min.y) > MaxTextExtent)
                return false;

            bottom = current.transform.TransformPoint(new Vector3(0f, bounds.min.y, 0f));
            return true;
        }

        public IEnumerator Boot()
        {
            Booted?.Invoke();
            yield return CrtTransition.Boot(content, fullScale, bootSecs);
        }

        // Types a line on; a different line first holds the current one, then takes its place.
        public IEnumerator Type(TMP_Text line, int count)
        {
            if (line != current)
                yield return Swap(line);

            yield return TerminalTypewriter.RevealTo(line, count, charsPerSec, OnTyped);
        }

        public IEnumerator CutOff()
        {
            CuttingOff?.Invoke();
            yield return CrtTransition.CutOff(content, fullScale, cutOffSecs);
            Hide();
        }

        // Off at once, without the cut; the last line is cleared so the next opening starts empty.
        public void Hide()
        {
            if (current != null)
                current.gameObject.SetActive(false);

            content.gameObject.SetActive(false);
            if (hasFullScale)
                content.localScale = fullScale;
            current = null;
            IsOpen = false;
            PlaceEachLine = false;
        }

        // Powers on, types each line in turn on the message line, holds, and cuts off.
        public void PlayMessage(IReadOnlyList<string> lines, Action onComplete)
        {
            StopAllCoroutines();
            Open();
            StartCoroutine(RunMessage(lines, onComplete));
        }

        private IEnumerator RunMessage(IReadOnlyList<string> lines, Action onComplete)
        {
            yield return Boot();
            for (int i = 0; i < lines.Count; i++)
                yield return TypeMessageLine(lines[i], i > 0);

            yield return HoldCurrent(messageHoldSecs);
            yield return CutOff();
            onComplete?.Invoke();
        }

        private IEnumerator TypeMessageLine(string text, bool holdFirst)
        {
            if (holdFirst)
                yield return HoldCurrent(lineHoldSecs);

            message.text = text;
            message.maxVisibleCharacters = 0;
            message.gameObject.SetActive(true);
            current = message;
            yield return TerminalTypewriter.RevealTo(message, int.MaxValue, charsPerSec, OnTyped);
        }

        private IEnumerator Swap(TMP_Text line)
        {
            if (current != null)
            {
                yield return HoldCurrent(lineHoldSecs);
                current.gameObject.SetActive(false);
            }

            if (PlaceEachLine)
                view.ShowInCameraView();
            line.maxVisibleCharacters = 0;
            line.gameObject.SetActive(true);
            current = line;
        }

        // Holds the line on screen long enough to read it: its word count at the reading speed, less
        // the time it took to type (the player reads along), never under minSecs.
        private WaitForSecondsRealtime HoldCurrent(float minSecs)
        {
            if (current == null)
                return new WaitForSecondsRealtime(minSecs);

            string text = current.GetParsedText();
            float readSecs = WordCount(text) / wordsPerSec;
            float typedSecs = charsPerSec > 0f ? text.Length / charsPerSec : 0f;
            return new WaitForSecondsRealtime(Mathf.Max(minSecs, readSecs - typedSecs));
        }

        private static int WordCount(string text)
        {
            int words = 0;
            bool inWord = false;
            for (int i = 0; i < text.Length; i++)
            {
                bool letter = !char.IsWhiteSpace(text[i]);
                if (letter && !inWord)
                    words++;
                inWord = letter;
            }

            return words;
        }

        private void OnTyped() => Typed?.Invoke();
    }
}
