using UnityEngine;
using UnityEngine.UI;
using TMPro; // Add TextMeshPro namespace
using System.Collections;
using UnityEngine.SceneManagement; // Add this at the top with other using statements

public class InteractableMenu : MonoBehaviour
{
    public float interactionRange = 2f;
    public GameObject menuPanel;
    public Button upButton;
    public Button downButton;
    public TextMeshProUGUI floorText; // Changed to TextMeshProUGUI
    public Canvas menuCanvas; // Reference to the canvas
    
    [Header("Anomaly Objects")]
    public GameObject normalChair;
    public GameObject floatingChair;
    public GameObject normalPainting;
    public GameObject weirdPainting;
    public GameObject normalLight;
    public GameObject flickeringLight;
    public GameObject shadowFigure;
    public GameObject normalTable, upsideDownTable;
    public GameObject normalWall, wallCracks;
    public GameObject normalTV, televisionStatic;
    public GameObject normalDoor, randomDoorMove;
    public GameObject normalPlant, growingPlant;
    public GameObject normalMannequin, mannequinMove;
    public GameObject bloodWriting, invisibleWall, ghostlyWhisper, shakingRoom;
    
    private bool isInRange = false;
    private bool isMenuOpen = false;
    private Transform player;
    private Vector3 playerStartPosition; // Store the starting position
    private RoomAnomaly roomAnomaly; // Reference to RoomAnomaly component
    private int currentFloor = 10; // Starting floor
    private bool hasAnomaly = false; // Track if there's currently an anomaly
    private bool anomalyTriggered = false;
    private int currentAnomalyType = 0;

    void Start()
    {
        bool hasRequiredComponents = true;

        // Check if menu panel is assigned
        if (menuPanel == null)
        {
            Debug.LogError("Menu Panel is not assigned! Please assign it in the Unity Inspector on " + gameObject.name);
            hasRequiredComponents = false;
        }
        else
        {
            // Ensure the menu panel starts hidden
            menuPanel.SetActive(false);
            Debug.Log("Menu panel initialized and hidden");
        }

        // Check if canvas is assigned
        if (menuCanvas == null)
        {
            menuCanvas = GetComponentInChildren<Canvas>();
            if (menuCanvas == null)
            {
                Debug.LogError("No Canvas found! Please add a Canvas component to the menu.");
                hasRequiredComponents = false;
            }
        }

        // Check if buttons are assigned
        if (upButton == null)
        {
            Debug.LogError("Up Button is not assigned! Please assign it in the Unity Inspector on " + gameObject.name);
            hasRequiredComponents = false;
        }

        if (downButton == null)
        {
            Debug.LogError("Down Button is not assigned! Please assign it in the Unity Inspector on " + gameObject.name);
            hasRequiredComponents = false;
        }

        // Floor text is optional
        if (floorText == null)
        {
            Debug.LogWarning("Floor Text is not assigned. Floor counter display will be disabled.");
        }

        // Find player with tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
        {
            Debug.LogError("No object with 'Player' tag found in scene! Make sure your player has the 'Player' tag.");
            hasRequiredComponents = false;
        }
        else
        {
            player = playerObj.transform;
            playerStartPosition = player.position; // Save the initial position
        }

        // Find RoomAnomaly component
        roomAnomaly = FindObjectOfType<RoomAnomaly>();
        if (roomAnomaly == null)
        {
            Debug.LogWarning("No RoomAnomaly component found in the scene! Anomaly functionality will be disabled.");
        }

        if (!hasRequiredComponents)
        {
            Debug.LogError("InteractableMenu is missing required components and will be disabled. Check the errors above.");
            enabled = false;
            return;
        }

        // Initialize floor text if available
        UpdateFloorDisplay();

        // Add button listeners
        upButton.onClick.AddListener(OnUpButtonClick);
        downButton.onClick.AddListener(OnDownButtonClick);

        // Initialize by disabling all anomaly objects
        DisableAnomalies();
    }

    void Update()
    {
        if (player != null)
        {
            // Check if player is in range
            float distance = Vector2.Distance(transform.position, player.position);
            isInRange = distance <= interactionRange;

            // Toggle menu when Z is pressed and player is in range
            if (Input.GetKeyDown(KeyCode.Z))
            {
                Debug.Log($"Z key pressed. Player in range: {isInRange}, Distance: {distance}");
                if (isInRange)
                {
                    ToggleMenu();
                }
                else
                {
                    Debug.Log($"Player not in range to open menu. Need to be within {interactionRange} units, current distance: {distance}");
                }
            }

            // Close menu if player walks away
            if (!isInRange && isMenuOpen)
            {
                CloseMenu();
            }
        }
    }

