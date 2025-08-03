using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_InputField nameInput;

    public void StartGame()
    {
        Debug.Log("StartGame Called");

        if (nameInput == null)
        {
            Debug.LogError("⚠️ nameInput is NULL! Assign the InputField in Inspector.");
            return;
        }

        if (DataManager.Instance == null)
        {
            Debug.LogError("⚠️ DataManager.Instance is NULL! DataManager prefab missing or not loaded.");
            return;
        }

        DataManager.Instance.playerName = nameInput.text;
        SceneManager.LoadScene("Main");
    }
}
