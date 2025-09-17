using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public Button transitionButton;
    public string nextSceneName; // Set this in the Inspector to the name of your next scene

    void Start()
    {
        // Check if we have a button assigned
        if (transitionButton != null)
        {
            // Add click listener to the button
            transitionButton.onClick.AddListener(LoadNextScene);
        }
        else
        {
            Debug.LogError("No button assigned to SceneLoader script!");
        }
    }

    public void LoadNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            // If no scene name is specified, load the next scene in build order
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            int nextSceneIndex = currentSceneIndex + 1;

            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogWarning("No next scene available in build settings!");
            }
        }
        else
        {
            // Load the specified scene
            SceneManager.LoadScene(nextSceneName);
        }
    }
} 