using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Valhail.Bootstrap
{
    public class Bootstrapper : MonoBehaviour
    {
        [SerializeField] string _gameSceneName = "SampleScene";

        IEnumerator Start()
        {
            yield return SceneManager.LoadSceneAsync(_gameSceneName, LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(_gameSceneName));
        }
    }
}
