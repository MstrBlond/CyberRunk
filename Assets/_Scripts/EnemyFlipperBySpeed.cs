using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyFlipperBySpeed : MonoBehaviour {

    private NavMeshAgent agent;
    [SerializeField] private UnityEngine.Transform visualTransform;

    private float flipTreshold = 0.1f;

    private void Awake() {
        agent = GetComponent<NavMeshAgent>();
    }
    private void Start()
    {
        int i = Random.Range(0, 2);
        if (i == 0) {
            FlipLeft();
        } else {
            FlipRight();
        }

    }
    private void Update() {
       if (agent!= null && visualTransform != null) FlipSprite();
    }

    private void FlipSprite()
    {
        Vector3 desiredVel = agent.desiredVelocity;
        float xVel = desiredVel.x;

        if (xVel < -flipTreshold)
        {
            FlipLeft();
        }
        else if (xVel > flipTreshold)
        {
            FlipRight();
        }
    }

    private void FlipRight() {
        Vector3 theScale = visualTransform.localScale;
        theScale.x = -Mathf.Abs(theScale.x);
        visualTransform.localScale = theScale;
    }
    private void FlipLeft() {
        Vector3 theScale = visualTransform.localScale;
        theScale.x = Mathf.Abs(theScale.x);
        visualTransform.localScale = theScale;
    }
}
