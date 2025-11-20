using UnityEngine;

public class Target : MonoBehaviour, IArrowHittable
{
    public void Hit(Arrow arrow)
    {
        Debug.Log("hit arrow");
    }
}