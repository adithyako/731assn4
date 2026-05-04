using UnityEngine;

public class PenguFlyLocomotion : MonoBehaviour
{
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;
    public Transform xrRig;

    public float maxVelocity = 3.0f;

    // Calibrated per-user values.
    private float xmax = 0.7f;            // arm-length approximation; set by Calibrate()
    private float activationThreshold;    // t in the paper; set by Calibrate()

    private bool isCalibrated = false;

    void Start()
    {
        Calibrate();
    }

    void Update()
    {
        if (!isCalibrated) return;
        if (head == null || leftHand == null || rightHand == null || xrRig == null) return;

        // Project head and hands onto the ground plane by zeroing the Y component.
        Vector3 hPrime = head.position;        hPrime.y = 0f;
        Vector3 lPrime = leftHand.position;    lPrime.y = 0f;
        Vector3 rPrime = rightHand.position;   rPrime.y = 0f;

        // Direction vector: from midpoint of hands to head, on the ground plane.
        Vector3 d = hPrime - 0.5f * (lPrime + rPrime);
        float dMag = d.magnitude;

        // Dead zone: do not travel unless the user has clearly extended their arms.
        if (dMag <= activationThreshold) return;

        // Quadratic speed curve, clamped so reaching past calibration doesn't overshoot maxVelocity.
        float normalized = Mathf.Clamp01(dMag / xmax);
        float speed = maxVelocity * normalized * normalized;

        // Translate the entire rig along d. Dividing by dMag normalizes it; safe because dMag > threshold > 0.
        Vector3 moveDir = d / dMag;
        xrRig.position += moveDir * speed * Time.deltaTime;
    }

    public void Calibrate()
    {

        float distLeft  = Vector3.Distance(head.position, leftHand.position);
        float distRight = Vector3.Distance(head.position, rightHand.position);
        xmax = Mathf.Max(distLeft, distRight);

        // Activation threshold = half a body segment.
        // Approximation: head.y ≈ user height; an 8-segment body gives one segment ≈ head.y / 8;
        float bodySegment = head.position.y / 8f;
        activationThreshold = 0.5f * bodySegment;

        isCalibrated = true;
    }
}
