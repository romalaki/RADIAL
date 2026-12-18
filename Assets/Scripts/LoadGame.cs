using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadGame : MonoBehaviour
{
    [SerializeField] private GameObject load;
    [SerializeField] private string sceneName = "Menu";
    [SerializeField] private float minDelay = 1.5f;

    private IEnumerator Start()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;

        float elapsed = 0f;

        while (elapsed < minDelay || op.progress < 0.9f)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        op.allowSceneActivation = true;
    }

    private void Update()
    {
        load.transform.Rotate(0f, 0f, 90f * Time.unscaledDeltaTime);
    }
}