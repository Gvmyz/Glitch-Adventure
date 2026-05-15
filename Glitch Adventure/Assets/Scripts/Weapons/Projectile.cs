using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float projectileRange = 20f;
    [SerializeField] private GameObject destroyVFX;

    private Vector3 startPosition;

    private void Start() {
        startPosition = transform.position;
    }

    private void Update() {
        Move();
        DetectFireDistance();
    }

    public void UpdateProjectileRange(float projectileRange) {
        this.projectileRange = projectileRange;
    }

    public void UpdateMoveSpeed(float moveSpeed) {
        this.moveSpeed = moveSpeed;
    }
        
    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.GetComponent<Indestructible>()) {
            Instantiate(destroyVFX, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    private void DetectFireDistance() {
        if (Vector3.Distance(transform.position, startPosition) > projectileRange) {
            Destroy(gameObject);
        }
    }

    private void Move() {
        transform.Translate(Vector3.right * Time.deltaTime * moveSpeed);
    }
}
