using System.Collections.Generic;
using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
    [Header("Brick Prefabs")]
    public GameObject regularBrickPrefab;
    public GameObject brickGrowPrefab;
    public GameObject brickBallPrefab;

    [Header("Brick Limits")]
    public int maxBrickGrow = 5;
    public int maxBrickBall = 3;

    [Header("Layout")]
    public int rows = 5;
    public int columns = 10;
    public float spacingX = 0.02f;
    public float spacingY = 0.1f;
    public Vector2 startPos = new Vector2(-7f, 4f);

    // Preselected special bricks: key = (row, col), value = prefab
    private Dictionary<Vector2Int, GameObject> specialBricks = new Dictionary<Vector2Int, GameObject>();

    void Start()
    {
        PrepareSpecialBricks();
        BuildLevel();
    }

    void PrepareSpecialBricks()
    {
        int placedGrow = 0;
        int placedBall = 0;

        for (int row = 0; row < rows; row++)
        {
            int specialsThisRow = 0;
            List<int> availableCols = new List<int>();
            for (int i = 0; i < columns; i++)
                availableCols.Add(i);

            // Shuffle columns for randomness
            for (int i = 0; i < availableCols.Count; i++)
            {
                int swap = Random.Range(i, availableCols.Count);
                (availableCols[i], availableCols[swap]) = (availableCols[swap], availableCols[i]);
            }

            foreach (int col in availableCols)
            {
                if (specialsThisRow >= 2)
                    break;

                int roll = Random.Range(0, 10);

                if (roll < 5 && placedGrow < maxBrickGrow)
                {
                    specialBricks[new Vector2Int(row, col)] = brickGrowPrefab;
                    placedGrow++;
                    specialsThisRow++;
                }
                else if (roll >= 5 && placedBall < maxBrickBall)
                {
                    specialBricks[new Vector2Int(row, col)] = brickBallPrefab;
                    placedBall++;
                    specialsThisRow++;
                }
            }
        }
    }

    void BuildLevel()
    {
        Vector2 brickSize = regularBrickPrefab.GetComponent<SpriteRenderer>().bounds.size;

        for (int row = 0; row < rows; row++)
        {
            Color rowColor = GetColorForRow(row);

            for (int col = 0; col < columns; col++)
            {
                Vector2 position = startPos + new Vector2(
                    col * (brickSize.x + spacingX),
                    -row * (brickSize.y + spacingY)
                );

                Vector2Int cell = new Vector2Int(row, col);
                GameObject prefabToUse = specialBricks.ContainsKey(cell)
                    ? specialBricks[cell]
                    : regularBrickPrefab;

                GameObject brick = Instantiate(prefabToUse, position, Quaternion.identity, transform);

                SpriteRenderer sr = brick.GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.color = rowColor;
            }
        }
    }

    Color GetColorForRow(int row)
    {
        float hue = (row * 0.15f) % 1f;
        return Color.HSVToRGB(hue, 0.8f, 1f);
    }

    public void RebuildLevel()
    {
        // Clear old bricks
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        specialBricks.Clear();  // Clear previous special brick data
        PrepareSpecialBricks();
        BuildLevel();
    }

}
