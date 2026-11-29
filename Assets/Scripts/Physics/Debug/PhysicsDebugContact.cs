using UnityEngine;

public struct PhysicsDebugContact
{
    public Vector2 point;
    public Vector2 normal;

    public float penetration;
    public float impactSpeed;

    public PhysicsDebugContact(
        Vector2 point,
        Vector2 normal,
        float penetration,
        float impactSpeed)
    {
        this.point = point;
        this.normal = normal;
        this.penetration = penetration;
        this.impactSpeed = impactSpeed;
    }
}