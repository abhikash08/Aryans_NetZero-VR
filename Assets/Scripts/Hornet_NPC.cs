using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;

public class NPCInteractable : MonoBehaviour
{
    [Header("Dialogue Settings")]
    public string[] dialogueLines;
    public float textDisplayTime = 3f;
    public TMP_Text subtitleText;

    [Header("Interaction Prompt")]
    public TMP_Text interactionPrompt;
    public string promptText = "Interact to Talk";
    public float interactionRadius = 3f;

    [Header("Bee Spawning")]
    public GameObject beePrefab;
    public float spawnDelayAfterDialogue = 2f;
    public float spawnInterval = 0.5f;
    public float spawnRadius = 5f;
    public float spawnHeightOffset = 1.5f;

    [Header("Swatter Settings")]
    public GameObject swatterPrefab;
    public Transform leftHandTransform;
    public Transform rightHandTransform;
    public float swatterYOffset = 0f;
    public float swatterZRotation = 0f;

    [Header("Post-Event Dialogue")]
    public string[] postEventDialogueLines;

    [Header("Score Settings")]
    public ScoreManager scoreManager;

    [Header("Sound Settings")]
    public AudioClip preBeeSpawnSound;  // The sound to play before bees start spawning
    private AudioSource audioSource;     // AudioSource component to play the sound

    private bool hasInteracted = false;
    private bool isDialogueActive = false;
    private bool playerInRange = false;
    private Transform playerTransform;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable simpleInteractable;
    private GameObject leftSwatter;
    private GameObject rightSwatter;
    private Coroutine beeSpawnCoroutine;

    void Start()
    {
        // Initialize AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            Debug.Log($"[{gameObject.name}] Added AudioSource component.");
        }

        // Setup collider for interaction
        SphereCollider interactionCollider = GetComponent<SphereCollider>();
        if (interactionCollider == null)
        {
            interactionCollider = gameObject.AddComponent<SphereCollider>();
            Debug.Log($"[{gameObject.name}] Added SphereCollider component.");
        }

        interactionCollider.isTrigger = true;
        interactionCollider.radius = interactionRadius;

        // Setup XR Interactable
        simpleInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        if (simpleInteractable == null)
        {
            simpleInteractable = gameObject.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
            Debug.Log($"[{gameObject.name}] Added XRSimpleInteractable component.");
        }
        
        simpleInteractable.interactionLayers = InteractionLayerMask.GetMask("Default");
        simpleInteractable.selectEntered.AddListener(OnInteract);

        // Bee prefab checks
        if (beePrefab == null)
        {
            Debug.LogWarning($"[{gameObject.name}] Bee prefab is not assigned! Please assign it in the Inspector.");
        }
        else
        {
            if (!beePrefab.GetComponent<BeeChaser>())
            {
                Debug.LogWarning($"[{gameObject.name}] Bee prefab does not have BeeChaser script! Bees won't move or destroy.");
            }
        }

        // Swatter prefab checks
        if (swatterPrefab == null)
        {
            Debug.LogWarning($"[{gameObject.name}] Swatter prefab is not assigned! Please assign it in the Inspector.");
        }
        else if (!swatterPrefab.CompareTag("Swat"))
        {
            Debug.LogWarning($"[{gameObject.name}] Swatter prefab does not have 'Swat' tag! Assigning tag.");
            swatterPrefab.tag = "Swat";
        }

        // Hand Transform checks
        if (leftHandTransform == null || rightHandTransform == null)
        {
            Debug.LogWarning($"[{gameObject.name}] Left or Right hand Transform is not assigned! Please assign them in the Inspector.");
        }

        // ScoreManager setup
    

