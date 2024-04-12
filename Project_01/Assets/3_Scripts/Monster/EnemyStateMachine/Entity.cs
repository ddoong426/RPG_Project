using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    [Header("Status")]
    public int HP;
    public int AttackPower;
    public float AttackRange;
    public float ViewRange;

    public Rigidbody rigid;
    public Animator animator;

    protected virtual void Awake()
    {
        OnLoadComponents();
    }

    protected virtual void Start()
    {

    }

    protected virtual void Update()
    {

    }

    public virtual void OnLoadComponents()
    {
        rigid = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }
}
