using UnityEngine;
public class GameManagerLoader : MonoBehaviour
 {
     [SerializeField] GameManager gameManagerPrefab;

     private void Awake()
     {
         if (GameManager.Instance == null)
         {
             Instantiate(gameManagerPrefab);
         }
         }
     }