        // Hide UI elements
        HideAllUI();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (playerTransform == null)
            {
                playerTransform = other.transform;
                Debug.Log($"[{gameObject.name}] Player entered interaction radius. Player position: {playerTransform.position}");
            }
            ShowPrompt();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            HidePrompt();
            Debug.Log($"[{gameObject.name}] Player exited interaction radius. Retaining playerTransform for spawning.");
        }
    }

    void ShowPrompt()
    {
        if (interactionPrompt != null && !hasInteracted)
        {
            interactionPrompt.text = promptText;
            interactionPrompt.gameObject.SetActive(true);
            Debug.Log($"[{gameObject.name}] Showing interaction prompt: {promptText}");
        }
    }

    void HidePrompt()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
            Debug.Log($"[{gameObject.name}] Hiding interaction prompt.");
        }
    }

    void HideAllUI()
    {
        if (subtitleText != null)
        {
            subtitleText.gameObject.SetActive(false);
            Debug.Log($"[{gameObject.name}] Hiding subtitle UI.");
        }
        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
            Debug.Log($"[{gameObject.name}] Hiding prompt UI.");
        }
    }

    private void OnInteract(SelectEnterEventArgs args)
    {
        if (hasInteracted || isDialogueActive || !playerInRange) return;

        Debug.Log($"[{gameObject.name}] Interaction triggered via XRSimpleInteractable.");
        Interact();
    }

    public void Interact()
    {
        if (hasInteracted || isDialogueActive) return;

        HidePrompt();
        StartCoroutine(StartDialogue());
    }

    private IEnumerator StartDialogue()
    {
        hasInteracted = true;
        isDialogueActive = true;
        Debug.Log($"[{gameObject.name}] Starting initial dialogue sequence.");

        if (subtitleText != null)
        {
            subtitleText.gameObject.SetActive(true);
            Debug.Log($"[{gameObject.name}] Showing subtitle UI for initial dialogue.");
        }

        // Display initial dialogue
        foreach (string line in dialogueLines)
        {
            if (subtitleText != null)
            {
                subtitleText.text = line;
                Debug.Log($"[{gameObject.name}] Displaying initial dialogue line: {line}");
            }
            yield return new WaitForSeconds(textDisplayTime);
        }

        // Play sound before spawning bees
        if (preBeeSpawnSound != null && audioSource != null)
        {
            Debug.Log($"[{gameObject.name}] Playing pre-bee spawn sound.");
            audioSource.PlayOneShot(preBeeSpawnSound);  // Play the sound once
            yield return new WaitForSeconds(preBeeSpawnSound.length);  // Wait for the sound to finish
        }

        // Delay before spawning bees and attaching swatters
        if (spawnDelayAfterDialogue > 0)
        {
            Debug.Log($"[{gameObject.name}] Waiting {spawnDelayAfterDialogue} seconds before starting bee spawning and attaching swatters.");
            yield return new WaitForSeconds(spawnDelayAfterDialogue);
        }

        // Attach swatters to hands
        if (swatterPrefab != null && leftHandTransform != null && rightHandTransform != null)
        {
            leftSwatter = Instantiate(swatterPrefab, leftHandTransform);
            leftSwatter.transform.localPosition = new Vector3(0, swatterYOffset, 0);
            leftSwatter.transform.localRotation = Quaternion.Euler(0, 90, swatterZRotation);
            leftSwatter.tag = "Swat";  // Ensure instantiated swatter has Swat tag
            Debug.Log($"[{gameObject.name}] Attached swatter to left hand: {leftHandTransform.name} with Y offset: {swatterYOffset}, Y rotation: 90, Z rotation: {swatterZRotation}");

            rightSwatter = Instantiate(swatterPrefab, rightHandTransform);
            rightSwatter.transform.localPosition = new Vector3(0, swatterYOffset, 0);
            rightSwatter.transform.localRotation = Quaternion.Euler(0, 90, swatterZRotation);
            rightSwatter.tag = "Swat";  // Ensure instantiated swatter has Swat tag
            Debug.Log($"[{gameObject.name}] Attached swatter to right hand: {rightHandTransform.name} with Y offset: {swatterYOffset}, Y rotation: 90, Z rotation: {swatterZRotation}");
        }

        // Spawn bees
        if (beePrefab != null && playerTransform != null)
        {
            Debug.Log($"[{gameObject.name}] Starting bee spawning with interval: {spawnInterval}s, radius: {spawnRadius}, height offset: {spawnHeightOffset} for 60 seconds.");
            if (scoreManager != null)
            {
                scoreManager.ShowScoreUI();
            }
            beeSpawnCoroutine = StartCoroutine(SpawnBees());
        }

        yield return new WaitForSeconds(60f);

        // Stop bee spawning and cleanup
        if (beeSpawnCoroutine != null)
        {
            StopCoroutine(beeSpawnCoroutine);
            beeSpawnCoroutine = null;
            Debug.Log($"[{gameObject.name}] Bee spawning stopped after 60 seconds.");
        }
        if (scoreManager != null)
        {
            scoreManager.HideScoreUI();
        }
        if (leftSwatter != null)
        {
            Destroy(leftSwatter);
            Debug.Log($"[{gameObject.name}] Destroyed left swatter.");
        }
        if (rightSwatter != null)
        {
            Destroy(rightSwatter);
            Debug.Log($"[{gameObject.name}] Destroyed right swatter.");
        }

        // Post-event dialogue
        if (postEventDialogueLines != null && postEventDialogueLines.Length > 0)
        {
            isDialogueActive = true;
            Debug.Log($"[{gameObject.name}] Starting post-event dialogue sequence.");

            if (subtitleText != null)
            {
                subtitleText.gameObject.SetActive(true);
                Debug.Log($"[{gameObject.name}] Showing subtitle UI for post-event dialogue.");
            }

            foreach (string line in postEventDialogueLines)
            {
                if (subtitleText != null)
                {
                    subtitleText.text = line;
                    Debug.Log($"[{gameObject.name}] Displaying post-event dialogue line: {line}");
                }
                yield return new WaitForSeconds(textDisplayTime);
            }

            if (subtitleText != null)
            {
                subtitleText.gameObject.SetActive(false);
                Debug.Log($"[{gameObject.name}] Hiding subtitle UI after post-event dialogue.");
            }

            isDialogueActive = false;
            Debug.Log($"[{gameObject.name}] Post-event dialogue sequence completed.");
        }
    }

    private IEnumerator SpawnBees()
    {
        float elapsedTime = 0f;
        while (elapsedTime < 60f)
        {
            if (beePrefab != null && playerTransform != null)
            {
                Vector3 spawnCenter = playerTransform.position + new Vector3(0, spawnHeightOffset, 0);
                Vector3 randomDirection = Random.insideUnitSphere.normalized;
                randomDirection.y = Mathf.Abs(randomDirection.y);
                float randomDistance = spawnRadius * Mathf.Pow(Random.value, 0.5f);
                Vector3 spawnOffset = randomDirection * randomDistance;
                Vector3 spawnPosition = spawnCenter + spawnOffset;

                GameObject bee = Instantiate(beePrefab, spawnPosition, Quaternion.identity);
                Debug.Log($"[{gameObject.name}] Spawned bee at position: {spawnPosition}, relative to player at: {playerTransform.position}, spawn center: {spawnCenter}");
            }
            else
            {
                Debug.LogWarning($"[{gameObject.name}] Cannot spawn bee: beePrefab or playerTransform is null!");
                break;
            }

            elapsedTime += spawnInterval;
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void OnDestroy()
    {
        if (simpleInteractable != null)
        {
            simpleInteractable.selectEntered.RemoveListener(OnInteract);
            Debug.Log($"[{gameObject.name}] Cleaned up XRSimpleInteractable listener.");
        }
        if (beeSpawnCoroutine != null)
        {
            StopCoroutine(beeSpawnCoroutine);
            Debug.Log($"[{gameObject.name}] Stopped bee spawning coroutine on destroy.");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
