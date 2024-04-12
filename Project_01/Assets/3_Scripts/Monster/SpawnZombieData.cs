using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum ZombieType { small, medium, big }

/// <summary>
/// 스크립터블 오브젝트의 데이터를 저장하고 있는적 클래스를 생성하는 클래스다.
/// zombie 클래스의 spawn을 하는 기능
/// </summary>
public class SpawnZombieData : MonoBehaviour
{
    [SerializeField] private List<ZombieData> zombieDatas;
    [SerializeField] GameObject zombiePrefab;

    private void Start()
    {
        for(int i = 0; i < zombieDatas.Count; i++)
        {
            var zombie = SpawnZombie((ZombieType)i);
            // SpawnZombieData를 컴포넌트로 가지고 있는 오브젝트의 자식으로 좀비가 생성된다.
            zombie.transform.parent = transform;
        }
    }

    public Zombie SpawnZombie(ZombieType zombieType)
    {
        Zombie newZombie = Instantiate(zombiePrefab).GetComponent<Zombie>();
        newZombie.zombieData = zombieDatas[(int)zombieType];    // 좀비 타입에 맞는 좀비 데이터 할당
        newZombie.name = zombieType.ToString();                 // 좀비의 게임오브젝트 이름 변경
        newZombie.OnLoadComponents();                           // 데이터 초기화
        return newZombie;
    }
}