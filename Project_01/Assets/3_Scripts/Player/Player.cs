using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity
{
    public ManualCollider menualCollider;

    public PlayerData playerData;
    public Action OnChangedStats;

    protected override void Awake()
    {
        base.Awake();
        menualCollider = GetComponentInChildren<ManualCollider>();
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }

    private void InitPlayerData()
    {
        MAXHP = playerData.MaxHp;
        MAXMP = playerData.MaxMp;
    }

    public override void TakeDamage(int damage, Vector3 contactPos, GameObject hitEffectPrefabs = null)
    {
        base.TakeDamage(damage, contactPos, hitEffectPrefabs);
    }

    public override void OnLoadComponents()
    {
        base.OnLoadComponents();
    }
}
