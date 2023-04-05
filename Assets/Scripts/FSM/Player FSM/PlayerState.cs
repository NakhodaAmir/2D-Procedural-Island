using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerState : State
{
    protected Animator animator;
    protected PlayerManager playerManager;
    public PlayerState(FiniteStateMachine fsm, Animator animator, PlayerManager playerManager) : base(fsm)
    {
        this.animator = animator;
        this.playerManager = playerManager;
    }
}

public class PlayerSpawnState : PlayerState
{
    public PlayerSpawnState(FiniteStateMachine fsm, Animator animator, PlayerManager playerManager) : base(fsm, animator, playerManager) { }

    public override void Enter() 
    {
        
    }
    public override void Exit() 
    {
        playerManager.IsSpawnCallBack = false;
    }
    public override void Update() 
    {
        if(playerManager.IsSpawnCallBack)
        {
            fSM.SetCurrentState((int)PlayerStates.IDLE);
        }       
    }
    public override void FixedUpdate() { }
    public override void LateUpdate() { }
}

public class PlayerBaseState : PlayerState
{
    public PlayerBaseState(FiniteStateMachine fsm, Animator animator, PlayerManager playerManager) : base(fsm, animator, playerManager) { }
    
    public override void Enter() 
    {
        
    }
    public override void Exit() { }
    public override void Update()
    {
        if (playerManager.IsGrounded && Input.GetMouseButtonDown(1)) fSM.SetCurrentState((int)PlayerStates.ROLL);

        AdjustSpriteFlip();

        HandleGravityMechanic();

        HandleJumpMechanic();    
    }

    protected void HandleGravityMechanic()
    {
        if (!playerManager.IsGrounded)
        {
            playerManager.Velocity += playerManager.gravity * Time.deltaTime;

            float t = playerManager.playerSprite.transform.localPosition.y / playerManager.jumpOffset;

            playerManager.shadowSprite.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * playerManager.maxShadowSize, t);
            playerManager.shadowSpriteRenderer.color = Color.Lerp(new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, playerManager.shadowMinAlpha), t);
        }

        if (playerManager.playerSprite.transform.localPosition.y <= 0 && playerManager.Velocity < 0)
        {
            playerManager.Velocity = 0;
            playerManager.playerSprite.transform.localPosition = Vector3.zero;
            playerManager.IsGrounded = true;
            playerManager.spriteRenderer.sortingOrder = playerManager.CurrentSortingOrder;
            AdjustSortOrder(playerManager.spriteRenderer, 2);
            AdjustSortOrder(playerManager.shadowSpriteRenderer, 1);
            playerManager.movementCollider.enabled = true;
            animator.SetTrigger("Land");
        }
    }

    protected void HandleJumpMechanic()
    {
        if (Input.GetKeyDown(KeyCode.Space) && playerManager.IsGrounded)
        {
            playerManager.Velocity = playerManager.jumpForce;
            playerManager.spriteRenderer.sortingOrder = playerManager.mountainLevel1TilemapRenderer.sortingOrder + 2;
            playerManager.shadowSpriteRenderer.sortingOrder = playerManager.mountainLevel1TilemapRenderer.sortingOrder + 1;
            playerManager.movementCollider.enabled = false;
            animator.SetTrigger("Jump");
            playerManager.IsGrounded = false;
        }

        playerManager.playerSprite.transform.Translate(new Vector3(0, playerManager.Velocity, 0) * Time.deltaTime);
    }

    protected void AdjustSpriteFlip()
    {
        if ((playerManager.MousePos.x < 0 && !playerManager.spriteRenderer.flipX))
        {
            playerManager.spriteRenderer.flipX = true;
        }
        else if ((playerManager.MousePos.x > 0 && playerManager.spriteRenderer.flipX))
        {
            playerManager.spriteRenderer.flipX = false;
        }
    }

    protected void AdjustSortOrder(SpriteRenderer spriteRenderer, int offSet)
    {
        Vector3Int seaLevelCellPos = playerManager.seaLevelTilemap.WorldToCell(playerManager.gameObject.transform.position);
        Vector3Int mountainLevelCellPos = playerManager.mountainLevelTilemap.WorldToCell(playerManager.gameObject.transform.position);
        Vector3Int mountainLevel1CellPos = playerManager.mountainLevel1Tilemap.WorldToCell(playerManager.gameObject.transform.position);

        if (playerManager.seaLevelTilemap.GetTile(seaLevelCellPos) != null) spriteRenderer.sortingOrder = playerManager.seaLevelTilemapRenderer.sortingOrder + offSet;
        
        if(playerManager.undersiredMountainSprites.ToList().Contains(playerManager.mountainLevelTilemap.GetSprite(mountainLevelCellPos))) spriteRenderer.sortingOrder = playerManager.mountainLevelTilemapRenderer.sortingOrder + offSet;

        if (playerManager.undersiredMountainSprites.ToList().Contains(playerManager.mountainLevel1Tilemap.GetSprite(mountainLevel1CellPos))) spriteRenderer.sortingOrder = playerManager.mountainLevel1TilemapRenderer.sortingOrder + offSet;
    }
}

