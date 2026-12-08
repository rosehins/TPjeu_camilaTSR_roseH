using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class TransitionManager1 : MonoBehaviour
{

    [SerializeField] InputAction continuerAction;
    [SerializeField] TMP_Text texteHistoire;

    [TextArea(3, 5)]
    [SerializeField] string[] textes;

    int indexTexte = 0;

    void OnEnable()
    {
        continuerAction.Enable();
    }

    void OnDisable()
    {
        continuerAction.Disable();
    }

    void Start()
    {
        AfficherTexte();
    }

    void Update()
    {
        if (continuerAction.WasPressedThisFrame())
        {
            indexTexte++;

            if (indexTexte < textes.Length)
            {
                AfficherTexte();
            }
            else
            {
                SceneManager.LoadScene("Niveau2");
            }
            
        }
    }

    void AfficherTexte()
    {
        texteHistoire.text = textes[indexTexte];
    }

    
}
