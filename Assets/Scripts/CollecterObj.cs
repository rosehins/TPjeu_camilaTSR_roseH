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
            Destroy(hit.gameObject);
        }
    }
   
}

