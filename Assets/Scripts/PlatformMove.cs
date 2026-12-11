using UnityEngine;

public class PlatformMove : MonoBehaviour
{
    public Transform StartPoint;
    public Transform FinishPoint;
    public float speed = 3f;
    private Vector3 TargetPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = StartPoint.position;
        TargetPos = FinishPoint.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, TargetPos, speed*Time.deltaTime); //после этого платформа уезжает
        if (transform.position == TargetPos)
        {
            if (TargetPos == FinishPoint.position)
            {
                TargetPos = StartPoint.position;
            }
            else
            {
                TargetPos = FinishPoint.position;
            }
        }
    }
}
