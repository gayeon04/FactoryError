
using UnityEngine;

public static class CollisionResolver
{
    public static void Resolve(
        PhysicsBody body,
        PhysicsBox box,
        CollisionInfo collision)
    {
        if (!collision.isColliding)
            return;

        Vector2 normal = collision.normal;

        // 1. 침투한 만큼 위치 보정
        body.transform.position +=
            (Vector3)(
                normal * collision.penetration
            );

        // 2. 법선 방향 속도
        float velocityAlongNormal =
            Vector2.Dot(body.velocity, normal);

        // 이미 표면에서 멀어지는 경우
        if (velocityAlongNormal >= 0f)
            return;

        // 3. 반발계수 계산
        float e = Mathf.Clamp01(
            body.restitution * box.restitution
        );

        // 작은 충돌에서는 반발 억제
        if (Mathf.Abs(velocityAlongNormal) < 0.5f)
            e = 0f;

        // 4. 충돌 후 속도 계산
        body.velocity -=
            (1f + e)
            * velocityAlongNormal
            * normal;
    }

    public static void ResolveCircleCircle(
    PhysicsBody a,
    PhysicsBody b,
    CollisionInfo collision)
    {
        if (!collision.isColliding)
            return;

        Vector2 normal = collision.normal;

        float invMassA = 1f / a.mass;
        float invMassB = 1f / b.mass;
        float invMassSum = invMassA + invMassB;

        // 1. 질량에 따른 위치 보정
        Vector2 correction =
            normal * collision.penetration
            / invMassSum;

        a.transform.position -=
            (Vector3)(correction * invMassA);

        b.transform.position +=
            (Vector3)(correction * invMassB);

        // 2. 상대 속도 계산
        Vector2 relativeVelocity =
            b.velocity - a.velocity;

        float velocityAlongNormal =
            Vector2.Dot(relativeVelocity, normal);

        // 이미 서로 멀어지는 경우
        if (velocityAlongNormal >= 0f)
            return;

        // 3. 반발계수 계산
        float e = Mathf.Clamp01(
            a.restitution * b.restitution
        );

        if (Mathf.Abs(velocityAlongNormal) < 0.5f)
            e = 0f;

        // 4. 충격량 계산
        float j =
            -(1f + e) * velocityAlongNormal
            / invMassSum;

        Vector2 impulse = j * normal;

        // 5. 양쪽에 반대 방향으로 충격량 적용
        a.AddImpulse(-impulse);
        b.AddImpulse(impulse);
    }
}
