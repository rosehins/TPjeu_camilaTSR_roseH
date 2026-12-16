using UnityEngine;
using TMPro;
using System.Collections;

public class TexteNiveau3 : MonoBehaviour
{

    [SerializeField] TMP_Text texte;
    [SerializeField] TMP_Text texte2;

    void Start()
    {
        StartCoroutine(AfficherTexte());
    }

    IEnumerator AfficherTexte()
    {
        texte.gameObject.SetActive(true);

        yield return new WaitForSeconds(10f);

        texte.gameObject.SetActive(false);

        yield return new WaitForSeconds(1f);

        texte2.gameObject.SetActive(true);

        yield return new WaitForSeconds(10f);

        texte2.gameObject.SetActive(false);
    }
}
