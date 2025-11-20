using UnityEngine.XR.Interaction.Toolkit;

public class CustomInteractionManager : XRInteractionManager
{
    public void ForceDeselect(XRSocketInteractor notch)
    {
        if (notch.hasSelection)
        {
            SelectExit(notch,notch.firstInteractableSelected);
        }
    }
}