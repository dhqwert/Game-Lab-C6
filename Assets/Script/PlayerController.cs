using UnityEngine;

public class PlayerController : MonoBehaviour {
    private Animator anim;
    
    private int speedHash;
    private int attackHash;

    void Start() {
        anim = GetComponent<Animator>();

        speedHash = Animator.StringToHash("Speed");
        attackHash = Animator.StringToHash("Attack");
    }

    void Update() {
        float move = Input.GetAxis("Horizontal");

        anim.SetFloat(speedHash, Mathf.Abs(move));

        if (Input.GetKeyDown(KeyCode.Space)) {
            anim.SetTrigger(attackHash);
        }
    }
}