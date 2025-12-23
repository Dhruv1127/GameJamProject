using UnityEngine;
using Unity.Cinemachine;

public class SimplePlayerSpawner : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private GameObject playerPrefab;
    [Header("Position Reference")]
    [SerializeField] private Transform startPosition;
    [Header("Camera Reference")]
    [SerializeField] private CinemachineCamera vCam;

    private void Awake()
    {
        vCam = GameObject.Find("GameManager").GetComponentInChildren<CinemachineCamera>();
    }

    private void Start()
    {
        Instantiate(playerPrefab, startPosition.position, startPosition.rotation);
        vCam.Follow = GameObject.FindGameObjectWithTag("Player").transform;
    }
}
