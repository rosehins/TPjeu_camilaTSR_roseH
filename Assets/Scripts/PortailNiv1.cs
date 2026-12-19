using UnityEngine;
using UnityEngine.SceneManagement;

public class PortailNiv1 : MonoBehaviour
{
    private void OnTriggerEnter(Collider hit)
    {
        Debug.Log("Contact avec : " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("Player"))
        {
            Debug.Log("Le joueur a heurté le portail.");
            SceneManager.LoadScene("Transition1-2");
        }
    }
}
