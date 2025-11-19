using System;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public static event Action OnCollected;

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player")
        {
            OnCollected?.Invoke();
            Destroy(gameObject);
        }
    }
}
