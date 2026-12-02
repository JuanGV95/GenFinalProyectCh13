using UnityEngine;

[CreateAssetMenu(fileName = "NewDefense", menuName = "Heroes/Combat/Defense Data")]
public class DefenseData : ActionData
{
    [Header("Defense Settings")]

    [Range(0f, 1f)]
    public float damageReduction = 0.75f;

    [Range(0f, 360f)]
    public float blockAngle = 120f;
}