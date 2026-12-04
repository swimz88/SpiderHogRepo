using UnityEngine;

public class RailgunBullet : MonoBehaviour
{
    public float speed = 450f;

    private Vector3 targetPosition;
    private bool isMoving = false;

    public void Initialize(Vector3 target)
    {
        targetPosition = target;
        isMoving = true;
    }

    void Update()
    {
        if (!isMoving)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            Destroy(gameObject);
        }
        
    }
}