using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

public class PlayerMoveState : PlayerState
{
    public PlayerMoveState(Player _player) : base(_player){}

    public override void Enter()
    {
        base.Enter();
        if(player.IsGrounded)
            if (player.DashHolding && player.SprintCheck)
            {
                anim.SetBool("isSprint", true);
            }   else
            {
                anim.SetBool("isWalking", true);
            }
                
    }
    public override void Update()
    {
        player.Flip();
        base.Update();
        if (!player.DashHolding) { player.SprintCheck = false; }
        bool autoSprint = player.DashHolding && player.SprintCheck;
        if (canJump)
            player.ChangeState(player.jumpState);
        else if (Mathf.Abs(player.MoveInput.x) < 0.01f && !autoSprint)
            player.ChangeState(player.idleState);

    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        
        float targetSpeed = (player.DashHolding && player.SprintCheck) ? player.SprintSpeed : player.Speed;
        float moveDir = player.moveDir();
        rb.velocity = new Vector2(targetSpeed * moveDir, rb.velocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool("isWalking", false);
        anim.SetBool("isSprint", false);
    }
}
