using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Views.Tests.EditMode
{
    // Plain bodies wear a grey copy of their variant by seed; anchored and pushed bodies never do.
    public class FieldPlanetGreyTests
    {
        private const string PrefabPath = "Assets/_Game/Features/Puzzles/Models/FieldPlanet.prefab";

        [Test]
        public void Spawn_GreysAPlainBodyBySeed()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, PrefabPath);
            GameObject instance = Object.Instantiate(prefab);
            try
            {
                FieldPlanetBehaviour planet = instance.GetComponent<FieldPlanetBehaviour>();
                planet.Initialize();

                int greySeed = FindGreySeed(planet);
                int colourSeed = -1;
                for (int seed = greySeed + 3; seed < greySeed + 30 && colourSeed < 0; seed += 3)
                {
                    planet.Spawn(Vector3.zero, 0.1f, seed, "probe", default);
                    if (!IsGrey(planet.BodyMaterial))
                        colourSeed = seed;
                }

                Assert.GreaterOrEqual(colourSeed, 0, "no coloured seed for the grey's variant");

                planet.Spawn(Vector3.zero, 0.1f, greySeed, "grey", default);
                Material grey = planet.BodyMaterial;
                Assert.IsTrue(IsGrey(grey));
                planet.Spawn(Vector3.zero, 0.1f, greySeed, "grey again", default);
                Assert.AreSame(grey, planet.BodyMaterial, "the same seed changed its grey");

                planet.Spawn(Vector3.zero, 0.1f, colourSeed, "colour", default);
                Assert.IsFalse(IsGrey(planet.BodyMaterial), "a coloured seed kept the grey");
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        [Test]
        public void AnchoredOrPushedBodiesNeverWearTheGrey()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, PrefabPath);
            GameObject instance = Object.Instantiate(prefab);
            try
            {
                FieldPlanetBehaviour planet = instance.GetComponent<FieldPlanetBehaviour>();
                planet.Initialize();
                int greySeed = FindGreySeed(planet);

                planet.Spawn(Vector3.zero, 0.1f, greySeed, "anchor", new FieldPlanetLook(true));
                Assert.IsTrue(planet.IsAnchored);
                Assert.IsFalse(IsGrey(planet.BodyMaterial), "the anchor wore grey");

                planet.Spawn(Vector3.zero, 0.1f, greySeed, "push", new FieldPlanetLook(false, true));
                Assert.IsTrue(planet.IsPushed);
                Assert.IsFalse(IsGrey(planet.BodyMaterial), "the repulsor wore grey");
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        [Test]
        public void ReusedGreyRepaintsTheNewMaterialsColour()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, PrefabPath);
            GameObject instance = Object.Instantiate(prefab);
            try
            {
                FieldPlanetBehaviour planet = instance.GetComponent<FieldPlanetBehaviour>();
                planet.Initialize();
                int greySeed = FindGreySeed(planet);
                int colourSeed = -1;
                for (int seed = greySeed + 3; seed < greySeed + 30 && colourSeed < 0; seed += 3)
                {
                    planet.Spawn(Vector3.zero, 0.1f, seed, "probe", default);
                    if (!IsGrey(planet.BodyMaterial))
                        colourSeed = seed;
                }

                Assert.GreaterOrEqual(colourSeed, 0, "no coloured seed for the grey's variant");

                planet.Spawn(Vector3.zero, 0.1f, greySeed, "grey", default);
                planet.Spawn(Vector3.zero, 0.1f, colourSeed, "colour", default);

                Material material = planet.BodyMaterial;
                Renderer renderer = ActiveRenderer(instance, material);
                Assert.IsNotNull(renderer);
                MaterialPropertyBlock block = new();
                renderer.GetPropertyBlock(block);
                // The body may be shaded up to its shade noise below its material, never to the grey.
                float own = material.GetColor("_BaseColor").r;
                float painted = block.GetColor("_BaseColor").r;
                float noise = new SerializedObject(instance.GetComponentInChildren<NodeBody>())
                    .FindProperty("shadeNoise").floatValue;
                Assert.That(painted, Is.InRange(own * (1f - noise) - 1e-4f, own + 1e-4f),
                    "a reused body kept the previous material's painted colour");
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        private static Renderer ActiveRenderer(GameObject instance, Material material)
        {
            SerializedObject body = new(instance.GetComponentInChildren<NodeBody>());
            SerializedProperty renderers = body.FindProperty("renderers");
            for (int i = 0; i < renderers.arraySize; i++)
            {
                Renderer renderer = renderers.GetArrayElementAtIndex(i).objectReferenceValue as Renderer;
                if (renderer != null && renderer.sharedMaterial == material)
                    return renderer;
            }

            return null;
        }

        private static int FindGreySeed(FieldPlanetBehaviour planet)
        {
            for (int seed = 0; seed < 12; seed++)
            {
                planet.Spawn(Vector3.zero, 0.1f, seed, "probe", default);
                if (IsGrey(planet.BodyMaterial))
                    return seed;
            }

            Assert.Fail("no seed picked a grey planet");
            return 0;
        }

        public static bool IsGrey(Material material) =>
            material != null && material.name.Contains("Grey");
    }
}
