using UnityEngine;
using TMPro;

public class DoorInteraction : MonoBehaviour
{
    [Header("Door Rotation")]
    public float openAngle = 90f;
    public float openSpeed = 4f;

    [Header("UI Prompt")]
    public GameObject interactPromptUI; // I-drag dito ang DoorInteraction UI object
    public TMP_Text promptText;         // I-drag dito ang DoorInteraction TextMeshPro

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip openSound;
    public AudioClip closeSound;

    private bool isOpen = false;
    private bool playerNearby = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Awake()
    {
        if (interactPromptUI != null)
            interactPromptUI.SetActive(false);
    }

    void Start()
    {
        if (promptText == null && interactPromptUI != null)
            promptText = interactPromptUI.GetComponentInChildren<TMP_Text>(true);

        closedRotation = transform.rotation;
        openRotation = Quaternion.AngleAxis(openAngle, Vector3.up) * closedRotation;

        if (interactPromptUI != null)
            interactPromptUI.SetActive(false);
    }

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            isOpen = !isOpen;
            PlayDoorSound();
            UpdatePromptText();
        }

        Quaternion targetRotation = isOpen ? openRotation : closedRotation;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * openSpeed
        );
    }

    void PlayDoorSound()
    {
        if (audioSource == null) return;

        AudioClip clipToPlay = isOpen ? openSound : closeSound;
        if (clipToPlay != null)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(clipToPlay);
        }
    }

    void UpdatePromptText()
    {
        if (promptText != null)
        {
            promptText.text = isOpen ? "Press [E] to Close" : "Press [E] to Open";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            if (interactPromptUI != null)
            {
                UpdatePromptText();
                interactPromptUI.SetActive(true);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && !playerNearby)
        {
            playerNearby = true;
            if (interactPromptUI != null)
            {
                UpdatePromptText();
                interactPromptUI.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            if (interactPromptUI != null)
                interactPromptUI.SetActive(false);
        }
    }
}