using UnityEngine;
using UnityEngine.SceneManagement;

public class PortailNiv2 : MonoBehaviour
{
    private void OnTriggerEnter(Collider hit)
    {
        Debug.Log("Contact avec : " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("portail"))
        {
            Debug.Log("Le joueur a heurté le portail.");
            SceneManager.LoadScene("Transition2-3");
        }
    }

}
