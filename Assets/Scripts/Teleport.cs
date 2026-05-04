using UnityEngine;

public class Teleport : MonoBehaviour
{

    [SerializeField] private Transform xrRig;

    [SerializeField] private Transform centerEyeAnchor;

    [SerializeField] private Transform leftControllerAnchor;

    [SerializeField] private OVRInput.Controller controller = OVRInput.Controller.LTouch;

    [SerializeField] private LineRenderer lineRenderer;

    [SerializeField] private GameObject targetIndicator;

    [SerializeField] private Transform directionArrow;

    [SerializeField] private float maxRayDistance = 30f;

    [SerializeField] private LayerMask floorMask;

    [SerializeField] private float rotationSpeedDegPerSec = 180f;

    [SerializeField] private Color validRayColor = Color.green;

    [SerializeField] private Color invalidRayColor = Color.red;

    [SerializeField] private float surfaceOffset = 0.02f;

    private enum State { Idle, AimingPosition, AimingRotation }
    private State state = State.Idle;

    private Vector3 selectedPoint;     // teleport target
    private float   selectedYawWorld;  // rotation user will face
    private bool    hasValidHit;       // valid floor hit

    private void Start()
    {
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
            lineRenderer.positionCount = 2;
        }
        if (targetIndicator != null) targetIndicator.SetActive(false);
    }

    private void Update()
    {
        // Use handler that matches the current state
        switch (state)
        {
            case State.Idle:           HandleIdle();           break;
            case State.AimingPosition: HandleAimingPosition(); break;
            case State.AimingRotation: HandleAimingRotation(); break;
        }
    }

    private void HandleIdle()
    {
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, controller))
        {
            state = State.AimingPosition;
            lineRenderer.enabled = true;
        }
    }

    private void HandleAimingPosition()
    {
        // Cast a ray from the controller, in the direction it's pointing
        Ray ray = new Ray(leftControllerAnchor.position, leftControllerAnchor.forward);
        hasValidHit = Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, floorMask);

        // Show visible line and update reticle
        lineRenderer.SetPosition(0, leftControllerAnchor.position);

        if (hasValidHit)
        {
            Vector3 visualPoint = hit.point + Vector3.up * surfaceOffset;

            lineRenderer.SetPosition(1, visualPoint);
            SetLineColor(validRayColor);

            targetIndicator.SetActive(true);
            targetIndicator.transform.position = visualPoint;  
            selectedPoint = hit.point;                          

            if (directionArrow != null) directionArrow.gameObject.SetActive(false);
        }
        else
        {
            // Nothing valid in front
            lineRenderer.SetPosition(1, ray.origin + ray.direction * maxRayDistance);
            SetLineColor(invalidRayColor);
            targetIndicator.SetActive(false);
        }

        // If trigger released, lock the position or cancel
        if (OVRInput.GetUp(OVRInput.Button.PrimaryIndexTrigger, controller))
        {
            if (hasValidHit)
            {
                state = State.AimingRotation;
                lineRenderer.enabled = false;

                // Start the direction arrow pointing the way the user is currently facing
                selectedYawWorld = centerEyeAnchor.eulerAngles.y;
                ApplyArrowRotation();

                if (directionArrow != null) directionArrow.gameObject.SetActive(true);
            }
            else
            {
                ResetToIdle();
            }
        }
    }

    private void HandleAimingRotation()
    {
        Vector2 stick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, controller);

        selectedYawWorld += stick.x * rotationSpeedDegPerSec * Time.deltaTime;

        ApplyArrowRotation();

        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, controller))
        {
            ExecuteTeleport();
            ResetToIdle();
        }
    }


    private void ExecuteTeleport()
    {
        // How far the user's head is rotated relative to the rig
        float headLocalYaw = centerEyeAnchor.eulerAngles.y - xrRig.eulerAngles.y;

        // Get newRigYaw + headLocalYaw == selectedYawWorld
        float newRigYaw = selectedYawWorld - headLocalYaw;
        xrRig.rotation = Quaternion.Euler(0f, newRigYaw, 0f);

        // Position
        Vector3 headWorld = centerEyeAnchor.position;
        Vector3 rigWorld  = xrRig.position;

        // XZ offset from rig origin to user's head
        Vector3 headOffsetXZ = new Vector3(
            headWorld.x - rigWorld.x,
            0f,
            headWorld.z - rigWorld.z
        );

        // Position rig so head lands over selectedPoint and rig Y sits at the floor
        xrRig.position = new Vector3(
            selectedPoint.x - headOffsetXZ.x,
            xrRig.position.y,
            selectedPoint.z - headOffsetXZ.z
        );
    }

    private void ApplyArrowRotation()
    {
        // Rotate the whole indicator around Y and child arrow rotates with it
        if (targetIndicator != null)
        {
            targetIndicator.transform.rotation = Quaternion.Euler(0f, selectedYawWorld, 0f);
        }
    }

    private void SetLineColor(Color c)
    {
        lineRenderer.startColor = c;
        lineRenderer.endColor   = c;
    }

    private void ResetToIdle()
    {
        state = State.Idle;
        lineRenderer.enabled = false;
        if (targetIndicator != null) targetIndicator.SetActive(false);
        if (directionArrow != null) directionArrow.gameObject.SetActive(false);
    }
}
