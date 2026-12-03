using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.currentSavePoint = transform.position;
            GetComponent<Animator>().SetTrigger("Hit");
        }
    }
}