using UnityEngine;
using TMPro;

public class TexteLumiere3 : MonoBehaviour
{
    public static TexteLumiere3 Instance;

    [SerializeField] TMP_Text texteLumieres;

    int lumiereCollect = 0;
    [SerializeField] int lumiereTotales = 3;

    private void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        MettreAJourTexte();
    }

    public void CollectLumieres()
    {
        lumiereCollect++;

        Debug.Log($"Compteur = {lumiereCollect}");

        MettreAJourTexte();

        if (lumiereCollect >= 3 && collecteArme.Instance.NombreArmesCollectees >= 1)
        {
            apparaitPorte3.Instance.OuvrirPorte();
        }
    }

    private void MettreAJourTexte()
    {
        texteLumieres.text = $"✿  Retrouve toutes les lumières {lumiereCollect}/{lumiereTotales}";
    }

    public int NombreLumiereCollecter
    {
        get { return lumiereCollect;}
    }
}
