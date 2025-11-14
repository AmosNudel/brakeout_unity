using UnityEngine;

public class ScreenBoundsSetup : MonoBehaviour
{
    public GameObject leftWall;
    public GameObject rightWall;
    public GameObject ceiling;

    public float wallThickness = 0.5f;

    void Start()
    {
        Camera cam = Camera.main;
        float height = 2f * cam.orthographicSize;
        float width = height * cam.aspect;

        Vector2 camCenter = cam.transform.position;

        // Position walls
        Vector2 leftPos = new Vector2(camCenter.x - width / 2f - wallThickness / 2f, camCenter.y);
        Vector2 rightPos = new Vector2(camCenter.x + width / 2f + wallThickness / 2f, camCenter.y);
        Vector2 ceilingPos = new Vector2(camCenter.x, camCenter.y + height / 2f + wallThickness / 2f);

        // Set positions
        leftWall.transform.position = leftPos;
        rightWall.transform.position = rightPos;
        ceiling.transform.position = ceilingPos;

        // Set sizes
        Vector2 wallSize = new Vector2(wallThickness, height * 2f);
        Vector2 ceilingSize = new Vector2(width + wallThickness * 2f, wallThickness);

        leftWall.GetComponent<BoxCollider2D>().size = wallSize;
        rightWall.GetComponent<BoxCollider2D>().size = wallSize;
        ceiling.GetComponent<BoxCollider2D>().size = ceilingSize;
    }
}
