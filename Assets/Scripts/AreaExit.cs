using UnityEngine;
using UnityEngine.SceneManagement;

public class AreaExit : MonoBehaviour
{
    [SerializeField]
    private GameObject spawnPoint;
    public GameObject SpawnPoibnt { get { return spawnPoint; } }
    
    [SerializeField]
    private string newScene; //Scene to go
    [SerializeField]
    private int enterPointId;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(newScene);
            Setting.enterPointId = enterPointId;
            Setting.isWarping = true;
        }    
    }

}
