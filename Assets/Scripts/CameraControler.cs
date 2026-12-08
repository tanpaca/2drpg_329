using UnityEngine;

public class CameraControler : MonoBehaviour
{
    [SerializeField]
    private Camera cam;

    [SerializeField]
    private Transform target;

    private static CameraControler instance;
    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        target = MapManager.instance.Player.transform; //Auto Bring PLayer
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LateUpdate()
    {
        cam.transform.position = new Vector3 (target.position.x,
                                              target.position.y,
                                              cam.transform.position.z);
    }

}
