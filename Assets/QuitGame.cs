using UnityEngine;
using UnityEngine.UI;

public class QuitGame : MonoBehaviour
{
    public Button quitButton;

    void Start()
    {
        // Check if we have a button assigned
        if (quitButton != null)
        {
            // Add click listener to the button
            quitButton.onClick.AddListener(ExitGame);
        }
        else
        {
            Debug.LogError("No quit button assigned!");
        }
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
            // If we're running in the editor
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // If we're running in a build
            Application.Quit();
        #endif
        
        Debug.Log("Quitting game...");
    }
} 