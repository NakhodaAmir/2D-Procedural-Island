using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerManager : MonoBehaviour
{
    [Header("Components")]
    public Animator animator;
    public Rigidbody2D movementRigidbody2D;
    public SpriteRenderer spriteRenderer;
    public GameObject playerSprite;
    public SpriteRenderer shadowSpriteRenderer;
    public GameObject shadowSprite;
    public Collider2D movementCollider;
    public Tilemap seaLevelTilemap;
    public TilemapRenderer seaLevelTilemapRenderer;
    public Tilemap mountainLevelTilemap;
    public TilemapRenderer mountainLevelTilemapRenderer;
    public Tilemap mountainLevel1Tilemap;
    public TilemapRenderer mountainLevel1TilemapRenderer;
    public Sprite[] undersiredMountainSprites;

    [Header("Player Settings")]
    public float rollSpeed;
    public float runSpeed;
    public float jumpForce;
    public float gravity; 
    public float jumpOffset;
    [Range(1f, 2f)]
    public float maxShadowSize;
    [Range(0f, 1f)]
    public float shadowMinAlpha;
    public float knockBackForceX;
    public float knockBackForceY;

    public Vector2 MousePos { get; set; }
    public float HalfScreenWidth { get; private set; }
    public float HalfScreenHeight { get; private set; }
    public float Velocity { get; set; }
    public float MaxJumpHeight { get; set; } = 0;
    public bool IsGrounded { get; set; }
    public int CurrentSortingOrder { get; set; }
    public Vector2 EnempyPos { get; set; }

    public bool IsSpawnCallBack { get; set; } = false;
    public bool IsRollingCallBack { get; set; } = false;
    public bool IsGotHitCallBack { get; set; } = false;
    public bool IsGettingHitCallBack { get; set; } = false;

    FiniteStateMachine fsm = new FiniteStateMachine();

    void Awake()
    { 
        HalfScreenWidth = Screen.width / 2;
        HalfScreenHeight = Screen.height / 2;
        MousePos = new Vector2(Input.mousePosition.x - HalfScreenWidth, Input.mousePosition.y - HalfScreenHeight);
        fsm.Add((int)PlayerStates.SPAWN, new PlayerSpawnState(fsm, animator, this));
        fsm.Add((int)PlayerStates.IDLE, new PlayerIdleState(fsm, animator, this));
        fsm.Add((int)PlayerStates.MOVE, new PlayerMoveState(fsm, animator, this));
        fsm.Add((int)PlayerStates.ROLL, new PlayerRollState(fsm, animator, this));
        fsm.Add((int)PlayerStates.GOTHIT, new PlayerGotHitState(fsm, animator, this));
        fsm.Add((int)PlayerStates.DEATH, new PlayerDeathState(fsm, animator, this));

        fsm.SetCurrentState((int)PlayerStates.SPAWN);

        IsGrounded = true;
        CurrentSortingOrder = spriteRenderer.sortingOrder;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MousePos = new Vector2(Input.mousePosition.x - HalfScreenWidth, Input.mousePosition.y - HalfScreenHeight);

        if (Input.GetKeyDown(KeyCode.P) && !IsGettingHitCallBack)
        {
            fsm.SetCurrentState((int)PlayerStates.GOTHIT);
        }

        if (Input.GetKeyDown(KeyCode.O)) fsm.SetCurrentState((int)PlayerStates.DEATH);

        fsm.Update();
    }

    private void FixedUpdate()
    {
        fsm.FixedUpdate();
    }

    private void LateUpdate()
    {
        fsm.LateUpdate();
    }
}

public enum PlayerStates
{
    SPAWN,
    IDLE,
    MOVE,
    ROLL,
    GOTHIT,
    DEATH,
}
