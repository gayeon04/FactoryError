
using TMPro;
using UnityEngine;

[RequireComponent(typeof(DebugLineRenderer))]
public class PhysicsDebugView : MonoBehaviour
{
    [Header("References")]
    public PhysicsWorld physicsWorld;
    public DebugLineRenderer lineRenderer;

    public TMP_Text debugText;

    [Header("Debug Settings")]
    public bool debugEnabled = false;

    public bool showBodies = true;
    public bool showVelocity = true;
    public bool showAcceleration = true;

    public bool showBoxes = true;
    public bool showAxes = true;

    public bool showContacts = true;
    public bool showMagnets = true;

    [Header("Vector Scale")]
    public float velocityScale = 0.2f;
    public float accelerationScale = 0.08f;
    public float normalScale = 0.5f;
    public float axisScale = 0.7f;

    private readonly Color bodyColor =
        new Color(0.3f, 1f, 0.4f);

    private readonly Color velocityColor =
        new Color(0.2f, 0.85f, 1f);

    private readonly Color accelerationColor =
        new Color(1f, 0.85f, 0.2f);

    private readonly Color normalColor =
        new Color(1f, 0.25f, 0.25f);

    private readonly Color magnetColor =
        new Color(1f, 0.4f, 0.85f);

    private void Awake()
    {
        if (lineRenderer == null)
        {
            lineRenderer =
                GetComponent<DebugLineRenderer>();
        }
    }

    private void Start()
    {
        SetDebugEnabled(debugEnabled);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            SetDebugEnabled(!debugEnabled);
        }

        if (!debugEnabled)
            return;

        if (Input.GetKeyDown(KeyCode.F2))
            showVelocity = !showVelocity;

        if (Input.GetKeyDown(KeyCode.F3))
            showAcceleration = !showAcceleration;

        if (Input.GetKeyDown(KeyCode.F4))
            showContacts = !showContacts;

        if (Input.GetKeyDown(KeyCode.F5))
        {
            showBodies = !showBodies;
            showBoxes = showBodies;
            showAxes = showBoxes;
        }

        if (Input.GetKeyDown(KeyCode.F6))
            showMagnets = !showMagnets;

        physicsWorld.captureDebugContacts =
            showContacts;
    }

    private void LateUpdate()
    {
        if (!debugEnabled)
            return;

        lineRenderer.BeginFrame();

        DrawBodies();

        DrawBoxes();

        if (showContacts)
            DrawContacts();

        if (showMagnets)
            DrawMagnets();

        lineRenderer.EndFrame();

        UpdateDebugText();
    }

    public void SetDebugEnabled(bool value)
    {
        debugEnabled = value;

        physicsWorld.captureDebugContacts =
            value && showContacts;

        if (debugText != null)
        {
            debugText.gameObject.SetActive(value);
        }

        if (!value)
        {
            lineRenderer.Clear();
        }
    }

    private void DrawBodies()
    {
        foreach (PhysicsBody body
                 in physicsWorld.Bodies)
        {
            if (body == null ||
                !body.isActiveAndEnabled)
                continue;

            Vector2 position =
                body.transform.position;

            if (showBodies)
            {
                lineRenderer.DrawCircle(
                    position,
                    body.radius,
                    bodyColor
                );
            }

            if (showVelocity)
            {
                lineRenderer.DrawArrow(
                    position,
                    body.velocity * velocityScale,
                    velocityColor
                );
            }

            if (showAcceleration)
            {
                lineRenderer.DrawArrow(
                    position,
                    body.acceleration
                        * accelerationScale,
                    accelerationColor
                );
            }
        }
    }

    private void DrawBoxes()
    {
        foreach (PhysicsBox box
                 in physicsWorld.Boxes)
        {
            if (box == null ||
                !box.isActiveAndEnabled)
                continue;

            if (showBoxes)
            {
                lineRenderer.DrawOBB(
                    box.Center,
                    box.AxisX,
                    box.AxisY,
                    box.HalfSize,
                    bodyColor
                );
            }

            if (showAxes)
            {
                lineRenderer.DrawArrow(
                    box.Center,
                    box.AxisX * axisScale,
                    new Color(1f, 0.55f, 0.2f)
                );

                lineRenderer.DrawArrow(
                    box.Center,
                    box.AxisY * axisScale,
                    Color.green
                );
            }
        }
    }

    private void DrawContacts()
    {
        foreach (PhysicsDebugContact contact
                 in physicsWorld.DebugContacts)
        {
            lineRenderer.DrawPoint(
                contact.point,
                Color.white
            );

            lineRenderer.DrawArrow(
                contact.point,
                contact.normal * normalScale,
                normalColor
            );
        }
    }

    private void DrawMagnets()
    {
        foreach (Magnet magnet
                 in physicsWorld.Magnets)
        {
            if (magnet == null ||
                !magnet.isActiveAndEnabled ||
                !magnet.magnetEnabled)
                continue;

            lineRenderer.DrawCircle(
                magnet.transform.position,
                magnet.range,
                magnetColor,
                64
            );
        }
    }

    private void UpdateDebugText()
    {
        if (debugText == null)
            return;

        debugText.text =
            "PHYSICS DEBUG MODE [F1]\n" +

            $"Bodies : {physicsWorld.Bodies.Count}\n" +
            $"Boxes : {physicsWorld.Boxes.Count}\n" +
            $"Magnets : {physicsWorld.Magnets.Count}\n" +
            $"Substeps : {physicsWorld.substeps}\n" +
            $"Contacts : {physicsWorld.CollisionCount}\n\n" +

            $"[F2] Velocity : {showVelocity}\n" +
            $"[F3] Acceleration : {showAcceleration}\n" +
            $"[F4] Contacts : {showContacts}\n" +
            $"[F5] Collision Shapes : {showBoxes}\n" +
            $"[F6] Magnet Range : {showMagnets}";
    }

    private void OnDisable()
    {
        if (physicsWorld != null)
            physicsWorld.captureDebugContacts = false;

        if (lineRenderer != null)
            lineRenderer.Clear();

        if (debugText != null)
            debugText.gameObject.SetActive(false);
    }
}
