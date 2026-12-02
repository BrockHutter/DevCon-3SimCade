using UnityEngine;

public class PlayerPush : MonoBehaviour
{
    public float pushPower = 2.0f;
    //When player hits something
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        //Do nothing if no rigidbody/iskinematic
        if (body == null || body.isKinematic)
        {
            return;
        }

        //Prevent objects from moving downward
        if (hit.moveDirection.y < -0.3f)
        {
            return;
        }

        //Calculate push direction on horizontal plane
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        body.velocity = pushDir * pushPower;
    }
}