    private void DisableAnomalies()
    {
        if (floatingChair) floatingChair.SetActive(false);
        if (weirdPainting) weirdPainting.SetActive(false);
        if (flickeringLight) flickeringLight.SetActive(false);
        if (shadowFigure) shadowFigure.SetActive(false);
        if (upsideDownTable) upsideDownTable.SetActive(false);
        if (wallCracks) wallCracks.SetActive(false);
        if (ghostlyWhisper) ghostlyWhisper.SetActive(false);
        if (randomDoorMove) randomDoorMove.SetActive(false);
        if (televisionStatic) televisionStatic.SetActive(false);
        if (growingPlant) growingPlant.SetActive(false);
        if (invisibleWall) invisibleWall.SetActive(false);
        if (bloodWriting) bloodWriting.SetActive(false);
        if (mannequinMove) mannequinMove.SetActive(false);
        if (shakingRoom) shakingRoom.SetActive(false);

        // Enable normal objects
        if (normalChair) normalChair.SetActive(true);
        if (normalPainting) normalPainting.SetActive(true);
        if (normalLight) normalLight.SetActive(true);
        if (normalTable) normalTable.SetActive(true);
        if (normalWall) normalWall.SetActive(true);
        if (normalDoor) normalDoor.SetActive(true);
        if (normalPlant) normalPlant.SetActive(true);
        if (normalMannequin) normalMannequin.SetActive(true);
        if (normalTV) normalTV.SetActive(true);
    }

    private bool CheckForAnomaly()
    {
        // Disable any existing anomalies first
        DisableAnomalies();
        
        // Get random number between 1 and 25
        int randomChance = Random.Range(1, 26);
        currentAnomalyType = randomChance;
        Debug.Log($"Anomaly check roll: {randomChance} (>10 means anomaly)");

        if (randomChance > 10)
        {
            TriggerAnomaly(randomChance);
            return true;
        }
        else
        {
            anomalyTriggered = false;
            Debug.Log("No anomaly occurred. Normal objects should stay visible.");
            return false;
        }
    }

    private void TriggerAnomaly(int anomalyType)
    {
        // Make sure all anomalies are disabled before triggering a new one
        DisableAnomalies();
        anomalyTriggered = true;

        switch (anomalyType)
        {
            case 11:
                SwapObjects(normalChair, floatingChair);
                Debug.Log("Anomaly 11: Chair floats in the air!");
                break;
            case 12:
                SwapObjects(normalPainting, weirdPainting);
                Debug.Log("Anomaly 12: Painting looks weird!");
                break;
            case 13:
                SwapObjects(normalLight, flickeringLight);
                StartCoroutine(FlickerLight());
                Debug.Log("Anomaly 13: Light flickers!");
                break;
            case 14:
                EnableAnomalyObject(shadowFigure);
                Debug.Log("Anomaly 14: Shadow figure appears!");
                break;
            case 15:
                SwapObjects(normalTable, upsideDownTable);
                Debug.Log("Anomaly 15: Table is upside down!");
                break;
            case 16:
                SwapObjects(normalWall, wallCracks);
                Debug.Log("Anomaly 16: Cracks appear on the wall!");
                break;
            case 17:
                EnableAnomalyObject(ghostlyWhisper);
                Debug.Log("Anomaly 17: Ghostly whispers can be heard!");
                break;
            case 18:
                SwapObjects(normalDoor, randomDoorMove);
                Debug.Log("Anomaly 18: A door moves randomly!");
                break;
            case 19:
                SwapObjects(normalTV, televisionStatic);
                Debug.Log("Anomaly 19: TV turns to static!");
                break;
            case 20:
                if (normalChair) normalChair.SetActive(false);
                Debug.Log("Anomaly 20: An object disappears!");
                break;
            case 21:
                StartCoroutine(ShakeRoom());
                Debug.Log("Anomaly 21: The room starts shaking!");
                break;
            case 22:
                SwapObjects(normalPlant, growingPlant);
                Debug.Log("Anomaly 22: A plant grows unnaturally!");
                break;
            case 23:
                EnableAnomalyObject(invisibleWall);
                Debug.Log("Anomaly 23: An invisible wall appears!");
                break;
            case 24:
                EnableAnomalyObject(bloodWriting);
                Debug.Log("Anomaly 24: Blood writing appears on the wall!");
                break;
            case 25:
                SwapObjects(normalMannequin, mannequinMove);
                Debug.Log("Anomaly 25: A mannequin moves on its own!");
                break;
        }
    }

