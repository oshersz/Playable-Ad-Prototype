using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    private Vector3 desiredPos;
    void Start()
    {
        
    }

    void Update()
    {

    }
    private void LateUpdate()
    {
        /*//V1
        if (playerTransform.position.x > transform.position.x + 1.5f || playerTransform.position.x < transform.position.x - 1.5f)
        {
            desiredPos = new Vector3(Mathf.Clamp(playerTransform.position.x, transform.position.x - 1.5f, transform.position.x + 1.5f), 0, -10);
        }
                transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * 3);
        */

        //V2
        //desiredPos = new Vector3(Mathf.Clamp(playerTransform.position.x, transform.position.x - 1.5f, transform.position.x + 1.5f), 0, -10);
        desiredPos = new Vector3(playerTransform.position.x, playerTransform.position.y, -10);

        float distanceFactor = Mathf.Pow(Vector3.Distance(transform.position, desiredPos),2);
        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * distanceFactor); //making it go faster when the distance is further


    }
}
