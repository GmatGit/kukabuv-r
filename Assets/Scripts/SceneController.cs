using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneController
{
    public static int currentSceneIndex = 4;
    private static Action onLoaderCallback;

    private class LoadingMonoBehaviour : MonoBehaviour { }

    public static void Load(int sceneIndex)
    {
        onLoaderCallback = () =>
        {
            GameObject loadingGameObject = new GameObject("Loading Game Object");
            loadingGameObject.AddComponent<LoadingMonoBehaviour>().StartCoroutine(LoadSceneAsync(sceneIndex));
        };

        Loading();
    }

    private static IEnumerator LoadSceneAsync(int sceneIndex)
    {
        yield return null;
        
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneIndex);

        while (!asyncOperation.isDone)
        {
            yield return null;
        }
    }

    public static void LoaderCallback()
    {
        if (onLoaderCallback != null)
        {
            onLoaderCallback();
            onLoaderCallback = null;
        }
    }

    public static void Loading()
    {
        SceneManager.LoadScene(4);
    }

    public static void LoadNextScene()
    {
         Load(currentSceneIndex + 1);
    }

    public static void SceneIndex()
    {
        currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
    }

    public static void RestartScene()
    {
        Load(currentSceneIndex);
    }

    public static void LoadMainMenu()
    {
        Time.timeScale = 1;
        Load(0);
    }

    public static void LoadPokol()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Load(1);
    }

    public static void LoadHeadshot()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Load(2);
    }

    public static void LoadPlaccs()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Load(3);
    }

    public static void LoadFirstLevel()
    {
        if (currentSceneIndex == 4)
        {
            Load(5);
        }
        else
        {
            RestartScene();
        }
        
    }

    public static void QuitGame()
    {
        Application.Quit();
    }
}
