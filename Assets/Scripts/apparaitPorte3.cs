using UnityEngine;
using TMPro;

public class apparaitPorte3 : MonoBehaviour
{
    public static apparaitPorte3 Instance;

    [SerializeField] GameObject portail3;
    [SerializeField] TMP_Text texteFinal;

    private void Awake()
    {
        Instance = this;
        portail3.SetActive(false);
        texteFinal.gameObject.SetActive(false);
    }

    public void OuvrirPorte()
    {
        portail3.SetActive(true);
        texteFinal.gameObject.SetActive(true);
    }
}
