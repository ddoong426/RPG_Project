using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ScriptableObject - 대량의 데이터를 사용하기 위해서 사용

[CreateAssetMenu(fileName = "ZombieData", menuName = "Data/ZombieData", order = int.MaxValue)]
public class ZombieData : ScriptableObject
{
    public string zombieName;
    public int HP;
    public int Attack;
    public float attackRange;
    public float viewRange;
}