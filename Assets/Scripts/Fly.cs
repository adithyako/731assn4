using System;
using UnityEngine;

public class Fly : MonoBehaviour
{
   [Header("Movement Settings")]
   [SerializeField] private float maxMovementSpeed = 5f; // Maximum speed when thumbstick is fully tilted
   [SerializeField] private float deadzone = 0.1f; // Thumbstick deadzone to prevent drift
  
   [Header("Camera References")]
   [SerializeField] private Transform centerEyeAnchor; // Reference to CenterEyeAnchor (the camera)
  
   private Transform cameraRigTransform; // (parent's transform component OVRCameraRig)
   private Vector2 thumbstickInput;
   // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
   {
       cameraRigTransform = transform;
   }

   // Update is called once per frame
   void Update()
   {       
       thumbstickInput = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick); // get direction/magnitude from thumbstick

       if (thumbstickInput.magnitude < deadzone)
       {
           thumbstickInput = Vector2.zero;
       } else
       {
           // Normalize thumbstick input
           thumbstickInput = (thumbstickInput - thumbstickInput.normalized * deadzone) / (1f - deadzone);
       }

       MoveCameraRig();
   }

   private void MoveCameraRig()
   {
       // Get orientation of HMD's centerEyeAnchor
       Vector3 cameraForward = centerEyeAnchor.forward;
       Vector3 cameraRight = centerEyeAnchor.right;

       // Calculate movement
       Vector3 movementDirection = (thumbstickInput.y * cameraForward) + (thumbstickInput.x * cameraRight);

       // Keep movement horizontal (don't fly up or down)
       movementDirection.y = 0;
       movementDirection = movementDirection.normalized;

       // Calculate movement speed based on magnitude => displacement
       float currentSpeed = thumbstickInput.magnitude * maxMovementSpeed;
       Vector3 displacement = movementDirection * currentSpeed * Time.deltaTime;

       cameraRigTransform.position += displacement;
   }
}
