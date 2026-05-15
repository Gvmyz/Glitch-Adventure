using System;
using JetBrains.Annotations;
using UnityEngine;

public class Constants {
    public static readonly int FIRE_ANIMATION_HASH = Animator.StringToHash("Fire");
    public static readonly int DIE_ANIMATION_HASH = Animator.StringToHash("Die");
    public static readonly int ATTACK_ANIMATION_HASH = Animator.StringToHash("Attack");
    // public static readonly int HEAL_ANIMATION_HASH = Animator.StringToHash("Heal");
    public static readonly String BASE_INTERACT_MESSAGE = "[E] to ";
    public static readonly String DAMAGEABLE_LAYER_NAME = "Damageable";
    public static readonly String CHALL1_SCENE = "Chall1_Scene";
    public static readonly String CHALL2_SCENE = "Chall2_Scene";
    public static readonly String CHALL3_SCENE = "Chall3_Scene";
    public static readonly int GHOST_DELAY_MS = 3000;
}