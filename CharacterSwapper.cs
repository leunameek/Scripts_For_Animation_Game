using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterSwapper : MonoBehaviour
{
    public GameObject[] playableCharacters;
    private int currentCharacterIndex = 0;

    void Start()
    {
        if (playableCharacters.Length == 0)
        {
            Debug.LogError("El array de monos esta empty, paila el intercambio");
            enabled = false;
            return;
        }

        SetCharacterActive(currentCharacterIndex);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            SwapCharacter();
        }
    }

    public void SwapCharacter()
    {
        DisableCharacterComponents(currentCharacterIndex);

        currentCharacterIndex++;
        if (currentCharacterIndex >= playableCharacters.Length)
        {
            currentCharacterIndex = 0;
        }

        SetCharacterActive(currentCharacterIndex);
    }

    private void SetCharacterActive(int index)
    {
        GameObject newCharacter = playableCharacters[index];
        
        var moveScript = newCharacter.GetComponent<PlayerMovement3D>();
        if (moveScript != null) moveScript.enabled = true;
        
        var charController = newCharacter.GetComponent<CharacterController>();
        if (charController != null) charController.enabled = true;

        Debug.Log($"cambio al otro mono: {newCharacter.name}");

        SetCameraTarget(newCharacter.transform);
    }

    private void DisableCharacterComponents(int index)
    {
        GameObject oldCharacter = playableCharacters[index];

        var moveScript = oldCharacter.GetComponent<PlayerMovement3D>();
        if (moveScript != null) moveScript.enabled = false;
        
        var charController = oldCharacter.GetComponent<CharacterController>();
        if (charController != null) charController.enabled = false;
    }

    private void SetCameraTarget(Transform newTarget)
    {
        ThirdPersonCamera cameraScript = FindAnyObjectByType<ThirdPersonCamera>();
        
        if (cameraScript != null)
        {
            cameraScript.target = newTarget;
        }
    }
}