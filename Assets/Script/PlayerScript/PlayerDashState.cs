using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerState
{
    private float dashDuration;
    private float dashDirection;
    public PlayerDashState(Player _player) : base(_player) { }
    public override void Enter()
    {
        base.Enter();
        anim.SetBool("isDash", true);
        dashDirection = player.FaceDirection;
        dashDuration = player.DashDuration;
        rb.gravityScale = 0f;
    }

    public override void Update()
    {
        base.Update();
        dashDuration -= Time.deltaTime;
        if (dashDuration < 0f)
        {
            if (!player.DashHolding)
            {
                player.SprintCheck = false;
                if (player.IsGrounded)
                {
                    if (Mathf.Abs(player.MoveInput.x) > 0.01f)
                        player.ChangeState(player.moveState);
                    else if (Mathf.Abs(player.MoveInput.x) < 0.01f)
                        player.ChangeState(player.idleState);
                }
                else
                {
                    player.JumpCheck = false;
                    player.ChangeState(player.jumpState);
                }
            } else
            {
                player.SprintCheck = true;
                if (player.IsGrounded)
                {
                    player.ChangeState(player.moveState );
                }
                else
                {
                    player.JumpCheck = false;
                    player.ChangeState(player.jumpState);
                }
            }
        } 

    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        rb.velocity = new Vector2(dashDirection * player.DashSpeed, 0);
    }

    public override void Exit() {

        base.Exit();
        player.ApplyGravity();
        player.DCooldownCounter = player.DashCooldown;
        anim.SetBool("isDash", false);

    }
   
}
