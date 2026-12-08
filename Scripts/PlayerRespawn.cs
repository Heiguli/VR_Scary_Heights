
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform spawnPoint;
    public float fallHeight = 350f;

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (transform.position.y < fallHeight)
        {
            Respawn();
        }
    }

    void Respawn()
    {
        if (spawnPoint == null)
            return;

        if (controller != null)
            controller.enabled = false;

        transform.SetPositionAndRotation(
            spawnPoint.position,
            spawnPoint.rotation
        );

        if (controller != null)
            controller.enabled = true;
    }
}
