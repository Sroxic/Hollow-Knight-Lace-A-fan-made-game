using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class PlayerState
{
    protected Player player;
    protected Animator anim;
    protected Rigidbody2D rb;
    protected bool canJump=>player.CoyoteCounter>0 && player.JBufferCounter > 0;
    
   
    public PlayerState(Player _player) {
        this.player = _player;
        this.anim = _player.GetComponentInChildren<Animator>();
        this.rb = _player.GetComponent<Rigidbody2D>();
    }
    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void Update() { }
    public virtual void FixedUpdate() { }
}