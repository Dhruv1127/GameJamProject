using UnityEngine;

public class SpawnCollectables : MonoBehaviour
{
    [SerializeField]
    private GameObject collectablePrefab;
    [SerializeField]
    private int numberOfCollectables = 10;
    [SerializeField]
    private float spacignRadius = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < numberOfCollectables; i++)
        {
            Vector3 randomPosition = i * spacignRadius * Vector3.right;
            randomPosition.y = randomPosition.y + transform.position.y * 2;
            Instantiate(collectablePrefab, transform.position + randomPosition, Quaternion.identity, transform);
        }
    }
}
