using UnityEngine;

public class RotatingPlatform : MonoBehaviour
{
    [SerializeField] private bool isZAxis;
    [SerializeField] private bool isYAxis;
    [SerializeField] private float rotatingSpeed;
    private void Update()
    {
        if (isZAxis)
        {
            // Vector3.forward는 0, 0, 1로, z축으로 회전하라는 의미입니다.
            transform.Rotate(Vector3.forward * Time.deltaTime * rotatingSpeed);
        }
        else if (isYAxis)
        {
            // Vector3.up은 0, 1, 0으로, y축으로 회전하라는 의미입니다.
            transform.Rotate(Vector3.up * Time.deltaTime * rotatingSpeed);
        }
    }
}