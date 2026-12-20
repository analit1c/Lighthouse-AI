using UnityEngine;

public class ZombieAnimationTestSequencer : MonoBehaviour
{
    private readonly string[] triggers = { "PlayWalkFWD", "PlayAttack1", "PlayAttack2", "PlayTakeDamage", "PlayDie" };
    private Animator animator;
    private int index;
    private float timer;
    private void Start() { animator = GetComponentInChildren<Animator>(); Debug.Log("Zombie animation test started: Idle"); }
    private void Update() {
        if (animator == null) return;
        timer += Time.deltaTime;
        if (timer >= 2.5f && index < triggers.Length) {
            timer = 0f;
            animator.SetTrigger(triggers[index]);
            Debug.Log("Zombie animation test state: " + triggers[index].Replace("Play", ""));
            index++;
        }
        if (index >= triggers.Length) enabled = false;
    }
}
