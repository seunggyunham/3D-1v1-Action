using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private InputAction moveAction;

    [SerializeField] private float speed = 5f;            // 초당 이동 거리
    [SerializeField] private float rotationSpeed = 360f;  // 초당 회전 각도

    private CharacterController characterController;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");

        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 입력 읽기
        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        // 입력 y -> 월드 z
        Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
        characterController.Move(moveDirection * speed * Time.deltaTime);

        // 입력이 있을 때만 이동 방향으로 회전
        if(moveDirection.magnitude > 0)
        {
            Quaternion rotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation,rotation,rotationSpeed*Time.deltaTime);
        }
    }
}
