using UnityEngine;

public class Propeller : MonoBehaviour
{
    [SerializeField] private bool isZAxis;
    [SerializeField] private bool isYAxis;
    [SerializeField] private float rotatingSpeed;
    private void Update()
    {
        if (isZAxis)
        {
            transform.Rotate(Vector3.forward * Time.deltaTime * rotatingSpeed);
        }
        else if (isYAxis)
        {
            transform.Rotate(Vector3.up * Time.deltaTime * rotatingSpeed);
        }
    }
}
