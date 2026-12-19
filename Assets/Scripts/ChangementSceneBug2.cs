using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ChangementSceneBug2 : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Transition2-3");
        }
    }
}
