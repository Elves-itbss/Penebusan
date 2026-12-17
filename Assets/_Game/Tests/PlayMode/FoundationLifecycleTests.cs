using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Penebusan.Tests.PlayMode
{
    public sealed class FoundationLifecycleTests
    {
        [UnityTest]
        public IEnumerator BootstrapReachesMenuAndShellsLoadInSingleMode()
        {
            const string root = "Assets/_Game/Scenes/";
            yield return SceneManager.LoadSceneAsync(root + "Core/Bootstrap.unity", LoadSceneMode.Single);
            float deadline = Time.realtimeSinceStartup + 20f;
            while (SceneManager.GetActiveScene().path != root + "Menus/MainMenu.unity")
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "Menu transition timed out");
                yield return null;
            }

            Assert.That(SceneManager.sceneCount, Is.EqualTo(1));
            Assert.That(Camera.main, Is.Not.Null);
            Assert.That(Time.fixedDeltaTime, Is.EqualTo(1f / 60f).Within(0.000001f));
            Assert.That(Mathf.Abs(Input.GetAxisRaw("Horizontal")), Is.LessThanOrEqualTo(1f));
            Assert.That(Mathf.Abs(Input.GetAxisRaw("Vertical")), Is.LessThanOrEqualTo(1f));
            foreach (string destination in new[] { "Narrative/Narrative", "Combat/Combat", "Training/Training" })
            {
                string path = root + destination + ".unity";
                yield return SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
                Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(path));
                Assert.That(SceneManager.sceneCount, Is.EqualTo(1));
                Assert.That(Camera.main, Is.Not.Null);
                Assert.That(Camera.main.orthographic, Is.True);
            }
        }
    }
}
