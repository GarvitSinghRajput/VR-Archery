using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PullCalculator : XRBaseInteractable
{
    [SerializeField] private Transform start;
    [SerializeField] private Transform end;
    [SerializeField] private float pullAmount;
    public float PullAmount => pullAmount;
    private IXRInteractor _pullingInteractor;
    public static event Action<Vector3,float> Pulled;
    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        _pullingInteractor = args.interactorObject;
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        _pullingInteractor = null;
        SetPull(start.position, 0.0f);
    }


    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);

        if (isSelected && updatePhase == XRInteractionUpdateOrder.UpdatePhase.Dynamic)
        {
            CheckPull();
        }
    }

    private void CheckPull()
    {
        var interactorPosition = _pullingInteractor.transform.position;
        var pullAmountNew = CalculatePull(interactorPosition);
        var pullPosition = CalculatePosition(pullAmountNew);
        SetPull(pullPosition, pullAmountNew);
    }

    private Vector3 CalculatePosition(float pull)
    {
        return Vector3.Lerp(start.position,end.position,pull);
    }

    private float CalculatePull(Vector3 pullPosition)
    {
        var startPosition = start.position;
        var pullDirection = pullPosition - startPosition;
        var targetDirection = end.position - startPosition;
        
        var maxLength = targetDirection.magnitude;
        targetDirection.Normalize();
        var pullValue = Vector3.Dot(pullDirection, targetDirection) / maxLength;
        pullValue = Mathf.Clamp(pullValue, 0.0f, 1.0f);
        return pullValue;
    }

    private void SetPull(Vector3 pullPosition, float pull)
    {
        if (pull != pullAmount) return;
        pullAmount = pull;
        Pulled?.Invoke(pullPosition, pull);
    }

    public override bool IsSelectableBy(IXRSelectInteractor interactor)
    {
        return base.IsSelectableBy(interactor) && interactor is XRDirectInteractor;
    }

    private void OnDrawGizmos()
    {
        if(start && end)
            Gizmos.DrawLine(start.position,end.position);
    }
}