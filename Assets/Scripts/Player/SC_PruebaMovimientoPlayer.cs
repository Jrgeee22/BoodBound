using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.Android;

[RequireComponent(typeof(NavMeshAgent))]
public class SC_PruebaMovimientoPlayer : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 10f; 

    private NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false; // Desactivar la rotación automática del NavMeshAgent

    }

    private void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontalInput, 0f, verticalInput).normalized;

        if (direction.magnitude > 0.1f && agent.isOnNavMesh)
        {
            agent.Move(direction * speed * Time.deltaTime);
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
        }
    }
}
