using System;
using System.Collections;
using UnityEngine;

public class BuffAffectOther : MonoBehaviour
{
    [SerializeField] private float duration = .5f;
    [SerializeField] private float middlePointsHeight = 1f;
    [SerializeField] private Transform[] positions;

    private Transform _owner;
    private Transform _target;

    private void Update()
    {
        positions[0].position = _owner.position;
        positions[^1].position = _target.position;
    }

    public void Launch(Transform inProvider, Transform outProvider)
    {
        _owner = inProvider;
        _target = outProvider;
        var start = inProvider.position;
        var end = outProvider.position;
        positions[0].position = start;
        positions[^1].position = end;

        positions[1].position = Vector3.Lerp(start, end, 1f / positions.Length) - positions[1].forward * middlePointsHeight;
        positions[^2].position = Vector3.Lerp(start, end, 1 - 1f / positions.Length)- positions[^2].forward * middlePointsHeight;
    }
    
}
