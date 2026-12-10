using UnityEngine;

public class ObjectPickup : MonoBehaviour
{
    public float pickupRange = 3f;
    public Transform holdPosition;

    private GameObject heldObject;

    private Vector3 originalScale;

    void Update()
    {
        //Press E to pickup or drop
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject == null)
            {
                TryPickup();
            }
            else
            {
                DropObject();
            }
        }
    }

    void TryPickup()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, pickupRange))
        {
            if (hit.collider.CompareTag("Cube") ||
                hit.collider.CompareTag("Pyramid") ||
                hit.collider.CompareTag("Sphere") ||
                hit.collider.CompareTag("Cylinder"))
            {
                heldObject = hit.collider.gameObject;

                //Save object scale
                originalScale = heldObject.transform.lossyScale;

                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                }

                //Attach object to hold position
                heldObject.transform.SetParent(holdPosition);

                //Preserve object scale
                heldObject.transform.localScale = originalScale;

                heldObject.transform.localPosition = Vector3.zero;
                heldObject.transform.localRotation = Quaternion.identity;
            }
        }
    }

    void DropObject()
    {
        heldObject.transform.SetParent(null);

        //Restore object scale
        heldObject.transform.localScale = originalScale;

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
        }

        heldObject = null;
    }
}