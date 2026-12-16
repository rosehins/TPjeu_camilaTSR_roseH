using UnityEngine;
using UnityEngine.SceneManagement;

public class CollecterObj : MonoBehaviour
{
    private void OnTriggerEnter(Collider hit)
    {
        Debug.Log("Contact avec : " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("lumiere"))
        {
            Debug.Log("Le joueur a heurté une lumiere.");

            TexteLumiere3.Instance.CollectLumieres();

            Destroy(hit.gameObject);
        }

        if (hit.gameObject.CompareTag("arme"))
        {
            Debug.Log("Le joueur a heurté une arme.");

            collecteArme.Instance.CollectArmes();

            Destroy(hit.gameObject);
        }
    }
   
}

