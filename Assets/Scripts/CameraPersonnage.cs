using UnityEngine;
using UnityEngine.InputSystem;

public class CameraPersonnage : MonoBehaviour
{
    public InputAction sourisX;
    public InputAction sourisY;

    public float sensibiliteSouris = 0.15f;

    public Transform camera;
    public Transform corps;

    float rotationX = 0f;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnEnable()
    {
        sourisX.Enable();
        sourisY.Enable();
    }

    void OnDisable()
    {
        sourisX.Disable();
        sourisY.Disable();
    }

    void Start()
    {
        camera.localRotation = Quaternion.identity;
    }

    void Update()
    {
        float x = sourisX.ReadValue<float>();
        float y = sourisY.ReadValue<float>();

        // Ignorer les valeurs anormalement grandes
        if (Mathf.Abs(x) > 40f || Mathf.Abs(y) > 40f)
        {
            return;
        }

        float deplacementSourisX = x * sensibiliteSouris;
        float deplacementSourisY = y * sensibiliteSouris;

        rotationX -= deplacementSourisY;
        rotationX = Mathf.Clamp(rotationX, -90f, 45f);

        camera.localRotation = Quaternion.Euler(rotationX, 0f, 0f);

        corps.Rotate(Vector3.up * deplacementSourisX);
    }
}