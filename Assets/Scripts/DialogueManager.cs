
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

[System.Serializable]
public class NamedCharacterDialogue
{
    public string characterId;
    public string characterName;
    public Sprite portrait;

    [Header("Story Progression")]
    [TextArea(2, 5)]
    public string beginning;

    [TextArea(2, 5)]
    public string middle;

    [TextArea(2, 5)]
    public string ending;

    [Header("Reward")]
    public UnityEvent onStoryCompleted;
}

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public Image characterPortrait;
    public TMP_Text characterNameText;
    public TMP_Text dialogueText;
    public GameObject gameplayPanel;
    public GameObject u_button1;
    public GameObject u_button2;
    public GameObject u_button3;
    public GameObject u_button4;    
    public GameObject u_button5;
    public TMP_Text upgradeText;
    public GameObject resume;

    [Header("Unnamed Characters")]
    public string unnamedCharacterName = "Customer";
    public Sprite unnamedPortrait;

    [TextArea(2, 5)]
    public List<string> unnamedDialogueLines =
        new List<string>();

    [Header("Named Characters")]
    public List<NamedCharacterDialogue> namedCharacters =
        new List<NamedCharacterDialogue>();

    [Header("Encounter Settings")]
    [Range(0f, 1f)]
    public float namedCharacterChance = 0.5f;

    [Range(0f, 1f)]
    public float incompleteStoryBonus = 0.2f;

    private Dictionary<string, int> encounterProgress =
        new Dictionary<string, int>();

    private NamedCharacterDialogue activeCharacter;
    private GameManager gameManager;
    private bool dialogueActive;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    public void Upgrade_System(int x){
        Upgrade_System_Off();

        if (gameplayPanel != null)
            gameplayPanel.SetActive(true);

        gameManager.UpgradeSelect(x);
        gameManager.NextState();
    }

    public void Upgrade_System_On(){
        u_button1.SetActive(true);
        u_button2.SetActive(true);
        u_button3.SetActive(true);
        u_button4.SetActive(true);
        u_button5.SetActive(true);
        upgradeText.gameObject.SetActive(true);
    }

    public void Upgrade_System_Off(){
        u_button1.SetActive(false);
        u_button2.SetActive(false);
        u_button3.SetActive(false);
        u_button4.SetActive(false);
        u_button5.SetActive(false);
        upgradeText.gameObject.SetActive(false);
    }

    public void BeginDialogue()
    {
        if (dialogueActive)
            return;

        if (dialoguePanel == null)
        {
            Debug.LogError("Dialogue Panel is not assigned!");
            return;
        }

        dialogueActive = true;
        activeCharacter = null;

        if (gameplayPanel != null)
            gameplayPanel.SetActive(false);

        dialoguePanel.SetActive(true);

        SelectCharacterEncounter();
    }

    void SelectCharacterEncounter()
    {
        List<NamedCharacterDialogue> availableCharacters =
            new List<NamedCharacterDialogue>();

        foreach (NamedCharacterDialogue character in namedCharacters)
        {
            if (character == null ||
                string.IsNullOrEmpty(character.characterId))
                continue;

            int progress = GetProgress(character);

            if (progress < 3)
                availableCharacters.Add(character);
        }

        float chance = namedCharacterChance;

        // Increase the chance of meeting an unfinished
        // named character again.
        if (availableCharacters.Count > 0)
            chance += incompleteStoryBonus;

        chance = Mathf.Clamp01(chance);

        bool chooseNamed =
            availableCharacters.Count > 0 &&
            Random.value < chance;

        if (chooseNamed)
        {
            int index = Random.Range(
                0, availableCharacters.Count);

            activeCharacter = availableCharacters[index];

            ShowNamedCharacterDialogue();
        }
        else
        {
            ShowUnnamedCharacterDialogue();
        }
    }

    int GetProgress(NamedCharacterDialogue character)
    {
        if (!encounterProgress.ContainsKey(character.characterId))
            encounterProgress[character.characterId] = 0;

        return encounterProgress[character.characterId];
    }

    void ShowNamedCharacterDialogue()
    {
        int progress = GetProgress(activeCharacter);

        string[] story =
        {
            activeCharacter.beginning,
            activeCharacter.middle,
            activeCharacter.ending
        };

        characterNameText.text = activeCharacter.characterName;
        characterPortrait.sprite = activeCharacter.portrait;
        dialogueText.text = story[progress];

        Debug.Log(
            activeCharacter.characterName +
            " encounter " + (progress + 1));
    }

    void ShowUnnamedCharacterDialogue()
    {
        activeCharacter = null;

        characterNameText.text = unnamedCharacterName;
        characterPortrait.sprite = unnamedPortrait;

        if (unnamedDialogueLines.Count > 0)
        {
            int index = Random.Range(
                0, unnamedDialogueLines.Count);

            dialogueText.text = unnamedDialogueLines[index];
        }
        else
        {
            dialogueText.text = "Thank you for your delivery!";
        }

        Debug.Log("Unnamed character encounter");
    }

    public void NextDialogue()
    {
        if (!dialogueActive)
            return;

        EndDialogue();
    }

    void EndDialogue()
    {
        // Update progress only after the encounter is finished.
        if (activeCharacter != null)
        {
            int progress = GetProgress(activeCharacter);

            progress++;
            encounterProgress[activeCharacter.characterId] = progress;

            if (progress == 3)
            {
                Debug.Log(
                    activeCharacter.characterName +
                    " story completed!");

                activeCharacter.onStoryCompleted?.Invoke();
            }
        }

        dialogueActive = false;
        activeCharacter = null;

        dialoguePanel.SetActive(false);

        if (gameManager != null)
        {
            gameManager.NextState();
        }
        else
        {
            Debug.LogError("GameManager not found!");
        }
    }


    public void ReturnToGameplay()
    {
        // Hide dialogue UI
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        // Hide upgrade UI
        Upgrade_System_Off();

        // Show gameplay UI
        if (gameplayPanel != null)
            gameplayPanel.SetActive(true);

        dialogueActive = false;
        activeCharacter = null;

        Debug.Log("Returned to Gameplay UI.");
    }

}
