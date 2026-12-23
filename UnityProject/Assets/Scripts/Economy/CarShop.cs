using UnityEngine;
[System.Serializable] public class CarOffer {public string id;public int price;public GameObject showroomPrefab;}
public class CarShop : MonoBehaviour {
 public CarOffer[] offers;
 public bool Purchase(string carId){if(GameSession.Instance==null||offers==null)return false;foreach(var offer in offers)if(offer.id==carId){if(GameSession.Instance.SpendCredits(offer.price)){GameSession.Instance.SelectCar(carId);return true;}return false;}return false;}
}