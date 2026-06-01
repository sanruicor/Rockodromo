using UnityEngine;
using UnityEngine.InputSystem;

public class HandControllerSpeedometer : MonoBehaviour
{
    [SerializeField] private InputActionProperty oculusTouchSpeed;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public Vector3 GetVelocity()
    {
        return oculusTouchSpeed.action.ReadValue<Vector3>();
    }
}