    private void SwapObjects(GameObject normal, GameObject anomaly)
    {
        if (normal != null)
        {
            normal.SetActive(false);
        }
        EnableAnomalyObject(anomaly);
    }

    private void EnableAnomalyObject(GameObject anomaly)
    {
        if (anomaly != null)
        {
            anomaly.SetActive(true);
        }
    }

    private IEnumerator FlickerLight()
    {
        for (int i = 0; i < 5; i++)
        {
            if (flickeringLight != null)
            {
                flickeringLight.SetActive(!flickeringLight.activeSelf);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }

    private IEnumerator ShakeRoom()
    {
        Vector3 originalPosition = transform.position;
        for (int i = 0; i < 10; i++)
        {
            transform.position = originalPosition + Random.insideUnitSphere * 0.1f;
            yield return new WaitForSeconds(0.1f);
        }
        transform.position = originalPosition;
    }

    void OnUpButtonClick()
    {
        Debug.Log("Up button clicked - Checking current anomaly state!");
        // Always return player to start position when any button is pressed
        if (player != null)
        {
            player.position = playerStartPosition;
            Debug.Log("Player returned to starting position");
        }

        // Check current anomaly state before generating new one
        bool currentAnomalyState = hasAnomaly;
        
        if (currentAnomalyState)
        {
            Debug.Log("Anomaly detected - Up button will decrease floor!");
            DecreaseFloor();
            // Generate new state for next round
            hasAnomaly = CheckForAnomaly();
            CloseMenu();
        }
        else
        {
            Debug.Log("Wrong button! No anomaly detected - Use down button instead");
            ResetToTopFloor();
            // Generate new state for next round
            hasAnomaly = CheckForAnomaly();
            CloseMenu();
        }
    }

    void OnDownButtonClick()
    {
        Debug.Log("Down button clicked - Checking current anomaly state!");
        // Always return player to start position when any button is pressed
        if (player != null)
        {
            player.position = playerStartPosition;
            Debug.Log("Player returned to starting position");
        }

        // Check current anomaly state before generating new one
        bool currentAnomalyState = hasAnomaly;

        if (!currentAnomalyState)
        {
            Debug.Log("No anomaly detected - Down button will decrease floor!");
            DecreaseFloor();
            // Generate new state for next round
            hasAnomaly = CheckForAnomaly();
            CloseMenu();
        }
        else
        {
            Debug.Log("Wrong button! Anomaly detected - Use up button instead");
            ResetToTopFloor();
            // Generate new state for next round
            hasAnomaly = CheckForAnomaly();
            CloseMenu();
        }
    }

    private void DecreaseFloor()
    {
        if (currentFloor > 0)
        {
            currentFloor--;
            UpdateFloorDisplay();
            Debug.Log("Now on floor: " + currentFloor);

            // Check if we've reached floor 0
            if (currentFloor == 0)
            {
                // Load the next scene
                int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
                int nextSceneIndex = currentSceneIndex + 1;

                if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
                {
                    Debug.Log("Reached floor 0! Loading next scene...");
                    SceneManager.LoadScene(nextSceneIndex);
                }
                else
                {
                    Debug.LogWarning("Reached floor 0 but no next scene is available in build settings!");
                }
            }
        }
        else
        {
            Debug.Log("Already at floor 0!");
        }
    }

    private void UpdateFloorDisplay()
    {
        if (floorText != null)
        {
            floorText.text = $"Floor <color=#FF0000>{currentFloor}</color>"; // Added some basic styling
        }
    }

    private void ResetToTopFloor()
    {
        currentFloor = 10;
        UpdateFloorDisplay();
        Debug.Log("Reset to floor 10!");
    }

    private void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        if (menuCanvas != null)
        {
            menuCanvas.enabled = isMenuOpen;
        }
        if (menuPanel != null)
        {
            menuPanel.SetActive(isMenuOpen);
        }
        Debug.Log($"Toggling menu. Menu is now {(isMenuOpen ? "open" : "closed")}. Canvas enabled: {(menuCanvas ? menuCanvas.enabled : false)}, Panel active: {(menuPanel ? menuPanel.activeSelf : false)}");
    }

    private void CloseMenu()
    {
        isMenuOpen = false;
        if (menuCanvas != null)
        {
            menuCanvas.enabled = false;
        }
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
        Debug.Log("Player walked away - closing menu");
    }

    // Optional: Visualize the interaction range in the editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
} 