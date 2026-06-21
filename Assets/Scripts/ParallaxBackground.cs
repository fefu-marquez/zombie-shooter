using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private Vector2 startPosition;
    private Vector2 backgroundSize;
    public GameObject camera;

    void Start()
    {
        startPosition = transform.position;
        backgroundSize = GetComponent<SpriteRenderer>().bounds.size;
    }

    void FixedUpdate()
    {
        CheckXAndUpdatePosition();
        CheckYAndUpdatePosition();
    }

    private void CheckXAndUpdatePosition()
    {
        if (camera.transform.position.x > startPosition.x + backgroundSize.x / 2)
        {
            startPosition.x += backgroundSize.x;
            transform.position = new Vector2(transform.position.x + backgroundSize.x, transform.position.y);
        }
        else if (camera.transform.position.x < startPosition.x - backgroundSize.x / 2)
        {
            startPosition.x -= backgroundSize.x;
            transform.position = new Vector2(transform.position.x - backgroundSize.x, transform.position.y);
        }
    }

    private void CheckYAndUpdatePosition()
    {
        if (camera.transform.position.y > startPosition.y + backgroundSize.y / 2)
        {
            startPosition.y += backgroundSize.y;
            transform.position = new Vector2(transform.position.x, transform.position.y + backgroundSize.y);
        }
        else if (camera.transform.position.y < startPosition.y - backgroundSize.y / 2)
        {
            startPosition.y -= backgroundSize.y;
            transform.position = new Vector2(transform.position.x, transform.position.y - backgroundSize.y);
        }
    }
}
