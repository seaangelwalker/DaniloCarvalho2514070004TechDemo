using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class AnimationStateController : MonoBehaviour
{
    Animator animator;
    // int isWalkingHash;
    private bool isGrounded = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
       // isWalkingHash = Animator.StringToHash("isWalking");
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        bool isMoving = horizontal != 0f || vertical != 0f;
        animator.SetBool("IsWalking", isMoving);
        animator.SetBool("isInAir", !isGrounded);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            isGrounded = false;
            animator.SetBool("isInAir", true);
        }



       // bool isWalking = animator.GetBool(isWalkingHash);
       //  bool ButtonPress = Input.GetKey("w");


            //  if (!isWalking && ButtonPress)
            //   {
            //      animator.SetBool(isWalkingHash, true);
            //  }
            //  if (!isWalking && !ButtonPress)
            //  {
            //      animator.SetBool(isWalkingHash, false);
            // }

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
