using System.Collections;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 movingDirection;
    private void Start()
    {
        StartCoroutine(MovingPlatformLifeCycle());
    }

    IEnumerator MovingPlatformLifeCycle()
    {
        // 최초 위치 저장 (사이클마다 복귀 시킬려고 함)
        Transform platformTransform = transform;
        Vector3 OriginalPosition = platformTransform.position;
        while (true)
        {
            float time = 0f;
            while (time < 2f)
            {
                time += Time.deltaTime;
                platformTransform.Translate(movingDirection * Time.deltaTime);
                yield return null;
            }
            // 계속 엇나가는 것 방지
            platformTransform.position = OriginalPosition + platformTransform.rotation * movingDirection * 2f;
            yield return new WaitForSeconds(2f);

            time = 0f;
            while (time < 2f)
            {
                time += Time.deltaTime;
                // 굳이 * -1 안하고 앞에 - 붙여 부호를 바꿀 수 있음
                platformTransform.Translate(-movingDirection * Time.deltaTime);
                yield return null;
            }
            // 엇나가는 것 방지
            platformTransform.position = OriginalPosition;
            yield return new WaitForSeconds(2f);
        }
    }
}