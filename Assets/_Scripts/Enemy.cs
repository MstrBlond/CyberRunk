using UnityEngine.AI;
using UnityEngine;

public class Enemy : MonoBehaviour {
    // TODO AutoTarget search
    
    private UnityEngine.Transform target;

    [Header("Player Detection")]
    private float radiusOfSight;
    [SerializeField]
    private float sightCheckIntertval = 0.2f;
    private float nextSightCheck;

    [Header("Layer Masks")]
    [SerializeField]
    LayerMask wallsLayerMasks;
    [SerializeField]
    LayerMask playerLayerMask;

    [SerializeField]
    GameObject targetMarker;
    private GameObject currentTargetMarker;

    private  NavMeshAgent agent;

    private  UnitDataHolder unitDataHolder;
    

    private void Awake() {
        unitDataHolder = GetComponent<UnitDataHolder>();
        
        if (unitDataHolder.unitDataSO != null) {
            radiusOfSight = unitDataHolder.unitDataSO.radiusOfSight;
        } else {
            Debug.LogError(this.name + " Doesn't have UnitDataHolder with attached UnitDataSO");
        }

        
    }

    private void Start() {

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = unitDataHolder.unitDataSO.speed;
        agent.stoppingDistance = unitDataHolder.unitDataSO.baseAimingRange * 0.9f; // останавливаться на 10% ближе дальности оружия.

        float randomOffset = Random.Range(0.01f, sightCheckIntertval);
        nextSightCheck = Time.time + randomOffset;

        target = GameObject.FindWithTag("Player").transform;
        agent.SetDestination(target.transform.position);
    }



    private void Update() {

        LookForTarget();
        //Debug.Log(this.name + "UPDATE performed");
        // HACK
        if (Input.GetKeyDown(KeyCode.E))
        {
            agent.SetDestination(target.position);
            //Debug.Log(this.name + "FOLLOWING SYSTEM: Brutally set destination for agent ");
        }

    }

    private void LookForTarget() {
        //Debug.Log(this.name + "FOLLOWING SYSTEM: LookForTarget performed!");
        //Debug.Log(this.name + "FOLLOWING SYSTEM: next sight check time is " + nextSightCheck);
        //Debug.Log(this.name + "FOLLOWING SYSTEM: current tiem is  " + Time.time);

        if (Time.time > nextSightCheck) {
            //Debug.Log(this.name + "FOLLOWING SYSTEM: Time is bigger than next check time");
        }

        if (Time.time >= nextSightCheck) {
            nextSightCheck = Time.time + sightCheckIntertval;
            //Debug.Log(this.name + "FOLLOWING SYSTEM: Time to check for target!");
            
                agent.SetDestination(target.position);
                //Debug.Log(this.name + "FOLLOWING SYSTEM: agent got destination set");
#if UNITY_EDITOR
                //HACK this is visual marker. Remove in final build
                //if (currentTargetMarker != null) Destroy(currentTargetMarker);
                //currentTargetMarker = Instantiate(targetMarker, target.position, Quaternion.identity);
#endif
            
        }
    }
    /*
    private bool CanSeeTarget() {
        //Physics2D.OverlapCircle(transform.position, radiusOfSight, playerLayerMask) != null
        Debug.Log(this.name + "FOLLOWING SYSTEM: checking if can see target");
        Debug.Log(this.name + "FOLLOWING SYSTEM: agent radius of sight is " + radiusOfSight);
        if (Vector2.Distance(transform.position, target.position) <= radiusOfSight) {
            // If hero is in range of enemy's sight
            // TODO change the way of measuring this!

            Debug.Log(this.name + "FOLLOWING SYSTEM: distance to target is less than radius of sight");

            Vector2 directionToTarget = (target.position - transform.position).normalized;
            //float distanceToTarget = Vector2.Distance(transform.position, target.position);

            RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToTarget, radiusOfSight, playerLayerMask);
            // HACK
            Debug.Log(this.name + "FOLLOWING SYSTEM: hit collider is " + (bool)(hit.collider!=null));
            if (hit.collider != null) Debug.Log(this.name + "FOLLOWING SYSTEM: hit collider is " + hit.collider.name);

            //if (hit.collider != null) Debug.Log(this.name + "FOLLOWING SYSTEM: hit collider" + hit.transform.name);
            return (hit.collider != null); // Didn't hit wallsLayerMask
        }
        else {
            return false;
        }

    }
    */
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radiusOfSight);
    }
}
