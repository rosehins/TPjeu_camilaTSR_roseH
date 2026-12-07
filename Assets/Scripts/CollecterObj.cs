using UnityEngine;

public class CollecterObj : MonoBehaviour
{
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Debug.Log("Contact avec : " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("lumiere"))
        {
            Debug.Log("Le joueur a heurté une lumiere.");
        }
    }
}
