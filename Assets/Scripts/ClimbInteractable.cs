using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;


public class ClimbInteractable : XRBaseInteractable {
    protected override void OnSelectEntered (SelectEnterEventArgs args)
    {
        Debug.Log("[ClimbInteractable] OnSelectEntered");
        XRDirectInteractor interactor = (XRDirectInteractor)args.interactorObject;
        Climber climber = interactor.GetComponent<ClimberReference>().climber;
        climber.SetSpeedometer(interactor.GetComponent<HandControllerSpeedometer>());
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        // La llamada al método de la clase base es irrelevante en este caso,
        // ya que en XRBaseInteractable el método no hace nada
        // Queda aquí como recordatorio de la conveniencia de llamarlo en el caso general
        base.OnSelectExited(args);

        Debug.Log("[ClimbInteractable] OnSelectExited");
        XRDirectInteractor interactor = (XRDirectInteractor)args.interactorObject;
        Climber climber = interactor.GetComponent<ClimberReference>().climber;
        climber.ReleaseGrip(interactor.GetComponent<HandControllerSpeedometer>());
    }
}
