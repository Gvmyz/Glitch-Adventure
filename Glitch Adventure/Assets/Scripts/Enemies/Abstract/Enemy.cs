using System.Collections;
using UnityEngine;

public abstract class Enemy: MonoBehaviour, IEnemy {
    [SerializeField] protected LayerMask playerMask;
    [SerializeField] protected float playerDetectionRadius = 3f;
    [SerializeField] protected float rangeToAttackPlayer = 4f;
    [SerializeField] protected GameObject hitbox;
    
    [Header("Dissolve Effect")]
    [SerializeField] private float dissolveSpeed = 1f;
    [ColorUsageAttribute(true, true)]
    [SerializeField] private Color inColor;

    private Material[] materials;
    private float dissolveAmount = -0.1f;
    
    protected Animator animator;
    private Knockback knockback;
    protected bool isDead = false;
    protected Rigidbody2D rb;
    protected Transform target;
    protected EnemyHealthSystem healthSystem;
    protected bool isAttacking = false;
    protected IWeapon weapon;
    protected SpriteRenderer[] spriteRenderers; 

    protected virtual void Awake() {
        animator = GetComponent<Animator>();
        knockback = GetComponent<Knockback>();
        rb = GetComponent<Rigidbody2D>();
        healthSystem = GetComponent<EnemyHealthSystem>();
        weapon = GetComponentInChildren<IWeapon>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        materials = new Material[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++) {
            materials[i] = spriteRenderers[i].material;
        }
    }

    protected virtual void Start() {
        healthSystem.HealthChanged += HealthSystemOnHealthChanged;
        StartCoroutine(DissolveRoutine());
    }

    private IEnumerator DissolveRoutine() {
        foreach (var mat in materials) {
            mat.SetColor("_DissolveColor", inColor);
        }

        dissolveAmount = -0.1f; 
        while (dissolveAmount < 1f) {
            dissolveAmount += Time.deltaTime * dissolveSpeed;

            foreach (var mat in materials) {
                mat.SetFloat("_DissolveAmount", dissolveAmount);
            }

            yield return null;
        }

        dissolveAmount = 1f; 
    }

    protected virtual void HealthSystemOnHealthChanged(object sender, float healthPercentageLeft) {
        if (healthPercentageLeft <= 0) {
            Die();
        }
    }

    protected virtual void FixedUpdate() {
        if (IsHittable()) return;
    }

    public bool IsHittable() { // Todo: if overriden ` virtual`
        return knockback.GettingKnockedBack || isDead;
    }
    
    protected bool IsPlayerInDetectionRange() {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, playerDetectionRadius, playerMask);
        if (hit) {
            target = hit.transform;
            return true;
        }
        target = null;
        return false;
    }

    protected abstract void Attack();
    
    protected virtual IEnumerator TimeBetweenAttacksRoutine() {
        yield return new WaitForSeconds(weapon.GetWeaponInfo().WeaponCooldown);
        isAttacking = false;
    }

    protected virtual void Die() {
        isDead = true;
        GetComponent<Collider2D>().enabled = false;
        ((MonoBehaviour)weapon).gameObject.SetActive(false);
        animator.SetTrigger(Constants.DIE_ANIMATION_HASH);
        hitbox.SetActive(false);
    }
    
    protected bool CanAttack() {
        return !isAttacking && !isDead;
    }
    
    /*public void DissolveIn(float speed, Color color)
    {
        mat.SetColor("_DissolveColor", color);
        if (dissolveAmount < 1)
            dissolveAmount += Time.deltaTime * dissolveSpeed;
    }*/
}