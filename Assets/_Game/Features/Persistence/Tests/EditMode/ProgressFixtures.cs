using System.Collections.Generic;
using DigitalLove.Casual.Levels;
using DigitalLove.DataAccess;
using DigitalLove.Game.SpaceShaping;
using UnityEditor;
using UnityEngine;

namespace DigitalLove.Game.Persistence.Tests
{
    internal sealed class ProgressFixtures
    {
        private readonly List<Object> created = new();

        public LevelSelector Selector(params PuzzleData[] levels) =>
            SelectorWithChapters(new[] { Chapter("01", levels) });

        public LevelSelector SelectorWithChapters(
            ChapterData[] story, ChapterData[] postStory = null)
        {
            LevelSelector selector = ScriptableObject.CreateInstance<LevelSelector>();
            created.Add(selector);
            SerializedObject serialized = new(selector);
            SetChapters(serialized, "chapters", story);
            if (postStory != null)
                SetChapters(serialized, "postStoryChapters", postStory);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return selector;
        }

        public LevelSelector SelectorWithPostStory(
            PuzzleData[] story, PuzzleData[] postStory, string postStoryChapterId = "90") =>
            SelectorWithChapters(
                new[] { Chapter("01", story) },
                new[] { Chapter(postStoryChapterId, postStory) });

        public ChapterData Chapter(string id, params PuzzleData[] levels)
        {
            ChapterData chapter = ScriptableObject.CreateInstance<ChapterData>();
            chapter.id = id;
            chapter.levels = levels;
            created.Add(chapter);
            return chapter;
        }

        public PuzzleData Puzzle(
            string id, int ships = 1, bool anchor = false, bool repulsor = false, bool sun = true)
        {
            PuzzleData puzzle = ScriptableObject.CreateInstance<PuzzleData>();
            puzzle.id = id;
            puzzle.ships = ships > 1 ? new PuzzleShip[ships] : null;
            puzzle.sources = Sources(anchor, repulsor, sun);
            created.Add(puzzle);
            return puzzle;
        }

        public void AddComplete(PlayerData playerData, string levelId, int score)
        {
            Cookie cookie = new LevelCompleteCookie(levelId);
            LevelCompleteCookieMetadata metadata = new() { hasBeenCompleted = true, score = score };
            cookie.SetMetadata(metadata.Serialize<LevelCompleteCookieMetadata>());
            playerData.cookies.Add(cookie);
        }

        public int Score(PlayerData playerData, string levelId) =>
            playerData.GetLevelCompleteCookies().GetByLevelId(levelId).Score;

        public void DestroyAll()
        {
            for (int i = 0; i < created.Count; i++)
                Object.DestroyImmediate(created[i]);

            created.Clear();
        }

        private static void SetChapters(
            SerializedObject serialized, string name, ChapterData[] chapters)
        {
            SerializedProperty property = serialized.FindProperty(name);
            property.arraySize = chapters.Length;
            for (int i = 0; i < chapters.Length; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = chapters[i];
        }

        private static PuzzleSource[] Sources(bool anchor, bool repulsor, bool sun)
        {
            List<PuzzleSource> sources = new();
            if (sun)
                sources.Add(new PuzzleSource { centreOnly = true });
            if (anchor)
                sources.Add(new PuzzleSource { fixedMass = true });
            if (repulsor)
                sources.Add(new PuzzleSource { pushes = true });
            return sources.ToArray();
        }
    }
}
