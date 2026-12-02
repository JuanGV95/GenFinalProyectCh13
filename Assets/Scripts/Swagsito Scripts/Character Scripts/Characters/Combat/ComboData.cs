using UnityEngine;

[CreateAssetMenu(fileName = "NewCombo", menuName = "Heroes/Combat/Combo Data")]
public class ComboData : ScriptableObject
{
    [SerializeField] private AttackData[] attacks;

    public int Count => attacks?.Length ?? 0;

    public AttackData GetAttack(int index)
    {
        if (index < 0 || index >= Count)
            return null;

        return attacks[index];
    }
}