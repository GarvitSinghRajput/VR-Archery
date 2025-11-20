using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Quiver : XRBaseInteractable
{
   [SerializeField] private Arrow arrowPrefab;
   protected override void OnEnable()
   {
      base.OnEnable();
      selectEntered.AddListener(CreateAndSelectArrow);
   }
   protected override void OnDisable()
   {
      base.OnDisable();
      selectEntered.RemoveListener(CreateAndSelectArrow);
   }
   private void CreateAndSelectArrow(SelectEnterEventArgs args)
   {
      var arrow = CreateArrow(args.interactorObject.transform);
      interactionManager.SelectEnter(args.interactorObject,arrow);
   }

   private Arrow CreateArrow(Transform parent)
   {
      var arrow = Instantiate(arrowPrefab, parent.position, parent.rotation);
      return arrow;
   }
}