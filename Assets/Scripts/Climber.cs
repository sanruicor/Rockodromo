using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Climber : MonoBehaviour
{
    private float gravity = 9.8f;
    private Vector3 fallVelocity;
    private HandControllerSpeedometer climberHand;
    private HandControllerSpeedometer secondaryHand;
    private CharacterController charController;

    void Start()
    {
        charController = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (climberHand != null)
        {
            charController.Move(-climberHand.GetVelocity() * Time.deltaTime);
        }
        else
        {
            // Si no estamos agarrados, caemos
            fallVelocity += Vector3.down * gravity * Time.deltaTime;
            charController.Move(fallVelocity * Time.deltaTime);
        }

        if (charController.isGrounded)
        {
            fallVelocity = Vector3.zero;
        }
    }

    public void SetSpeedometer(HandControllerSpeedometer speedometer)
    {
        if(speedometer == null)
        {
            Debug.Log("[Climber] SetSpeedometer Recibido un parámetro null. Esta es una llamada incorrecta a SetSpeedometer y no debería suceder");
            return;
        }
        if (climberHand != speedometer)
        {
            secondaryHand = climberHand;
            climberHand = speedometer;
        }
    }

    // El parámetro speedometer recibido es el de la mano que se acaba de soltar
    public void ReleaseGrip(HandControllerSpeedometer speedometer)
    {
        // Si la mano que se suelta es la secondaryHand, simplemente tomamos nota de que ya no hay mano
        // secundaria. No hace falta hacer nada más.
        if (speedometer == secondaryHand)
        {
            secondaryHand = null;
        }
        // Si la mano que se suelta es la climberHand, ponemos como climberHand la secondaryHand
        // (de valer null esta última, quedaríamos sin climberHand y comenzaríamos a caer)
        // La secondaryHand pasa a ser null en cualquiera de los casos
        if (speedometer == climberHand)
        {
            climberHand = secondaryHand;
            secondaryHand = null;
        }
        
        if (climberHand == null)
        {
            fallVelocity = -speedometer.GetVelocity();
        }
    }
}
