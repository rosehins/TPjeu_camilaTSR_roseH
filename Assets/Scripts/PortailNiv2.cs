using UnityEngine;
using UnityEngine.SceneManagement;

public class PortailNiv2 : MonoBehaviour
{

    [SerializeField] public AudioClip sonPortail2;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider hit)
    {
        Debug.Log("Contact avec : " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("portail"))
        {
            audioSource.PlayOneShot(sonPortail2);
            Debug.Log("Le joueur a heurté le portail.");
            SceneManager.LoadScene("Transition2-3");
        }
    }

}
