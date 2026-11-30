
using UnityEngine;

[RequireComponent(typeof(PhysicsBody))]
[RequireComponent(typeof(SpriteRenderer))]
public class Product : MonoBehaviour
{
    public ProductData Data { get; private set; }
    public PhysicsBody Body { get; private set; }

    public bool IsCollected { get; private set; }
    public bool IsBroken { get; private set; }

    private SpriteRenderer spriteRenderer;
    private PhysicsWorld physicsWorld;


    private void Awake()
    {
        Body = GetComponent<PhysicsBody>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(
    ProductData data,
    PhysicsWorld world)
    {
        Data = data;
        physicsWorld = world;

        Body.mass = data.mass;
        Body.radius = data.radius;
        Body.restitution = data.restitution;

        // 제품 이미지 적용
        if (data.sprite != null)
        {
            spriteRenderer.sprite = data.sprite;
            spriteRenderer.color = Color.white;
        }
        else
        {
            spriteRenderer.color = data.color;
        }

        // 제품 크기 보정
        float diameter = data.radius * 2f;

        if (spriteRenderer.sprite != null)
        {
            Vector2 spriteSize =
                spriteRenderer.sprite.bounds.size;

            transform.localScale = new Vector3(
                diameter / spriteSize.x,
                diameter / spriteSize.y,
                1f
            );
        }

        IsCollected = false;
        IsBroken = false;

        physicsWorld.RegisterBody(Body);
    }

    public bool TryCollect()
    {
        if (IsCollected)
            return false;

        IsCollected = true;

        physicsWorld.UnregisterBody(Body);

        Destroy(gameObject);

        return true;
    }

    private void OnDestroy()
    {
        if (physicsWorld != null)
            physicsWorld.UnregisterBody(Body);
    }

    public void CheckDamage(float impactSpeed)
    {
        if (Data == null ||
            !Data.isFragile ||
            IsBroken)
            return;

        if (impactSpeed >= Data.breakThreshold)
        {
            IsBroken = true;

            spriteRenderer.color = Color.red;
        }
    }
}


