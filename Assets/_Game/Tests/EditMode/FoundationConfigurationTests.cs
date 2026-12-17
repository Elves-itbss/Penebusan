using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Penebusan.Tests.EditMode
{
    public sealed class FoundationConfigurationTests
    {
        private const float Step = 1f / 60f;

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(120)]
        public void IsolatedWorldStopsDynamicBoxAtFloor(int frameGroupsPerSecond)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var world = scene.GetPhysicsScene2D();
                Assert.That(world.IsValid(), Is.True);
                Assert.That(world, Is.Not.EqualTo(Physics2D.defaultPhysicsScene));
                var floor = CreateBox(scene, "Floor", new Vector2(0, -1), new Vector2(6, 1));
                var box = CreateBox(scene, "Body", new Vector2(0, 2), Vector2.one);
                var body = box.gameObject.AddComponent<Rigidbody2D>();
                int ticks = 0;
                for (int frame = 1; frame <= frameGroupsPerSecond * 2; frame++)
                {
                    int target = frame * 60 / frameGroupsPerSecond;
                    while (ticks < target)
                    {
                        Assert.That(world.Simulate(Step), Is.True);
                        ticks++;
                    }
                }
                Assert.That(ticks, Is.EqualTo(120));
                Assert.That(box.shapeCount, Is.EqualTo(1));
                Assert.That(floor.shapeCount, Is.EqualTo(1));
                Assert.That(box.errorState, Is.EqualTo(ColliderErrorState2D.None));
                Assert.That(floor.errorState, Is.EqualTo(ColliderErrorState2D.None));
                Assert.That(box.IsTouching(floor), Is.True);
                Assert.That(body.position.y, Is.EqualTo(0).Within(0.04f));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static BoxCollider2D CreateBox(Scene scene, string name, Vector2 position, Vector2 size)
        {
            var target = new GameObject(name);
            SceneManager.MoveGameObjectToScene(target, scene);
            target.transform.position = position;
            var collider = target.AddComponent<BoxCollider2D>();
            collider.size = size;
            return collider;
        }

        [Test]
        public void BuildStartsWithBootstrapAndContainsTheFourDestinations()
        {
            var expected = new[] { "Core/Bootstrap", "Menus/MainMenu", "Narrative/Narrative",
                "Combat/Combat", "Training/Training" };
            var paths = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path);
            CollectionAssert.AreEqual(expected.Select(name => "Assets/_Game/Scenes/" + name + ".unity"), paths);
        }
    }
}
