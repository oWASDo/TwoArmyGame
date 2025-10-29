using System;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

partial struct RandomMove : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach (var (unit, transform) in SystemAPI.Query<RefRO<Unit>, RefRW<LocalTransform>>())
        {
            // Implement random movement logic here
            transform.ValueRW.Position = new Unity.Mathematics.float3(
                UnityEngine.Random.Range(-10.0f, 10.0f),
                0,
                UnityEngine.Random.Range(-10.0f, 10.0f)
            );
        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
