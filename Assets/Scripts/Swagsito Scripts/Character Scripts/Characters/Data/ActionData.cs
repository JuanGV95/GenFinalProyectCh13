using UnityEngine;

[CreateAssetMenu(fileName = "ActionData", menuName = "Heroes/Actions/Action Data")]
public class ActionData : ScriptableObject
{
    [Header("General")]
    public string actionName;

    [Min(0.01f)]
    public float duration = 0.6f;

    [Header("Animation")]
    public ActionAnimationScope animationScope = ActionAnimationScope.UpperBody;

    public string animationStatePath;

    [Min(0f)]
    public float animationTransitionDuration = 0.05f;

    [Header("Rules")]
    public ActionRules rules = new ActionRules();
}