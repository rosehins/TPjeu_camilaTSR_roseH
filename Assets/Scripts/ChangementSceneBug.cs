using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ChangementSceneBug : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Transition1-2");
        }
    }
}
