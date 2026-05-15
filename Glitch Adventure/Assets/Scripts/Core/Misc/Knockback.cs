using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knockback : MonoBehaviour
{
    public bool GettingKnockedBack {  get; private set; }
    
    private Rigidbody2D rb;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    public void GetKnockedBack(Transform damageSource, float thrustForce, float knockbackTime) {
        GettingKnockedBack = true;
        Vector2 force = (transform.position - damageSource.position).normalized * thrustForce;
        rb.AddForce(force, ForceMode2D.Impulse);
        StartCoroutine(KnockRoutine(knockbackTime));
    }

    private IEnumerator KnockRoutine(float knockbackTime) {
        yield return new WaitForSeconds(knockbackTime);
        GettingKnockedBack = false;
        rb.velocity = Vector2.zero;
    }
}
