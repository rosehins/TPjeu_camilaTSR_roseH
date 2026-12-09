using UnityEngine;
using UnityEngine.SceneManagement;

public class PortailNiv3 : MonoBehaviour
{
    private void OnTriggerEnter(Collider hit)
    {
        Debug.Log("Contact avec : " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("portailniv3"))
        {
            Debug.Log("Le joueur a heurté le portail.");
            SceneManager.LoadScene("Transition3-0");
        }
    }
}
