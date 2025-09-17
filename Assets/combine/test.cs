using UnityEngine;
 
public class RoomAnomaly : MonoBehaviour
{
    private bool anomalyTriggered = false;
    private bool playerInside = false;
 
    [Header("Chairs")]
    public GameObject normalChair;
    public GameObject floatingChair;
 
    [Header("Paintings")]
    public GameObject normalPainting;
    public GameObject weirdPainting;
 
    [Header("Lights")]
    public GameObject normalLight;
    public GameObject flickeringLight;
 
    [Header("Other Anomalies")]
    public GameObject shadowFigure;
    public GameObject normalTable, upsideDownTable;
    public GameObject normalWall, wallCracks;
    public GameObject normalTV, televisionStatic;
    public GameObject normalDoor, randomDoorMove;
    public GameObject normalPlant, growingPlant;
    public GameObject normalMannequin, mannequinMove;
    public GameObject bloodWriting, invisibleWall, ghostlyWhisper, shakingRoom;
 
    private void Start()
    {
        DisableAnomalies();
    }
 
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            EnterRoom();
        }
    }
 
    private void EnterRoom()
    {
        if (anomalyTriggered) return;
 
       // int randomChance = 11; // Force anomaly 11 for testing
        int randomChance = Random.Range(1, 26); // Use this for full randomness
 
        if (randomChance > 10)
        {
            TriggerAnomaly(randomChance);
        }
        else
        {
            Debug.Log("No anomaly occurred. Normal objects should stay visible.");
        }
    }
 
    private void TriggerAnomaly(int anomalyType)
    {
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
                if (normalChair) normalChair.SetActive(false); // Random object disappears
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
            normal.SetActive(false);  // Disable normal object
            Debug.Log("Normal object disabled: " + normal.name);
        }
        else
        {
            Debug.LogWarning("Normal object is null.");
        }
 
        EnableAnomalyObject(anomaly);  // Enable anomaly object
    }
 
    private void EnableAnomalyObject(GameObject anomaly)
    {
        if (anomaly != null)
        {
            anomaly.SetActive(true);
            Debug.Log("Enabled anomaly object: " + anomaly.name);
            if (floatingChair) {
                Debug.Log("FloatingChair position: " + floatingChair.transform.position);
                Renderer renderer = floatingChair.GetComponent<Renderer>();
                if (renderer) {
                    Debug.Log("FloatingChair has renderer and is: " + (renderer.enabled ? "enabled" : "disabled"));
                } else {
                    Debug.Log("FloatingChair has NO renderer component!");
                }
            }
        }
        else
        {
            Debug.LogWarning("Anomaly object is missing or not assigned in the Inspector!");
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
    }
 
    private System.Collections.IEnumerator FlickerLight()
    {
        for (int i = 0; i < 5; i++)
        {
            flickeringLight.SetActive(!flickeringLight.activeSelf);
            yield return new WaitForSeconds(0.5f);
        }
    }
 
    private System.Collections.IEnumerator ShakeRoom()
    {
        Vector3 originalPosition = transform.position;
        for (int i = 0; i < 10; i++)
        {
            transform.position = originalPosition + Random.insideUnitSphere * 0.1f;
            yield return new WaitForSeconds(0.1f);
        }
        transform.position = originalPosition;
    }
 
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            Debug.Log("Player entered the room. Press 'E' to check for anomalies.");
        }
    }
 
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}