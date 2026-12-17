using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManaging : MonoBehaviour
{
    [SerializeField] GameObject Cover;
    [SerializeField] float coverMoveSpeed, fixedCoverMoveSpeed;
    [SerializeField] Vector2 coverStartPosition, coverEndPosition, coverClosePosition;
    Vector3 coverPosition;
    [SerializeField] bool spawn;
    [SerializeField] bool switching;
    string nextScene;
    [SerializeField] int framesToWaitFor;

    private void Start()
    {
        coverStartPosition = transform.position;
        coverPosition = coverStartPosition;
        spawn = true;
    }

    public void SwitchScene(string sceneName)
    {
        switching = true;
        nextScene = sceneName;
        coverPosition = coverClosePosition;
    }
    private void Update()
    {
        if (framesToWaitFor > 0)
        {
            framesToWaitFor--;
            return;
        }
        if (spawn && coverPosition.y != coverEndPosition.y)
        {
            coverPosition = Vector2.Lerp(coverEndPosition, coverPosition, Mathf.Pow(0.5f, coverMoveSpeed * Time.deltaTime));
            coverPosition.y += fixedCoverMoveSpeed * Time.deltaTime;
            if (coverPosition.y > coverEndPosition.y)
            {
                coverPosition = coverEndPosition;
            }
        }
        else if (coverPosition.y == coverEndPosition.y)
        {
            spawn = false;
        }
        if (switching && coverPosition.y != coverStartPosition.y)
        {
            
            coverPosition.y += fixedCoverMoveSpeed * Time.deltaTime;
            fixedCoverMoveSpeed += Time.deltaTime * fixedCoverMoveSpeed * coverMoveSpeed * 2;
            if (coverPosition.y > coverStartPosition.y)
            {
                coverPosition = coverStartPosition;
            }
        }
        else if (coverPosition.y == coverStartPosition.y && nextScene != null)
        {
            switching = false;
            SceneManager.LoadScene(nextScene);
        }
        Cover.transform.localPosition = coverPosition;
    }
}
