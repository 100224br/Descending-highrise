using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorUI : MonoBehaviour
{
    // This script is attached to the UI Canvas
    // Make sure Canvas Scaler is set to Scale with Screen Size
    
    private void Awake()
    {
        // Make sure UI starts hidden
        gameObject.SetActive(false);
    }
} 