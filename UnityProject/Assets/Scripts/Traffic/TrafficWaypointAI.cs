using UnityEngine;
public class TrafficWaypointAI : MonoBehaviour {
 public Transform[] waypoints; public float speed=12f,turnSpeed=4f; int index;
 void Update(){if(waypoints==null||waypoints.Length==0)return;Transform target=waypoints[index];Vector3 delta=target.position-transform.position;delta.y=0;if(delta.magnitude<3){index=(index+1)%waypoints.Length;return;}Quaternion look=Quaternion.LookRotation(delta.normalized);transform.rotation=Quaternion.Slerp(transform.rotation,look,turnSpeed*Time.deltaTime);transform.position+=transform.forward*speed*Time.deltaTime;}
}