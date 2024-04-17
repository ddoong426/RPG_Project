using CameraSetting;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class PlayerManager : Player, ISaveManager
{
    [Header("Common Player Data")]
    [HideInInspector] public CharacterController characterController;


    [Header("플레이어 제약 조건")]
    public bool isPerformingAction = false;
    public bool applyRootMotion = false;
    public bool canRotate = true;
    public bool canMove = true;
    public bool canCombo = false;
    public bool isDead = false;

    [Header("Player Manager Script")]
    [HideInInspector] public PlayerAnimatorManager PlayerAnimationManager;
    [HideInInspector] public PlayerMovementManager playerMovementManager;
    [HideInInspector] public PlayerAudioManager playerAudioManager;
    public PlayerInGameUI playerInGameUI;

    protected override void Awake()
    {
        base.Awake();
        PlayerAnimationManager = GetComponent<PlayerAnimatorManager>();
        playerMovementManager = GetComponent<PlayerMovementManager>();
        playerAudioManager = GetComponent<PlayerAudioManager>();
        characterController = GetComponent<CharacterController>();
    }


    public override void OnLoadComponents()
    {
        base.OnLoadComponents();
    }

    public void SaveData(ref GameData gameData) // GameData 클래스의 플레이어의 현재 좌표를 저장
    {
        gameData.x = transform.position.x;
        gameData.y = transform.position.y;
        gameData.z = transform.position.z;
    }

    public void LoadData(GameData gameData)
    {
        Vector3 loadPlayerPos = new Vector3(gameData.x, gameData.y, gameData.z);
        transform.position = loadPlayerPos;
    }

    public override void TakeDamage(int damage, Vector3 contactPos, GameObject hitEffectPrefabs = null)
    {
        base.TakeDamage(damage, contactPos, hitEffectPrefabs);
        OnChangedStats?.Invoke();

        if (hitEffectPrefabs)
        {
            // 오브젝트 풀링 교체
            Instantiate(hitEffectPrefabs, Vector3.zero, Quaternion.identity);
        }

        if (isAlive)
        {
            // HIT
            anim.CrossFade("Hit", 0.2f);
            // VFX - Hit Effect manager로 색 변경
        }
        else
        {
            // DEAD
            isDead = true;
            anim.CrossFade("Dead", 0.2f);
        }
        Debug.Log($"플레이어가 {damage}만큼 피해를 입었습니다.");
    }
}
