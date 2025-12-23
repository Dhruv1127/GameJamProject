using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraTriggerZone : MonoBehaviour
{
    [Header("Camera Reference")]
    [SerializeField] private CinemachineCamera vCam;

    /*[Header("Transition Settings")]
    [SerializeField] private float transitionTime = 0.5f;*/

    [Header("Follow Settings")]
    [SerializeField] private Vector3 newFollowOffset;

    private Vector3 originalOffset;

    private CinemachineFollow orbitalFollow;

    private void Awake()
    {
        vCam = GameObject.Find("GameManager").GetComponentInChildren<CinemachineCamera>();
        orbitalFollow = vCam.GetComponent<CinemachineFollow>();
        Debug.Log("Cinemachine Camera found: " + orbitalFollow.name);

        if (orbitalFollow == null)
        {
            Debug.LogError("CinemachineOrbitalFollow not found on camera!");
            enabled = false;
            return;
        }

        // Store original values
        originalOffset = orbitalFollow.FollowOffset;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        orbitalFollow.FollowOffset = newFollowOffset;
        vCam.Follow = gameObject.transform;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Transform gameObj = GameObject.FindGameObjectWithTag("Player").transform;
            // Restore original values
            orbitalFollow.FollowOffset = originalOffset;
            vCam.Follow = other.transform;
    }
}
