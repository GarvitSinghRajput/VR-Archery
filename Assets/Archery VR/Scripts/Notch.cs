using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(PullCalculator))]
public class Notch : XRSocketInteractor
{
    [Header("Notch Settings")] [SerializeField, Range(0, 1)]
    private float releaseThreshold = 0.25f;

    [SerializeField] private PullCalculator pullCalculator;
    public PullCalculator PullCalculator => pullCalculator;
    public bool IsReady { get; set; }
    private readonly CustomInteractionManager _customInteractionManager = new();

    private void OnValidate()
    {
        if (pullCalculator == null)
        {
            pullCalculator = GetComponent<PullCalculator>();
        }
    }
    public override XRBaseInteractable.MovementType? selectedInteractableMovementTypeOverride => XRBaseInteractable.MovementType.Instantaneous;

    protected override void OnEnable()
    {
        base.OnEnable();
        pullCalculator.selectExited.AddListener(ReleaseArrow);
        PullCalculator.Pulled += Pulled;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        pullCalculator.selectExited.RemoveListener(ReleaseArrow);
        PullCalculator.Pulled -= Pulled;
    }

    public override bool CanSelect(IXRSelectInteractable interactable)
    {
        return base.CanSelect(interactable) && interactable is Arrow && IsReady;
    }

    

    private void ReleaseArrow(SelectExitEventArgs arg0)
    {
        if (firstInteractableSelected is Arrow && pullCalculator.PullAmount > releaseThreshold)
        {
            _customInteractionManager.ForceDeselect(this);
        }
    }


    public void SetReady(SelectEnterEventArgs args)
    {
        IsReady = args.interactableObject.isSelected;
    }

    public void SetReady(SelectExitEventArgs args)
    {
        IsReady = args.interactableObject.isSelected;
    }


    private void Pulled(Vector3 pullPosition, float pullAmount)
    {
        attachTransform.position = pullPosition;
    }
}