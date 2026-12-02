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

                planet.Spawn(Vector3.zero, 0.1f, 1, "normal", default);
                Assert.IsFalse(planet.IsAnchored);
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        [Test]
        public void Spawn_ShowsTheRockAndRestoresThePlanet()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, PrefabPath);
            GameObject instance = Object.Instantiate(prefab);
            try
            {
                FieldPlanetBehaviour planet = instance.GetComponent<FieldPlanetBehaviour>();
                planet.Initialize();

                SerializedObject body = new(instance.GetComponentInChildren<NodeBody>());
                Renderer planetRenderer = First(body, "renderers");
                Renderer rock = First(body, "rocks");

                planet.Spawn(Vector3.zero, 0.1f, 0, "plain", default);
                Material own = planet.BodyMaterial;
                Assert.AreSame(own, planetRenderer.sharedMaterial);
                Assert.IsFalse(rock.gameObject.activeSelf);

                planet.Spawn(Vector3.zero, 0.1f, 0, "anchor", new FieldPlanetLook(true));
                Assert.IsTrue(planet.IsAnchored);
                Assert.IsTrue(rock.gameObject.activeSelf, "the anchor did not show the rock");
                Assert.IsFalse(planetRenderer.gameObject.activeSelf, "the anchor kept the planet");
                Assert.AreSame(rock.sharedMaterial, planet.BodyMaterial);

                planet.Spawn(Vector3.zero, 0.1f, 0, "plain again", default);
                Assert.IsFalse(rock.gameObject.activeSelf, "a reused anchor stayed rock");
                Assert.IsTrue(planetRenderer.gameObject.activeSelf, "the planet did not come back");
                Assert.AreSame(own, planet.BodyMaterial);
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
        public void Spawn_ShowsTheRepulsorModelAndBack()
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
                Renderer planetRenderer = First(body, "renderers");
                Renderer repulsor = body.FindProperty("repulsor").objectReferenceValue as Renderer;
                Assert.IsNotNull(repulsor, "FieldPlanet.prefab has no repulsor model");

                planet.Spawn(Vector3.zero, 0.1f, 0, "plain", default);
                Material own = planet.BodyMaterial;
                Assert.IsFalse(repulsor.gameObject.activeSelf);

                planet.Spawn(Vector3.zero, 0.1f, 0, "push", new FieldPlanetLook(false, true));
                Assert.IsTrue(planet.IsPushed);
                Assert.IsTrue(repulsor.gameObject.activeSelf, "the repulsor did not show its model");
                Assert.IsFalse(planetRenderer.gameObject.activeSelf, "the repulsor kept the planet");
                Assert.AreSame(repulsor.sharedMaterial, planet.BodyMaterial);

                planet.Spawn(Vector3.zero, 0.1f, 0, "normal", default);
                Assert.IsFalse(planet.IsPushed);
                Assert.IsFalse(repulsor.gameObject.activeSelf, "a reused repulsor kept its model");
                Assert.AreSame(own, planet.BodyMaterial, "a reused repulsor lost the planet's material");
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

        private static Renderer First(SerializedObject body, string property)
        {
            SerializedProperty list = body.FindProperty(property);
            Assert.IsNotNull(list, property);
            Assert.Greater(list.arraySize, 0, property + " is empty");
            return list.GetArrayElementAtIndex(0).objectReferenceValue as Renderer;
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
                planet.Spawn(Vector3.zero, 0.1f, 2, "body", default);
                Assert.IsFalse(planet.IsAnchored);
                Assert.IsFalse(planet.IsPushed);
                Assert.IsFalse(FieldPlanetGreyTests.IsGrey(planet.BodyMaterial), path + " wears a grey planet");
                if (path.EndsWith("Sun.prefab"))
                    StringAssert.Contains("Sun", planet.BodyMaterial.name, path + " lost its own material");
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }
    }
}
