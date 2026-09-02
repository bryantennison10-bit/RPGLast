using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.SceneManagement;

namespace AdvancedRogueLikeandPuzzleSystem
{
    public class GameCanvas_Controller : MonoBehaviour
    {
        public GameObject MirrorUI;
        public GameObject Text_Warning;
        public GameObject Text_Grabbed;

        public Image Image_Health;
        public Image Image_Mana;
        public Image Image_Experience;
        public Text Text_Coin;
        public Text Text_InteractionKey;

        public GameObject Text_Level;
        public Image Image_Level;
        public GameObject Text_Name;
        public Image Image_Profile;

        public GameObject GamePlayPanel;
        public GameObject GameOverPanel;
        public GameObject Panel_Warning;
        public GameObject TutorialPanel;
        public GameObject Panel_Upgrade;

        [Header("Caravan Upgrade System")]
        public GameObject[] caravanPrefabs = new GameObject[3]; // Level 1, 2, 3
        public GameObject currentWagonInScene; // Assign your current wagon in Inspector
        public int currentCaravanLevel = 1;
        public int caravanUpgradeCost = 100; // Cost to upgrade
        private GameObject currentCaravanInstance;
        
        [Header("Experience System")]
        public int itemsTaken = 0;
        public int itemsNeededForFull = 5;

        private int manaPotionCount = 0;

        public AudioSource audioSource;
        public GameObject Panel_EnemyStatusInfo;
        public Image Image_EnemyHealth;
        public Text Text_EnemyName;

        public Image Image_Damage;
        public Color Damage_Effect_Color;

        public GameObject Image_Health_Potion;
        public GameObject Image_Mana_Potion;
        public static GameCanvas_Controller instance;

        public GameObject Joystick;
        public GameObject Touchpad;
        public GameObject Button_Jump;
        public GameObject Button_Interact;
        public GameObject Button_Hit;
        public GameObject Button_Shield;
        public GameObject Button_Sprint;
        public GameObject Button_Pause;


        private void Awake()
        {
            instance = this;
        }

        void Start()
        {
            Update_Health_Bar();
            Update_Text_Coin();
            Update_Experience_Bar();
            Text_InteractionKey.text = GameManager.Instance.Keycode_Interact.ToString();
            
            // Store reference to existing level 1 wagon
            if (currentWagonInScene != null)
            {
                currentCaravanInstance = currentWagonInScene;
            }
            else
            {
                WagonMovement existingWagon = FindObjectOfType<WagonMovement>();
                if (existingWagon != null)
                {
                    currentCaravanInstance = existingWagon.gameObject;
                    currentWagonInScene = existingWagon.gameObject;
                }
            }
            
            // Hide tutorial panel at start
            if (TutorialPanel != null)
            {
                TutorialPanel.SetActive(false);
                StartCoroutine(Show_Tutorial_Popup());
            }
        }

        IEnumerator Show_Tutorial_Popup()
        {
            // Wait 3 seconds after game starts
            yield return new WaitForSeconds(3f);
            
            // Show tutorial panel
            if (TutorialPanel != null)
            {
                TutorialPanel.SetActive(true);
                Time.timeScale = 0; // Pause game
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }

        public void Click_Button_Close_Tutorial()
        {
            if (TutorialPanel != null)
            {
                TutorialPanel.SetActive(false);
                Time.timeScale = 1; // Resume game
                
                if (GameManager.Instance.controllerType == ControllerType.KeyboardMouse)
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;
                }
            }
        }

        public void Configure_For_PCConsole()
        {
            Joystick.SetActive(false);
            Touchpad.SetActive(false);
            Button_Sprint.SetActive(false);
            Button_Jump.SetActive(false);
            Button_Interact.SetActive(false);
            Button_Pause.SetActive(false);
            Button_Hit.SetActive(false);
            Button_Shield.SetActive(false);
        }

        public void Click_Button_Sprint()
        {
            ThirdPersonController.Instance.Sprint_Now();
        }

        public IEnumerator Show_GameOver_Panel()
        {
            yield return new WaitForSeconds(3);
            GameOverPanel.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0;
        }

