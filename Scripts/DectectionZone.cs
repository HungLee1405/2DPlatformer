using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DectectionZone : MonoBehaviour
{
    public UnityEvent NoColliderRemain;
    public List<Collider2D> detectColliders = new List<Collider2D>();
    Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        detectColliders.Add(collision);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        detectColliders.Remove(collision);

        if (detectColliders.Count <= 0)
        {
            NoColliderRemain.Invoke();
        }
    }
}
