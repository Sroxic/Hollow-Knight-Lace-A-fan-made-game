using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player player) : base(player){}

    public override void Enter() {
        player.SprintCheck = false;
        anim.SetBool("isIDLE", true);
       
    }

    public override void Update()
    {
        base.Update();
        if (canJump)
           player.ChangeState(player.jumpState);
        else if (Mathf.Abs(player.MoveInput.x) > 0.1f)
            player.ChangeState(player.moveState);
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        rb.velocity = new Vector2(0, rb.velocity.y);
    }
    public override void Exit() { anim.SetBool("isIDLE", false); }
}
