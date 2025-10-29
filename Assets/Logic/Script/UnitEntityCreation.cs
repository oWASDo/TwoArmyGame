using Unity.Entities;
using UnityEngine;

public class UnitEntityCreation : MonoBehaviour
{
    [SerializeField]
    private int health = 100;
    [SerializeField]
    private int damage = 10;
    [SerializeField]
    private float speed = 10;

    public class UnitBakcer : Baker<UnitEntityCreation>
    {
        public override void Bake(UnitEntityCreation authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Unit
            {
                health = authoring.health,
                damage = authoring.damage,
                speed = authoring.speed
            });
        }
    }
}

public struct Unit : IComponentData
{
    public int health;
    public int damage;
    public float speed;
}