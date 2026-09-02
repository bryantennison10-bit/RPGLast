using UnityEngine;

namespace AdvancedRogueLikeandPuzzleSystem
{
    public class CubeHealth : MonoBehaviour
    {
        public static CubeHealth instance;
        
        [Header("Cube Health Settings")]
        public string cubeName = "Cube";
        public int maxHealth = 100;
        [HideInInspector]
        public int currentHealth;
        
        [Header("Visual Effects")]
        public Color normalColor = Color.white;
        public Color damageColor = Color.red;
        public Color criticalColor = Color.yellow;
        private Renderer cubeRenderer;
        private Color originalColor;
        
        [Header("Audio")]
        public AudioSource audioSource;
        public AudioClip[] damageClips;
        public AudioClip destroyClip;
        
        [Header("Destruction Settings")]
        public GameObject destroyEffect;
        public bool destroyOnZeroHealth = true;
        public float destroyDelay = 2f;
        
        private bool isDestroyed = false;

        void Awake()
        {
            instance = this;
            currentHealth = maxHealth;
        }

        void Start()
        {
            cubeRenderer = GetComponent<Renderer>();
            // If no renderer on parent, try to get from first child
            if (cubeRenderer == null)
            {
                cubeRenderer = GetComponentInChildren<Renderer>();
            }
            
            if (cubeRenderer != null)
            {
                originalColor = cubeRenderer.material.color;
            }
            
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
        }

        public void GetDamage(int damage)
        {
            if (isDestroyed)
                return;

            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);

            Debug.Log($"{cubeName} took {damage} damage. Current health: {currentHealth}/{maxHealth}");

            // Update UI
            GameCanvas_Controller.instance.Show_EnemyHealthPanel(cubeName, currentHealth, maxHealth);

            // Visual feedback
            UpdateVisuals();

            // Play damage sound
            PlayDamageSound();

            // Check if destroyed
            if (currentHealth <= 0 && !isDestroyed)
            {
                Debug.Log($"{cubeName} health reached 0! Destroying...");
                DestroyCube();
            }
        }

        private void UpdateVisuals()
        {
            if (cubeRenderer == null)
                return;

            float healthPercent = (float)currentHealth / maxHealth;

            if (healthPercent <= 0.3f)
            {
                cubeRenderer.material.color = criticalColor;
            }
            else if (healthPercent <= 0.6f)
            {
                cubeRenderer.material.color = damageColor;
            }
            else
            {
                cubeRenderer.material.color = normalColor;
            }

            // Return to original color after a brief moment
            StartCoroutine(ResetColor());
        }

        System.Collections.IEnumerator ResetColor()
        {
            yield return new WaitForSeconds(0.2f);
            if (cubeRenderer != null && currentHealth > 0)
            {
                cubeRenderer.material.color = originalColor;
            }
        }

        private void PlayDamageSound()
        {
            if (audioSource != null && damageClips != null && damageClips.Length > 0)
            {
                audioSource.clip = damageClips[Random.Range(0, damageClips.Length)];
                audioSource.Play();
            }
        }

        private void DestroyCube()
        {
            Debug.Log($"DestroyCube called for {cubeName}. isDestroyed: {isDestroyed}");
            
            isDestroyed = true;

            // Start coroutine for delayed game over
            StartCoroutine(DestroySequence());
        }

        System.Collections.IEnumerator DestroySequence()
        {
            // Play destroy sound
            if (audioSource != null && destroyClip != null)
            {
                audioSource.clip = destroyClip;
                audioSource.Play();
            }

            // Spawn destroy effect
            if (destroyEffect != null)
            {
                Instantiate(destroyEffect, transform.position, Quaternion.identity);
            }

            // Start the Game Over coroutine on GameCanvas_Controller BEFORE destroying
            if (GameCanvas_Controller.instance != null)
            {
                Debug.Log("Starting Game Over coroutine on GameCanvas...");
                GameCanvas_Controller.instance.StartCoroutine(ShowGameOverAfterDelay(1f));
            }
            else
            {
                Debug.LogError("GameCanvas_Controller.instance is NULL!");
            }

            // Destroy or disable the wagon NOW
            if (destroyOnZeroHealth)
            {
                Debug.Log($"Destroying {cubeName} now...");
                Destroy(gameObject);
            }
            else
            {
                Debug.Log($"Deactivating {cubeName}...");
                gameObject.SetActive(false);
            }

            yield break;
        }

        System.Collections.IEnumerator ShowGameOverAfterDelay(float delay)
        {
            Debug.Log($"ShowGameOverAfterDelay coroutine started, waiting {delay} seconds...");
            
            // Wait on a different object that won't be destroyed
            yield return new WaitForSecondsRealtime(delay);

            Debug.Log("Delay finished! Showing Game Over Panel now!");

            // NOW show Game Over Panel
            if (GameCanvas_Controller.instance != null)
            {
                GameCanvas_Controller.instance.GameOverPanel.SetActive(true);
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                Time.timeScale = 0;
                Debug.Log("Game Over Panel activated!");
            }
            else
            {
                Debug.LogError("GameCanvas_Controller.instance became NULL!");
            }
        }

        public void Heal(int amount)
        {
            if (isDestroyed)
                return;

            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            GameCanvas_Controller.instance.Show_EnemyHealthPanel(cubeName, currentHealth, maxHealth);
            UpdateVisuals();
        }

        public bool IsDestroyed()
        {
            return isDestroyed;
        }

        // Display current health in inspector
        void OnGUI()
        {
            if (!isDestroyed)
            {
                Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2);
                if (screenPos.z > 0)
                {
                    GUI.Label(new Rect(screenPos.x - 50, Screen.height - screenPos.y - 20, 100, 20), 
                        $"{cubeName}: {currentHealth}/{maxHealth}");
                }
            }
        }
    }
}
