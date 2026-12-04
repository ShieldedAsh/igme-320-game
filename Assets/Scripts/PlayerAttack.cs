using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerAugments))]
public class PlayerAttack : MonoBehaviour
{
    private InputAction attackAction;
    private Vector3 mousePosition;

    [SerializeField]
    private GameObject attackHitbox;
    public GameObject attackRangeVisualizer;
    private GameObject spawnedAttackRangeVisualizer;

    [SerializeField]
    private float attackDuration = 0.15f;

    [SerializeField]
    private float attackOffset = 0.75f;

    [SerializeField]
    protected Animator animator;

    [SerializeField]
    private float attackCooldown = 0.25f;

    private PlayerAugments augments;

    [SerializeField]
    public int baseDamage = 2;
    public int damage => augments.stats.Damage.ApplyInt(baseDamage);

    void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
        augments = GetComponent<PlayerAugments>();
        animator = GetComponent<Animator>();
        spawnedAttackRangeVisualizer = Instantiate(attackRangeVisualizer);
    }

    void Update()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        mousePosition.z = transform.position.z;

        spawnedAttackRangeVisualizer.transform.position = transform.position + (mousePosition - transform.position).normalized * attackOffset;

        if (attackCooldown <= 0.25f)
        {
            attackCooldown += Time.deltaTime;
        }

        if (attackCooldown >= 0.25f)
        {
            if (attackAction != null && attackAction.WasPressedThisFrame())
            {
                if (animator != null)
                {
                    animator.SetTrigger("Attack");
                }

                Attack();
                attackCooldown = 0.0f;
            }
        }
    }

    void Attack()
    {

        // Direction from player toward mouse
        Vector3 direction = (mousePosition - transform.position).normalized;

        // Position the hitbox in front of the player
        Vector3 spawnPosition = transform.position + direction * attackOffset;

        // Rotate the hitbox toward the mouse
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        // Spawn hitbox as a child of the player
        GameObject hitbox = Instantiate(attackHitbox, spawnPosition, rotation);

        hitbox.transform.SetParent(transform);

        Destroy(hitbox, attackDuration);
    }
}