        public void Show_MirrorUI(bool decision)
        {
            if(GameManager.Instance.controllerType == ControllerType.KeyboardMouse)
            {
                MirrorUI.SetActive(decision);
            }
        }

        public void Configure_For_Mobile()
        {
            Joystick.SetActive(true);
            Touchpad.SetActive(true);
            Button_Sprint.SetActive(true);
            Button_Pause.SetActive(true);
            Button_Jump.SetActive(true);
        }

        public void Click_Interact_Button()
        {
            HeroController.instance.CheckInteractionInputsForMobile();
        }

        public void Click_Hit_Button()
        {
            HeroController.instance.Hit();
        }

        public void Click_Button_Pause()
        {
            PauseTheGame();
        }

        public void Click_Defend_Button()
        {
            HeroController.instance.Defend();
        }

        public void Click_Button_Potion(int i)
        {
            HeroController.instance.CheckPotionInputsForMobile(i);
        }

        public void Hide_Button_Shield()
        {
            Button_Shield.SetActive(false);
        }

        public void Show_Button_Shield()
        {
            if (GameManager.Instance.controllerType == ControllerType.Mobile)
            {
                Button_Shield.SetActive(true);
            }
        }

        public void Show_Button_Interact()
        {
            Button_Interact.SetActive(true);
        }

        public void Hide_Button_Interact()
        {
            Button_Interact.SetActive(false);
        }

        public void Hide_Button_Hit()
        {
            Button_Hit.SetActive(false);
        }

        public void Show_Button_Hit()
        {
            if (GameManager.Instance.controllerType == ControllerType.Mobile)
            {
                Button_Hit.SetActive(true);
            }
        }

        public void Click_Button_Jump()
        {
            HeroController.instance.thirdPersonController.JumpNow();
        }

        public void Update_Mana_Bar(int Spended)
        {
            Image_Mana.gameObject.SetActive(true);
            HeroController.instance.Mana = HeroController.instance.Mana - Spended;
            float newResult = (float)(HeroController.instance.Mana / HeroController.instance.TotalMana);
            Image_Mana.fillAmount = newResult;
        }

        public void Update_Experience_Bar()
        {
            if (Image_Experience != null)
            {
                float newResult = (float)itemsTaken / itemsNeededForFull;
                Image_Experience.fillAmount = newResult;
            }
        }
        
        public void OnItemTaken()
        {
            itemsTaken++;
            if (itemsTaken > itemsNeededForFull)
            {
                itemsTaken = itemsNeededForFull;
            }
            Update_Experience_Bar();
        }

        public GameObject Panel_Pause;

        public void PauseTheGame()
        {
            if (GameOverPanel.activeSelf) return;
            Panel_Pause.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0;
            if(GameManager.Instance.controllerType == ControllerType.Mobile)
            {
                Button_Pause.SetActive(false);
            }
        }

        public void Click_Button_Continue()
        {
            if (GameOverPanel.activeSelf) return;
            Panel_Pause.SetActive(false);
            Time.timeScale = 1;
            if (GameManager.Instance.controllerType == ControllerType.Mobile)
            {
                Button_Pause.SetActive(true);
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.None;
            }
        }

        public void Click_Button_Quit()
        {
            Debug.Log("Quit button clicked - Closing game...");
            
            #if UNITY_EDITOR
                // Stop playing in editor
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                // Quit application in build
                Application.Quit();
            #endif
        }

        private void Update()
        {
            // Check if tutorial panel is active and any key is pressed
            if (TutorialPanel != null && TutorialPanel.activeSelf && Input.anyKeyDown)
            {
                Click_Button_Close_Tutorial();
                return;
            }
            
            if(GameManager.Instance.escapeAction.WasReleasedThisFrame())
            {
                if (Time.timeScale == 0)
                {
                    Click_Button_Continue();
                }
                else
                {
                    PauseTheGame();
                }
            }
        }

        public void Click_Button_RestartGame()
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Update_ProfileDetails(string name, Sprite profileImage)
        {
            Text_Name.GetComponentInChildren<Text>().text = name;
            Image_Profile.sprite = profileImage;
        }