public class PlayerIdleState : PlayerBaseState
{
    public PlayerIdleState(FiniteStateMachine fsm, Animator animator, PlayerManager playerManager) : base(fsm, animator, playerManager) { }

    public override void Enter() 
    {
        base.Enter();
    }
    public override void Exit() 
    { 
        base.Exit();
    }
    public override void Update()
    {
        if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0) fSM.SetCurrentState((int)PlayerStates.MOVE);

        base.Update();
    }
    public override void FixedUpdate() 
    {
        base.FixedUpdate();
    }
    public override void LateUpdate() 
    {
        base.LateUpdate();
    }
}

public class PlayerMoveState : PlayerBaseState
{
    float horizontal;
    float vertical;

    readonly float moveLimiter = 0.7f;

    public PlayerMoveState(FiniteStateMachine fsm, Animator animator, PlayerManager playerManager) : base(fsm, animator, playerManager) 
    {
        
    }

    public override void Enter() 
    {
        base.Enter();

        animator.SetBool("Running", true);
    }
    public override void Exit() 
    {
        base.Exit();

        animator.SetBool("Running", false);
    }
    public override void Update()
    {
        if (horizontal == 0 && vertical == 0) fSM.SetCurrentState((int)PlayerStates.IDLE);

        base.Update();

        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
    }
    public override void FixedUpdate() 
    {
        if (horizontal != 0 && vertical != 0) // Check for diagonal movement
        {
            // limit movement speed diagonally, so you move at 70% speed
            horizontal *= moveLimiter;
            vertical *= moveLimiter;
        }

        playerManager.movementRigidbody2D.MovePosition((Vector2)playerManager.gameObject.transform.position + new Vector2(horizontal, vertical) * playerManager.runSpeed * Time.deltaTime);
    }
    public override void LateUpdate() 
    {
        base.LateUpdate();
    }
}

public class PlayerRollState : PlayerState
{
    Vector2 mouseDir;
    public PlayerRollState(FiniteStateMachine fsm, Animator animator, PlayerManager playerManager) : base(fsm, animator, playerManager) { }

    public override void Enter() 
    {
        mouseDir = playerManager.MousePos.normalized;
        animator.SetTrigger("Roll");
    }
    public override void Exit() 
    {
        
    }
    public override void Update()
    {
        if (!playerManager.IsRollingCallBack)
        {
            if (Input.GetAxisRaw("Horizontal") == 0 && Input.GetAxisRaw("Vertical") == 0)
            {
                fSM.SetCurrentState((int)PlayerStates.IDLE);
            }
            else
            {
                fSM.SetCurrentState((int)PlayerStates.MOVE);
            }
        }
    }
    public override void FixedUpdate() 
    {
        playerManager.movementRigidbody2D.MovePosition((Vector2)playerManager.gameObject.transform.position + mouseDir * playerManager.rollSpeed * Time.deltaTime);
    }
    public override void LateUpdate() { }
}

public class PlayerGotHitState : PlayerBaseState
{
    public PlayerGotHitState(FiniteStateMachine fsm, Animator animator, PlayerManager playerManager) : base(fsm, animator, playerManager) { }

    public override void Enter() 
    {
        playerManager.EnempyPos = new Vector2(UnityEngine.Random.Range(-3, 4), UnityEngine.Random.Range(-3, 4));
        animator.SetTrigger("GotHit");

        Vector2 hitDir = (playerManager.EnempyPos - (Vector2)playerManager.transform.position).normalized;

        playerManager.movementRigidbody2D.AddForce(hitDir * playerManager.knockBackForceX, ForceMode2D.Impulse);
        playerManager.Velocity += playerManager.knockBackForceY;
        playerManager.IsGrounded = false;
    }
    public override void Exit() 
    {
        playerManager.movementRigidbody2D.velocity = Vector2.zero;
    }
    public override void Update()
    {
        if (playerManager.IsGotHitCallBack)
        {
            playerManager.IsGotHitCallBack = false;

            if (Input.GetAxisRaw("Horizontal") == 0 && Input.GetAxisRaw("Vertical") == 0)
            {
                fSM.SetCurrentState((int)PlayerStates.IDLE);
            }
            else
            {
                fSM.SetCurrentState((int)PlayerStates.MOVE);
            }         
        }

        HandleGravityMechanic();

        playerManager.playerSprite.transform.Translate(new Vector3(0, playerManager.Velocity, 0) * Time.deltaTime);
    }
}

public class PlayerDeathState : PlayerBaseState
{
    public PlayerDeathState(FiniteStateMachine fsm, Animator animator, PlayerManager playerManager) : base(fsm, animator, playerManager) { }

    public override void Enter() 
    {
        animator.SetTrigger("Dead");
    }
    public override void Exit() { }
    public override void Update()
    {
        HandleGravityMechanic();

        playerManager.playerSprite.transform.Translate(new Vector3(0, playerManager.Velocity, 0) * Time.deltaTime);
    }
}