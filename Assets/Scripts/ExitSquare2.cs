using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitSquare2 : MonoBehaviour
{
    public GameObject objSquare;
    public GameObject TextCount;

    private CollectibleCount collectedCount;

    private bool areCollected = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collectedCount = TextCount.GetComponent<CollectibleCount>();

        if (!areCollected)
        {
            objSquare.GetComponent<Renderer>().material.SetColor("_Color", Color.red);
        }

        if (SceneManager.GetActiveScene().name == "Scene2")
        {
            collectedCount.count = 0;
            objSquare.GetComponent<Renderer>().material.SetColor("_Color", Color.red);
        }
        else if (SceneManager.GetActiveScene().name == "Scene3")
        {
            collectedCount.count = 0;
            objSquare.GetComponent<Renderer>().material.SetColor("_Color", Color.red);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (collectedCount.count == 6 && !areCollected)
        {
            Debug.Log("os 6 foram coletados");
            areCollected = true;
            objSquare.GetComponent<Renderer>().material.SetColor("_Color", Color.green);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player" && areCollected)
        {
            if (SceneManager.GetActiveScene().name == "Scene2")
            {
                SceneManager.LoadScene("Scene3");
            }
            else if (SceneManager.GetActiveScene().name == "Scene3")
            {
                SceneManager.LoadScene("FinalScene");
            }
        }
    }
}
