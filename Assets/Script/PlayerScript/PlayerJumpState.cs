using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player player) : base(player) { }
    public override void Enter()
    {
        base.Enter();
            if (player.JumpCheck)
            {
                rb.velocity = new Vector2(rb.velocity.x, player.JumpForce);
                player.CoyoteCounter = 0f;
                player.JBufferCounter = 0f;
            }
        player.JumpCheck = true;
        anim.SetBool("isJumping", true);
    }
    public override void Update()
    {
        base.Update();
        player.Flip();
        if (player.IsGrounded && rb.velocity.y < 0.01f && Mathf.Abs(player.moveDir()) < 0.01f  )
            player.ChangeState(player.idleState);
        else if (player.IsGrounded && rb.velocity.y < 0.01f && Mathf.Abs(player.moveDir()) > 0.01f)
            player.ChangeState(player.moveState);
        if (!player.DashHolding) { player.SprintCheck = false; }
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        float targetSpeed = (player.DashHolding && player.SprintCheck) ? player.SprintSpeed : player.Speed;
        float moveDir =  player.moveDir();
        rb.velocity = new Vector2(targetSpeed * moveDir, rb.velocity.y);

        if (rb.velocity.y > 0f) 
        {
            if (player.JumpHolding)
                rb.gravityScale = player.JumpGravity;
            else
            {
                rb.gravityScale = player.JumpCut;
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool("isJumping", false);
    }

}
