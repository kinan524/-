using UnityEngine;
public class GameSession : MonoBehaviour {
 public static GameSession Instance { get; private set; }
 public int Credits { get; private set; } = 2500;
 public string SelectedCar { get; private set; } = "Mercedes-AMG";
 void Awake(){ if(Instance!=null && Instance!=this){Destroy(gameObject);return;} Instance=this; DontDestroyOnLoad(gameObject); Credits=PlayerPrefs.GetInt("credits",2500); SelectedCar=PlayerPrefs.GetString("car","Mercedes-AMG"); }
 public void AddCredits(int amount){Credits=Mathf.Max(0,Credits+amount);PlayerPrefs.SetInt("credits",Credits);PlayerPrefs.Save();}
 public bool SpendCredits(int amount){if(amount<0||Credits<amount)return false;AddCredits(-amount);return true;}
 public void SelectCar(string id){SelectedCar=id;PlayerPrefs.SetString("car",id);PlayerPrefs.Save();}
}