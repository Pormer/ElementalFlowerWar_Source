using UnityEngine;

[CreateAssetMenu(menuName = "SO/Enemy/State")]
public class EnemyStateSO : ScriptableObject
{
    [Header("State")]
    public Vector2 size;
    public float health;
    public float speed;
    public FlowerElementType attribWeaknessType;
    
    [Header("Sprite")]
    public Sprite sprite;
    public RuntimeAnimatorController animController;

    public CapsuleDirection2D collDirection;
}
