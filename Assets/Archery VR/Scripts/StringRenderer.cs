
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class StringRenderer: MonoBehaviour
{
    [SerializeField] private float stringWidth;
    [SerializeField] private Gradient pullColor;
    [SerializeField] private Transform top;
    [SerializeField] private Transform mid;
    [SerializeField] private Transform end;
    [SerializeField] private LineRenderer lineRenderer;
    private void OnValidate()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }
    }
    

    private void Update()
    {
        UpdatePosition();
    }

    private void OnEnable()
    {
        Application.onBeforeRender += UpdatePosition;
        PullCalculator.Pulled += UpdateColour;
    }

   

    private void OnDisable()
    {
        Application.onBeforeRender -= UpdatePosition;
        PullCalculator.Pulled -= UpdateColour;
    }
    private void UpdateColour(Vector3 pullPosition, float pullAmount)
    {
        var color = pullColor.Evaluate(pullAmount);
        lineRenderer.material.color = color;
    }
    private void UpdatePosition()
    {
        lineRenderer.startWidth = stringWidth;
        lineRenderer.endWidth = stringWidth;
        lineRenderer.SetPositions(new[]{top.position,mid.position,end.position});
    }
    
}