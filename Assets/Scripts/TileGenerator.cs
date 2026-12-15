
using UnityEngine;

public class TileGridGenerator : MonoBehaviour
{
    public GameObject redPrefab;
    public GameObject bluePrefab;
    public GameObject woodPrefab;

    public float floorWidth = 10f;
    public float floorLength = 30f;

    public float startX = -5f;
    public float startZ = -15f;

    public float tileWidth = 0.45f;
    public float tileLength = 0.45f;
    public float groutGap = 0.005f;

    public float floorY = 1;

    [ContextMenu("Generate Tiles")]
    public void GenerateTiles()
    {
        // Remove previously generated tiles
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        float stepX = tileWidth + groutGap;
        float stepZ = tileLength + groutGap;

        int columns = Mathf.FloorToInt(floorWidth / stepX);
        int rows = Mathf.FloorToInt(floorLength / stepZ);

        float startX_ = startX + tileWidth/2 + .15f;
        float startZ_ = startZ + tileLength/2 + .15f;

        for (int x = 0; x < columns; x++)
        {
            for (int z = 0; z < rows; z++)
            {
                Vector3 position = new Vector3(
                    startX_ + x * stepX,
                    floorY,
                    startZ_ + z * stepZ
                );
                
                GameObject selectedPrefab = getPrefab(x, z);

                GameObject tile = Instantiate(
                    selectedPrefab,
                    position,
                    Quaternion.identity,
                    transform
                );

                tile.name = $"Tile_{x}_{z}";
            }
        }
    }

    private GameObject getPrefab(int x, int z)
    {
        if (
            inRange(x, 0, 3) && inRange(z, 0, 28) ||
            inRange(x, 18, 20) && inRange(z, 0, 28) ||
            inRange(x, 0, 20) && inRange(z, 0, 3)
        )
            {
                return woodPrefab;
            }
        
        if (
                    x==0 || 
                    x==20 ||
                    z==0 ||
                    z==64 ||
                    isEither(x, 2, 18) && inRange(z, 0, 38) || // patio vertical
                    z==38 && inRange(x, 2, 18) || // patio horizontal
                    x==8 && inRange(z, 39, 64) || // cochera
                    z == 29 && inRange(x, 0, 2) || // linea divisora
                    z == 29 && inRange(x, 18, 20) // linea divisora

        ) 
            {   
                return bluePrefab;
            }
        
        return redPrefab;
    }

    private bool inRange(int target, int start, int end)
    {
        return (target >= start && target <= end);
    }

    private bool isEither(int target, int option1, int option2)
    {
        return (target == option1 || target == option2);
    }
}
