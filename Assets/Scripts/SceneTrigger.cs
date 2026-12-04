using UnityEngine;

public class SceneTrigger : MonoBehaviour
{
    SceneManaging sceneManager;
    [SerializeField] string sceneName;

    void Start()
    {
        sceneManager = FindFirstObjectByType<SceneManaging>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        sceneManager.SwitchScene(sceneName);
    }
}
