using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Views.Tests.EditMode
{
    public class FieldPlanetLookTests
    {
        private const string PrefabPath = "Assets/_Game/Features/Puzzles/Models/FieldPlanet.prefab";

        [Test]
        public void Spawn_ResetsTheAnchorLook()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, PrefabPath);
            GameObject instance = Object.Instantiate(prefab);
            try
            {
                FieldPlanetBehaviour planet = instance.GetComponent<FieldPlanetBehaviour>();
                Assert.IsNotNull(planet);
                planet.Initialize();

                planet.Spawn(Vector3.zero, 0.1f, 1, "anchor", new FieldPlanetLook(true));
                Assert.IsTrue(planet.IsAnchored);
                Assert.IsTrue(planet.IsAnchorMarkShown);

                planet.Spawn(Vector3.zero, 0.1f, 1, "normal", default);
                Assert.IsFalse(planet.IsAnchored);
                Assert.IsFalse(planet.IsAnchorMarkShown);
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        [Test]
        public void Spawn_DressesTheClampsInTheBodyMaterial()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, PrefabPath);
            GameObject instance = Object.Instantiate(prefab);
            try
            {
                FieldPlanetBehaviour planet = instance.GetComponent<FieldPlanetBehaviour>();
                planet.Initialize();

                planet.Spawn(Vector3.zero, 0.1f, 1, "first", new FieldPlanetLook(true));
                Assert.AreSame(planet.BodyMaterial, planet.AnchorMarkMaterial);

                planet.Spawn(Vector3.zero, 0.1f, 2, "second", new FieldPlanetLook(true));
                Assert.AreSame(planet.BodyMaterial, planet.AnchorMarkMaterial, "the clamps kept the old variant");
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        [Test]
        public void Spawn_ResetsThePushLook()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, PrefabPath);
            GameObject instance = Object.Instantiate(prefab);
            try
            {
                FieldPlanetBehaviour planet = instance.GetComponent<FieldPlanetBehaviour>();
                Assert.IsNotNull(planet);
                planet.Initialize();

                planet.Spawn(Vector3.zero, 0.1f, 1, "push", new FieldPlanetLook(false, true));
                Assert.IsTrue(planet.IsPushed);

                planet.Spawn(Vector3.zero, 0.1f, 1, "normal", default);
                Assert.IsFalse(planet.IsPushed);
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        [Test]
        public void Spawn_EnablesTheAuthoredPushMark()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, PrefabPath);
            GameObject instance = Object.Instantiate(prefab);
            try
            {
                FieldPlanetBehaviour planet = instance.GetComponent<FieldPlanetBehaviour>();
                Assert.IsNotNull(planet);
                planet.Initialize();

                SerializedObject body = new(instance.GetComponentInChildren<NodeBody>());
                SerializedProperty marks = body.FindProperty("pushMarks");
                Assert.IsNotNull(marks);
                Assert.Greater(marks.arraySize, 0, "FieldPlanet.prefab has no push mark");
                Renderer mark = marks.GetArrayElementAtIndex(0).objectReferenceValue as Renderer;
                Assert.IsNotNull(mark);
                Assert.IsFalse(mark.enabled);

                planet.Spawn(Vector3.zero, 0.1f, 1, "push", new FieldPlanetLook(false, true));
                Assert.IsTrue(mark.enabled);

                planet.Spawn(Vector3.zero, 0.1f, 1, "normal", default);
                Assert.IsFalse(mark.enabled);
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        [Test]
        public void EndpointsAndSun_NeverShowTheAnchorLook()
        {
            AssertNoBodies("Assets/_Game/Features/Puzzles/Models/Origin.prefab");
            AssertNoBodies("Assets/_Game/Features/Puzzles/Models/Destination.prefab");
            AssertNoBodies("Assets/_Game/Features/Puzzles/Models/Sun.prefab");
        }

        private static void AssertNoBodies(string path)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.IsNotNull(prefab, path);
            GameObject instance = Object.Instantiate(prefab);
            try
            {
                FieldPlanetBehaviour planet = instance.GetComponent<FieldPlanetBehaviour>();
                Assert.IsNotNull(planet);
                planet.Initialize();
                planet.Spawn(Vector3.zero, 0.1f, 1, "body", default);
                Assert.IsFalse(planet.IsAnchored);
                Assert.IsFalse(planet.IsAnchorMarkShown);
                Assert.IsFalse(planet.IsPushed);
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }
    }
}
