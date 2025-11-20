using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Arrow : XRGrabInteractable
{
    [Header("Arrow Setting")] [SerializeField]
    private float speed = 2000.0f;

    [SerializeField] private Transform tip;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private new Collider collider;
    [SerializeField] private new Rigidbody rigidbody;
    private bool _launched;
    private Vector3 _lastPosition;

    private void OnValidate()
    {
        if (rigidbody == null)
        {
            rigidbody = GetComponent<Rigidbody>();
        }
    }

    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRDirectInteractor)
        {
            Clear();
        }

        base.OnSelectEntering(args);
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        if (args.interactorObject is Notch notch)
        {
            Launch(notch);
        }
    }

    private void Launch(Notch notch)
    {
        if (notch.IsReady)
        {
            SetLaunch(true);
            UpdateLastPosition();
            ApplyForce(notch.PullCalculator);
        }
    }

    private void ApplyForce(PullCalculator pullCalculator)
    {
        var power = pullCalculator.PullAmount;
        var force = transform.forward * speed * power;
        rigidbody.AddForce(force);
    }

    private void UpdateLastPosition()
    {
        _lastPosition = tip.position;
    }

    private void Clear()
    {
        SetLaunch(false);
        TogglePhysics(true);
    }


    private void TogglePhysics(bool active)
    {
        throw new System.NotImplementedException();
    }

    private void SetLaunch(bool active)
    {
        collider.isTrigger = active;
        _launched = active;
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);
        if (!_launched) return;
        switch (updatePhase)
        {
            case XRInteractionUpdateOrder.UpdatePhase.Fixed:
                SetDirection();
                break;
            case XRInteractionUpdateOrder.UpdatePhase.Dynamic:
                if (CheckCollided())
                {
                    _launched = false;
                }
                else
                {
                    UpdateLastPosition();
                }
                break;
        }
    }

    private bool CheckCollided()
    {
        if (!Physics.Linecast(_lastPosition, tip.position, out var hit, layerMask)) return hit.collider != null;
        TogglePhysics(false);
        ChildArrow(hit);
        CheckForHittable(hit);
        return hit.collider != null;
    }

    private void CheckForHittable(RaycastHit hitInfo)
    {
        var hitObject = hitInfo.transform.gameObject;
        var hittable = hitObject ? hitObject.GetComponent<IArrowHittable>() : null;
        hittable?.Hit(this);
    }

    private void ChildArrow(RaycastHit hitInfo)
    {
       transform.SetParent(hitInfo.collider.transform);
    }

    private void SetDirection()
    {
        if (rigidbody.velocity.z > 0.5f)
        {
            transform.forward = rigidbody.velocity;
        }
    }
}