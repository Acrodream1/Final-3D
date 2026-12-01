using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    [SerializeField] private float _interactDistance = 5.0f;
    [SerializeField] private float _runDistance = 5.0f;
    [SerializeField] private Animator _animator;
    [SerializeField] private NavMeshAgent _navAgent;
    [SerializeField] private GameObject _explosionVFX;
    [SerializeField] private int _launchForce;

    private Transform _playerTransform;
    private bool _wasCaptured;

    private bool _ejected; // Having a bug where the npc will explode when captured. This prevents the npc from exploding early.

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        _playerTransform = GameObject.FindWithTag("Player").transform;
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (Vector3.Distance(transform.position, _playerTransform.position) <= _interactDistance && _navAgent.enabled)
        {
            // Use the GetPositionAwayFromPlayer() method to set this object's
            //      NavMeshAgent destination.
            Vector3 movePos = GetPositionAwayFromPlayer();
            _navAgent.SetDestination(movePos);
            // If used properly, this will make the NPC run away from the player.
        }

        _animator.SetBool("running", _navAgent.velocity.magnitude > 0.0f);
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private Vector3 GetPositionAwayFromPlayer()
    {
        Vector3 awayFromPlayer = transform.position + (transform.position - _playerTransform.position).normalized * _runDistance;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(awayFromPlayer, out hit, 1.0f, NavMesh.AllAreas))
        {
            return hit.position;
        }

        return transform.position;
    }
    
    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)

    // _launchForce applies to the force on the X and Z axis.

    private void launch()
    {
        Vector3 launchDir = transform.position - _playerTransform.position; // Gets a vector facing away from the player
        launchDir.y = 0; // This fixes the bug where the gecko only gets launched up

        launchDir.Normalize();

        Rigidbody npcRigidBody = gameObject.GetComponent<Rigidbody>();
        if (npcRigidBody == null)
        {
            return;
        }

        Vector3 finalForce = launchDir * _launchForce;
        npcRigidBody.AddForce(finalForce, ForceMode.Impulse);
    }
    public void PickUp ()
    {
        _wasCaptured = true;
        _navAgent.enabled = false;
        _animator.SetBool("trapped", true);
    }

    public void Drop()
    {
        _ejected = true;
        launch();
    }

    // ------------------------------------------------------------------------
    // Add a built-in Unity method to detect COLLISIONS.
    // IF this NPC was previously captured in the Katamari,
    //      then when it collides with something,
    //      it should explode.

    private void OnCollisionEnter(Collision collision)
    {
        if (_wasCaptured && _ejected)
        {
            GameObject _explosion = Instantiate(_explosionVFX, transform.position, Quaternion.identity);
            _explosion.SetActive(true);

            AudioSource _explosionSound = _explosion.GetComponent<AudioSource>(); // Storing the audiosource on the vfx was cleaner
            if (_explosionSound != null)
            {
                _explosionSound.Play();
            }

            Destroy(gameObject);
               
        }
    }
}
