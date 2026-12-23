using UnityEngine;
public class VehicleController : MonoBehaviour {
 [Header("Wheel colliders")] public WheelCollider frontLeft,frontRight,rearLeft,rearRight;
 [Header("Tuning")] public float motorTorque=1800f, brakeTorque=3200f, maxSteerAngle=30f;
 public Transform centerOfMass; public float downforce=45f;
 Rigidbody rb; float throttle,steer,brake;
 void Awake(){rb=GetComponent<Rigidbody>();if(centerOfMass)rb.centerOfMass=centerOfMass.localPosition;}
 public void SetInput(float steering,float acceleration,float braking){steer=Mathf.Clamp(steering,-1,1);throttle=Mathf.Clamp01(acceleration);brake=Mathf.Clamp01(braking);}
 void FixedUpdate(){
  float angle=steer*maxSteerAngle;frontLeft.steerAngle=angle;frontRight.steerAngle=angle;
  float torque=throttle*motorTorque;rearLeft.motorTorque=torque;rearRight.motorTorque=torque;
  float b=brake*brakeTorque;frontLeft.brakeTorque=b;frontRight.brakeTorque=b;rearLeft.brakeTorque=b*.7f;rearRight.brakeTorque=b*.7f;
  rb.AddForce(-transform.up*downforce*rb.linearVelocity.magnitude);
 }
}