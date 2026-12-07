using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay= 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            StartCoroutine(LoadNextLevel());
        }

        
    }

    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSecondsRealtime(levelLoadDelay);
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            GameSession session = FindAnyObjectByType<GameSession>();
            if (session != null)
            {
                session.ShowVictoryScreen();
                yield break;
            }
            nextSceneIndex = 0;
        }

        ScenePersist persist = FindAnyObjectByType<ScenePersist>();
        if (persist != null)
        {
            persist.ResetScenePersist();
        }
        SceneManager.LoadScene(nextSceneIndex);
    }
}