        public void Show_Grabbed_Text(string itemName)
        {
            Text_Grabbed.SetActive(false);
            Text_Grabbed.GetComponentInChildren<Text>().text = "- " + itemName.ToUpper();
            Text_Grabbed.SetActive(true);
            StopCoroutine(Hide_Grabbed_TextAsync());
            StartCoroutine(Hide_Grabbed_TextAsync());
        }

        IEnumerator Hide_Grabbed_TextAsync()
        {
            yield return new WaitForSeconds(2);
            Text_Grabbed.SetActive(false);
        }

        public void Update_Text_Coin()
        {
            Text_Coin.text = PlayerPrefs.GetInt("Coin").ToString();
        }

        public void Show_Image_Potion(PotionType potionType)
        {
            switch (potionType)
            {
                case PotionType.Health:
                    Image_Health_Potion.SetActive(true);
                    break;
                case PotionType.Mana:
                    Image_Mana_Potion.SetActive(true);
                    break;
            }
        }

        public void Hide_Image_Potion(PotionType potionType)
        {
            switch (potionType)
            {
                case PotionType.Health:
                    Image_Health_Potion.SetActive(false);
                    break;
                case PotionType.Mana:
                    Image_Mana_Potion.SetActive(false);
                    break;
            }
        }

        public void Update_Health_Bar()
        {
            if (HeroController.instance != null)
            {
                float newResult = (float)(HeroController.instance.Health / HeroController.instance.TotalHealth);
                Image_Health.fillAmount = newResult;
            }
        }

        public void Show_Damage_Effect()
        {
            Image_Damage.color = Color.clear;
            AdvancedTPSCamera.Instance.fCamShakeImpulse = 0.25f;
            Image_Damage.color = Damage_Effect_Color;
            StartCoroutine(ResetDamageImageColor());
        }

        IEnumerator ResetDamageImageColor()
        {
            yield return new WaitForSeconds(0.5f);
            Image_Damage.color = Color.clear;
        }

        public void Show_Warning(String text)
        {
            Panel_Warning.SetActive(true);
            Panel_Warning.transform.GetChild(0).GetComponent<Text>().text = text;
            StopCoroutine(Hide_Warning());
            StartCoroutine(Hide_Warning());
        }

        IEnumerator Hide_Warning()
        {
            yield return new WaitForSeconds(1.5f);
            Panel_Warning.SetActive(false);
        }

        public void Show_EnemyHealthPanel(string name, int health, float totalhealth)
        {
            Panel_EnemyStatusInfo.SetActive(true);
            float newResult = (health > 0 ? (float)(health / totalhealth) : 0);
            Image_EnemyHealth.fillAmount = newResult;
            Text_EnemyName.text = name;
            StopCoroutine(Hide_Panel_EnemyStatus());
            StartCoroutine(Hide_Panel_EnemyStatus());
        }

        IEnumerator Hide_Panel_EnemyStatus()
        {
            yield return new WaitForSeconds(4);
            Panel_EnemyStatusInfo.SetActive(false);
        }

        public void IncrementManaPotionCount()
        {
            manaPotionCount++;
            if (manaPotionCount >= 5)
            {
                Show_Upgrade_Panel();
                manaPotionCount = 0;
            }
        }

        public void Show_Upgrade_Panel()
        {
            if (Panel_Upgrade != null)
            {
                Panel_Upgrade.SetActive(true);
                Time.timeScale = 0;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                
                // Reset experience bar
                HeroController.instance.Experience = 0;
                Update_Experience_Bar();
            }
        }

        public void Click_Button_Close_Upgrade()
        {
            if (Panel_Upgrade != null)
            {
                Panel_Upgrade.SetActive(false);
                Time.timeScale = 1;
                if (GameManager.Instance.controllerType == ControllerType.KeyboardMouse)
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;
                }
            }
        }

