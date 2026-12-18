using UnityEngine;
using UnityEngine.SceneManagement;

public class PortailNiv1 : MonoBehaviour
{

    [SerializeField] public AudioClip sonPortail1;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider hit)
    {
        Debug.Log("Contact avec : " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("portailniv1"))
        {
            audioSource.PlayOneShot(sonPortail1);
            Debug.Log("Le joueur a heurté le portail.");
            SceneManager.LoadScene("Transition1-2");
        }
    }
}
