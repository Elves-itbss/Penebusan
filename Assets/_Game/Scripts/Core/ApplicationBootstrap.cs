using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Penebusan.Core
{
    [DisallowMultipleComponent]
    public sealed class ApplicationBootstrap : MonoBehaviour
    {
        [SerializeField] private string initialScenePath;

        private IEnumerator Start()
        {
            if (string.IsNullOrWhiteSpace(initialScenePath)
                || initialScenePath == gameObject.scene.path
                || SceneUtility.GetBuildIndexByScenePath(initialScenePath) < 0)
            {
                Debug.LogError("Bootstrap requires a different enabled destination scene.", this);
                yield break;
            }

            yield return SceneManager.LoadSceneAsync(initialScenePath, LoadSceneMode.Single);
        }
    }
}
