using System.Collections.Generic;
using DigitalLove.Game.SpaceShaping;
using NUnit.Framework;
using UnityEngine;

namespace DigitalLove.Game.PuzzleSelection.Tests
{
    public class MapChapterTests
    {
        private readonly List<PuzzleData> created = new();

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < created.Count; i++)
                Object.DestroyImmediate(created[i]);
            created.Clear();
        }

        [Test]
        public void Systems_OneChapterIsThePlainGalaxy()
        {
            PuzzleMapLayout galaxy = PuzzleMapLayout.Galaxy(7);
            PuzzleMapLayout systems = PuzzleMapLayout.Systems(new[] { 7 });

            for (int i = 0; i < 7; i++)
                Assert.AreEqual(galaxy.At(i), systems.At(i));
        }

        [Test]
        public void Systems_KeepEachChapterInItsOwnCluster()
        {
            const float gap = 0.1f;
            PuzzleMapLayout layout = PuzzleMapLayout.Systems(new[] { 7, 4 }, 0.24f, gap);

            Assert.AreEqual(11, layout.Count);
            Assert.AreEqual(2, layout.SystemCount);
            for (int i = 0; i < 7; i++)
                AssertInside(layout, i, 0);
            for (int i = 7; i < 11; i++)
                AssertInside(layout, i, 1);

            float between = Vector3.Distance(layout.Centre(0), layout.Centre(1));
            Assert.GreaterOrEqual(between, layout.Radius(0) + layout.Radius(1) + gap - 0.0001f);
        }

        [Test]
        public void Systems_PlaceEveryCentreOnTheSeatArc()
        {
            PuzzleMapLayout layout = PuzzleMapLayout.Systems(new[] { 7, 8, 6, 10 });
            float radius = PuzzleMapLayout.Seat.magnitude;

            for (int i = 0; i < layout.SystemCount; i++)
                Assert.AreEqual(
                    radius, Vector3.Distance(layout.Centre(i), PuzzleMapLayout.Seat), 0.0001f);
        }

        [Test]
        public void Systems_MirrorTheEndsAboutTheFrontAxis()
        {
            PuzzleMapLayout layout = PuzzleMapLayout.Systems(new[] { 7, 8, 6, 10 });
            Vector3 left = layout.Centre(0);
            Vector3 right = layout.Centre(layout.SystemCount - 1);

            Assert.AreEqual(-left.x, right.x, 0.0001f);
            Assert.AreEqual(left.z, right.z, 0.0001f);
        }

        [Test]
        public void Systems_ReadACustomSeat()
        {
            Vector3 seat = new(0f, 0f, -0.5f);
            PuzzleMapLayout layout = PuzzleMapLayout.Systems(new[] { 7, 8 }, seat, 0.24f, -0.05f);

            for (int i = 0; i < layout.SystemCount; i++)
                Assert.AreEqual(
                    seat.magnitude, Vector3.Distance(layout.Centre(i), seat), 0.0001f);
        }

        [Test]
        public void Systems_SpaceNeighboursByTheArcSpacing()
        {
            int[] sizes = { 7, 8, 6, 10 };
            PuzzleMapLayout layout = PuzzleMapLayout.Systems(sizes);
            float[] radii = Radii(sizes, 0.24f);

            for (int i = 1; i < sizes.Length; i++)
            {
                float chord =
                    Mathf.Max(radii[i - 1] - 0.05f + radii[i], 0f) * PuzzleMapLayout.ArcSpacing;
                Assert.AreEqual(
                    chord, Vector3.Distance(layout.Centre(i - 1), layout.Centre(i)), 0.0001f);
            }
        }

        [Test]
        public void Systems_RunLeftToRightInChapterOrder()
        {
            PuzzleMapLayout layout = PuzzleMapLayout.Systems(new[] { 7, 8, 6, 10 });

            for (int i = 1; i < layout.SystemCount; i++)
                Assert.Less(layout.Centre(i - 1).x, layout.Centre(i).x);
        }

        [Test]
        public void Systems_KeepEveryJobWithinSeatedReach()
        {
            int[][] sets =
            {
                new[] { 7, 8 }, new[] { 7, 8, 6 }, new[] { 7, 8, 6, 10 }, new[] { 7, 8, 6, 20 },
            };
            for (int s = 0; s < sets.Length; s++)
            {
                PuzzleMapLayout layout = PuzzleMapLayout.Systems(sets[s], 0.24f, -0.05f);
                for (int i = 0; i < layout.Count; i++)
                    Assert.LessOrEqual(
                        Vector3.Distance(layout.At(i), PuzzleMapLayout.Seat), 0.62f,
                        $"set {s} job {i}");
            }
        }

        [Test]
        public void Build_GroupsJobsByChapterAndMarksTheHop()
        {
            PuzzleData[] levels = Levels("01_01", "01_02", "01_03", "02_01", "02_02");
            PuzzleMap map = RunMap.Build(levels, RunProgress.FromSolved(5, 0, null));

            Assert.AreEqual(2, map.Chapters.Count);
            Assert.AreEqual("01", map.Chapters[0].Id);
            Assert.AreEqual(3, map.Chapters[0].Count);
            Assert.AreEqual("02", map.Chapters[1].Id);
            Assert.AreEqual(3, map.Chapters[1].Start);
            Assert.IsTrue(map.StartsChapter(3));
            Assert.IsFalse(map.StartsChapter(0));
            Assert.IsFalse(map.StartsChapter(4));
        }

        [Test]
        public void BuildEnding_AddsNoJobsOrStars()
        {
            PuzzleData[] story = Levels("01_01", "01_02", "02_01", "02_02", "03_01");
            RunProgress progress = RunProgress.FromSolved(story.Length, 0, null);
            PuzzleMap plain = RunMap.Build(story, progress);
            PuzzleMap ending = RunMap.Build(new MapRun(story, progress, -1, 2));

            Assert.AreEqual(plain.Count, ending.Count);
            Assert.AreEqual(plain.Chapters.Count, ending.Chapters.Count);
            Assert.AreEqual(plain.TotalStars, ending.TotalStars);
            Assert.AreEqual(plain.MaxStars, ending.MaxStars);
            Assert.IsTrue(ending.Future.Has);
            Assert.IsFalse(RunMap.Build(new MapRun(story, progress, -1, 0)).Future.Has);
        }

        [Test]
        public void BuildEnding_MatchesTheNextMapsSystems()
        {
            PuzzleData[] story = Levels("01_01", "01_02", "02_01", "02_02", "03_01");
            PuzzleData[] post = Levels("90_01", "90_02", "90_03");
            RunProgress progress = RunProgress.FromSolved(story.Length, 0, null);
            PuzzleMap ending = RunMap.Build(new MapRun(story, progress, -1, post.Length));
            PuzzleMap next = RunMap.Build(Combine(story, post), progress);

            Assert.AreEqual(next.Chapters.Count, ending.Chapters.Count + 1);
            for (int i = 0; i < ending.Chapters.Count; i++)
            {
                Assert.AreEqual(next.Chapters[i].Centre, ending.Chapters[i].Centre);
                Assert.AreEqual(next.Chapters[i].Radius, ending.Chapters[i].Radius);
            }

            MapChapter future = next.Chapters[next.Chapters.Count - 1];
            Assert.AreEqual(future.Centre, ending.Future.Centre);
            Assert.AreEqual(future.Radius, ending.Future.Radius);
            for (int i = 0; i < ending.Count; i++)
                Assert.AreEqual(next.Position(i), ending.Position(i));
        }

        private static PuzzleData[] Combine(PuzzleData[] first, PuzzleData[] second)
        {
            PuzzleData[] all = new PuzzleData[first.Length + second.Length];
            first.CopyTo(all, 0);
            second.CopyTo(all, first.Length);
            return all;
        }

        private static void AssertInside(PuzzleMapLayout layout, int index, int system)
        {
            float distance = Vector3.Distance(layout.At(index), layout.Centre(system));
            Assert.LessOrEqual(distance, layout.Radius(system) + 0.0001f, $"job {index}");
        }

        private static float[] Radii(int[] sizes, float radius)
        {
            int total = 0;
            for (int i = 0; i < sizes.Length; i++)
                total += sizes[i];

            float[] radii = new float[sizes.Length];
            for (int i = 0; i < sizes.Length; i++)
                radii[i] = radius * Mathf.Sqrt(sizes[i] / (float)total);
            return radii;
        }

        private PuzzleData[] Levels(params string[] ids)
        {
            PuzzleData[] levels = new PuzzleData[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                PuzzleData puzzle = ScriptableObject.CreateInstance<PuzzleData>();
                puzzle.id = ids[i];
                created.Add(puzzle);
                levels[i] = puzzle;
            }

            return levels;
        }
    }
}
