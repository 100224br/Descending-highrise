using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ElevatorSystem : MonoBehaviour
{
    [Header("Elevator Settings")]
    [SerializeField] private int totalFloors = 10;
    [SerializeField] private int currentFloor = 10;
    [SerializeField] private int anomalyFloor = 5; // Random floor where anomaly is located
    [SerializeField] private Transform[] floorPositions; // Array of floor positions in the scene

    [Header("UI Elements")]
    [SerializeField] private GameObject elevatorUI;
    [SerializeField] private Button upButton;
    [SerializeField] private Button downButton;
    [SerializeField] private TextMeshProUGUI floorText;

    private bool playerInRange = false;
    private GameObject player;

    private void Start()
    {
        // Hide UI at start
        elevatorUI.SetActive(false);
        
        // Set up button listeners
        upButton.onClick.AddListener(GoUp);
        downButton.onClick.AddListener(GoDown);
        
        // Randomly select anomaly floor (1-9, excluding floor 10)
        anomalyFloor = Random.Range(1, 10);
        Debug.Log("Anomaly is on floor " + anomalyFloor);
        
        // Update floor text
        UpdateFloorText();
    }

    private void Update()
    {
        // Check for F key press when player is in range
        if (playerInRange && Input.GetKeyDown(KeyCode.F))
        {
            ToggleElevatorUI();
        }
    }

    private void ToggleElevatorUI()
    {
        elevatorUI.SetActive(!elevatorUI.activeSelf);
        
        // Update button states based on current floor
        UpdateButtonStates();
    }

    private void UpdateButtonStates()
    {
        // Disable up button on top floor
        upButton.interactable = (currentFloor < totalFloors);
        
        // Disable down button on bottom floor
        downButton.interactable = (currentFloor > 1);
    }

    private void UpdateFloorText()
    {
        floorText.text = "Floor: " + currentFloor;
    }

    private void GoUp()
    {
        if (currentFloor < totalFloors)
        {
            currentFloor++;
            MoveToFloor();
        }
    }

    private void GoDown()
    {
        if (currentFloor > 1)
        {
            currentFloor--;
            MoveToFloor();
        }
    }

    private void MoveToFloor()
    {
        // Apply anomaly rules
        if (currentFloor == anomalyFloor)
        {
            // If player reaches anomaly floor, move down one floor
            Debug.Log("Found anomaly! Moving one floor down.");
            currentFloor--;
        }
        else if (currentFloor != 10)
        {
            // If player reaches a non-anomaly floor (except floor 10), send back to floor 10
            Debug.Log("No anomaly here. Returning to floor 10.");
            currentFloor = 10;
        }

        // Update UI
        UpdateFloorText();
        UpdateButtonStates();
        
        // Move player to the new floor position
        if (player != null && floorPositions.Length >= totalFloors)
        {
            // -1 because array is 0-indexed but floors start at 1
            player.transform.position = floorPositions[currentFloor - 1].position;
        }
    }

    // Detect when player enters elevator trigger area
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player = other.gameObject;
        }
    }

    // Detect when player exits elevator trigger area
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            elevatorUI.SetActive(false);
        }
    }
} 