        public void Click_Button_Upgrade_PlayerSpeed()
        {
            // Increase player speed by 2
            HeroController.instance.Speed += 2f;
            HeroController.instance.SprintSpeed += 2f;
            HeroController.instance.thirdPersonController.MoveSpeed = HeroController.instance.Speed;
            HeroController.instance.thirdPersonController.SprintSpeed = HeroController.instance.SprintSpeed;
            
            Show_Grabbed_Text("Player Speed Upgraded!");
            Click_Button_Close_Upgrade();
        }

        public void Click_Button_Upgrade_PlayerHealth()
        {
            // Increase player max health by 20
            HeroController.instance.TotalHealth += 20;
            HeroController.instance.Health = (int)HeroController.instance.TotalHealth;
            Update_Health_Bar();
            
            Show_Grabbed_Text("Player Health Upgraded!");
            Click_Button_Close_Upgrade();
        }

        public void Click_Button_Upgrade_WagonHealth()
        {
            // Increase wagon health by 30
            if (CubeHealth.instance != null)
            {
                CubeHealth.instance.maxHealth += 30;
                CubeHealth.instance.currentHealth = CubeHealth.instance.maxHealth;
                Show_Grabbed_Text("Wagon Health Upgraded!");
            }
            Click_Button_Close_Upgrade();
        }

        public void Click_Button_Upgrade_WagonSpeed()
        {
            // Increase wagon speed by 1.5
            WagonMovement wagon = FindObjectOfType<WagonMovement>();
            if (wagon != null)
            {
                wagon.moveSpeed += 1.5f;
                Show_Grabbed_Text("Wagon Speed Upgraded!");
            }
            Click_Button_Close_Upgrade();
        }

        public void Click_Button_Upgrade_Caravan()
        {
            Debug.Log("Click_Button_Upgrade_Caravan called! Current level: " + currentCaravanLevel);
            
            // Check if we can upgrade
            if (currentCaravanLevel >= 3)
            {
                Show_Grabbed_Text("Caravan already at maximum level!");
                return;
            }

            // Get current caravan position and rotation to preserve it
            Vector3 currentPosition = Vector3.zero;
            Quaternion currentRotation = Quaternion.identity;
            GameObject wagonToReplace = null;
            
            // Priority 1: Use tracked instance
            if (currentCaravanInstance != null)
            {
                wagonToReplace = currentCaravanInstance;
            }
            // Priority 2: Use manually assigned wagon
            else if (currentWagonInScene != null)
            {
                wagonToReplace = currentWagonInScene;
            }
            // Priority 3: Find by WagonMovement script
            else
            {
                WagonMovement existingWagon = FindObjectOfType<WagonMovement>();
                if (existingWagon != null)
                {
                    wagonToReplace = existingWagon.gameObject;
                }
            }
            
            // If we found a wagon, get its transform and destroy it
            if (wagonToReplace != null)
            {
                currentPosition = wagonToReplace.transform.position;
                currentRotation = wagonToReplace.transform.rotation;
                Debug.Log($"Replacing wagon: {wagonToReplace.name} at position {currentPosition}");
                Destroy(wagonToReplace);
            }
            else
            {
                Debug.LogError("No existing wagon found! Assign wagon in Inspector or make sure wagon has WagonMovement script.");
                Show_Grabbed_Text("No wagon found to upgrade!");
                return;
            }

            // Upgrade to next level
            currentCaravanLevel++;

            // Instantiate new caravan with same position and rotation (scale from prefab)
            if (caravanPrefabs[currentCaravanLevel - 1] != null)
            {
                currentCaravanInstance = Instantiate(caravanPrefabs[currentCaravanLevel - 1], currentPosition, currentRotation);
                currentWagonInScene = currentCaravanInstance; // Update reference
                Show_Grabbed_Text($"Caravan upgraded to Level {currentCaravanLevel}!");
                
                Debug.Log($"Caravan upgraded to level {currentCaravanLevel} at position {currentPosition}");
            }
            else
            {
                Debug.LogError($"Caravan prefab for level {currentCaravanLevel} is not assigned in Inspector!");
            }

            Click_Button_Close_Upgrade();
        }


    }
}