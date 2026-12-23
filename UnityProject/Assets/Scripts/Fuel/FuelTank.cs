using UnityEngine;
public class FuelTank : MonoBehaviour {
 public float capacity=70f,current=70f,litresPerKm=.12f;
 public bool Empty=>current<=0.01f;
 public void Consume(float distanceKm){current=Mathf.Max(0,current-distanceKm*litresPerKm);}
 public bool Refuel(float litres){if(litres<=0||current>=capacity)return false;current=Mathf.Min(capacity,current+litres);return true;}
 public float Normalized=>capacity<=0?0:current/capacity;
}