using UnityEngine;
using TMPro;

public class collecteArme : MonoBehaviour
{
    public static collecteArme Instance;

    [SerializeField] TMP_Text texteArme;

    int armeCollecter = 0;
    [SerializeField] int armeTotale = 1;

    private void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        MettreAJourTexte();
    }

    public void CollectArmes()
    {
        armeCollecter++;

        Debug.Log($"Compteur = {armeCollecter}");

        MettreAJourTexte();

        
        if (TexteLumiere3.Instance.NombreLumiereCollecter >= 3 && armeCollecter >= 1)
        {
            apparaitPorte3.Instance.OuvrirPorte();
        }
    }

    private void MettreAJourTexte()
    {
        texteArme.text = $"✿  Retrouve le bouclier perdu' {armeCollecter}/{armeTotale}";
    }

    public int NombreArmesCollectees
    {
        get { return armeCollecter; }
    }
    
}
