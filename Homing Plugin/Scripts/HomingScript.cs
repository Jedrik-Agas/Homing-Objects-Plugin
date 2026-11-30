using System.ComponentModel.Design.Serialization;
using UnityEngine;

public class HomingScript : MonoBehaviour
{
    //YOffset in case root transform (e.g. player) is too low to the ground. Range is set to 0-1 to avoid the object going too high above the target.
    [Range(0f, 1f)]
    [SerializeField] private float YOffset;

    [SerializeField] private float ObjectSpeed;

    [SerializeField] private float RotationSpeed;

    [SerializeField] private string TagName;

    [SerializeField]private Transform Target;

    private Transform HomingObject;

    private Vector3 TargetPosition;

    private Rigidbody HomingObjectRigidbody;

    private bool IsAtTarget;

    void Start()
    {
        HomingObject = GetComponent<Transform>();
        HomingObjectRigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (IsAtTarget == false)
        {
            HomingObjectRigidbody.linearVelocity = HomingObject.forward * ObjectSpeed;
        }

        if (Target != null)
        {
            TargetPosition = new Vector3(Target.position.x, Target.position.y + YOffset, Target.position.z);

            var RotationTarget = Quaternion.LookRotation(TargetPosition - HomingObject.transform.position);

            HomingObjectRigidbody.MoveRotation(Quaternion.RotateTowards(HomingObject.transform.rotation, RotationTarget, (RotationSpeed * 100) * Time.deltaTime));

            if (HomingObject.position == TargetPosition)
            {
                IsAtTarget = true;
            }
            else
            {
                IsAtTarget = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(Target == null)
        {
            if (TagName != null)
            {
                if (other.gameObject.CompareTag(TagName))
                {
                    Target = other.transform;
                }
            }
            else
            {
                Physics.IgnoreCollision(other, GetComponent<Collider>());
            }
        }
    }
}
