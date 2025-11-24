using System.Collections;
using UnityEngine;

public class BuffAffectOther : MonoBehaviour
{
    [SerializeField] private float duration = .5f;
    [SerializeField] private float middlePointsHeight = 1f;
    [SerializeField] private Transform[] positions;

    private IEnumerator LifeRoutine()
    {
        // move points
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }
    
    public void Launch(Vector3 start, Vector3 end)
    {
        positions[0].position = start;
        positions[^1].position = end;

        positions[1].position = Vector3.Lerp(start, end, 1f / positions.Length) - positions[1].forward * middlePointsHeight;
        positions[^2].position = Vector3.Lerp(start, end, 1 - 1f / positions.Length)- positions[^2].forward * middlePointsHeight;

        StartCoroutine(LifeRoutine());
    }
    
}
