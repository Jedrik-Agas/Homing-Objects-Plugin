using System.Collections;
using System.Xml.Serialization;
using UnityEngine;

public class PointToPointScript : Interaction
{
    private GameObject Target;
    private int TargetPoint;
    private bool IsAtEnd = false;
    private bool IsMoving = false;

    [Space(10)]
    [Header("Object Details")]
    [SerializeField] private bool AutoMove;
    [SerializeField] private bool LoopPath;
    [SerializeField] private bool StopAtPoints;
    [SerializeField] Transform MovingObject;
    [SerializeField]private float ObjectSpeed;
    [SerializeField] private float WaitAtPointDelay;
    [SerializeField] private Transform[] PatrolPoints;

    private void Start()
    {
        if (AutoMove == true)
        {
            StartMovingToPoint();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (IsMoving == true)
        {
            //returns code if no points are set in array (nothing happens and the editor doesn't complain)
            if (PatrolPoints.Length == 0) return;

            //moves the object to next point location
            MovingObject.transform.position = Vector3.MoveTowards(MovingObject.transform.position, PatrolPoints[TargetPoint].position, ObjectSpeed * Time.deltaTime);

            //when the object gets to thepoint location, next point is set through function
            if (MovingObject.transform.position == PatrolPoints[TargetPoint].transform.position)
            {
                IncreaseTargetInt();

                //if true, the object stops at current point
                if(StopAtPoints == true)
                {
                    IsMoving = false;

                    if (AutoMove == true || OneShot == true)
                    {
                        //if automove is on or object can only be interacted with once, object will wait and move after a delay
                        StartCoroutine(WaitAtPoint());
                    }
                }
            }
        }
    }

    private void OnEnable()
    {
        OnShortInteraction += MoveToPoint;
    }

    private void OnDisable()
    {
        OnShortInteraction -= MoveToPoint;
    }

    private void MoveToPoint(GameObject instigator)
    {
        StartMovingToPoint();
    }

    //trigger events, set/ un-sets player transform to follow platform
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.transform.parent = MovingObject.transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.transform.parent = null;
        }
    }

    private void IncreaseTargetInt()
    {
        //sets next point
        if (IsAtEnd == false)
        {
            TargetPoint++;
        }
        //only applies if loopPath is false
        else
        {
            TargetPoint--;
        }

        // checks if loop path is true or false, either returns to start directly or by reversing back through previous points.
        if (TargetPoint >= PatrolPoints.Length)
        {
            if (LoopPath == true)
            {
                TargetPoint = 0;
            }
            else
            {
                IsAtEnd = true;
                TargetPoint--;
            }
        }

        //also only applies if loop path is false, restarts point to point from start
        if (TargetPoint < 0)
        {
            IsAtEnd = false;
            TargetPoint++;
        }
    }

    public void StartMovingToPoint()
    {
        if (MovingObject != null)
        {
            if (IsMoving == false)
            {
                IsMoving = true;
            }
        }
    }

    private IEnumerator WaitAtPoint()
    {
        yield return new WaitForSeconds(WaitAtPointDelay);
        StartMovingToPoint();
    }
}
