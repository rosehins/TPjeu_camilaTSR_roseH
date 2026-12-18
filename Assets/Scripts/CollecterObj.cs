using UnityEngine;
using UnityEngine.SceneManagement;

public class CollecterObj : MonoBehaviour
{

    [SerializeField] public AudioClip sonLumiere;
    [SerializeField] public AudioClip sonArme;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider hit)
    {
        Debug.Log("Contact avec : " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("lumiere"))
        {
            Debug.Log("Le joueur a heurté une lumiere.");

            TexteLumiere3.Instance.CollectLumieres();

            audioSource.PlayOneShot(sonLumiere);

            Destroy(hit.gameObject);
        }

        if (hit.gameObject.CompareTag("arme"))
        {
            Debug.Log("Le joueur a heurté une arme.");

            collecteArme.Instance.CollectArmes();

            audioSource.PlayOneShot(sonArme);

            Destroy(hit.gameObject);
        }
    }
   
}

