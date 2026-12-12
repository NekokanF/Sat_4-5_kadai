using UnityEngine;

public class Stage3 : EnemyDeploy
{
    public GameObject EffectPoint;
    public GameObject BossEffect;
    public GameObject develop2;
    public GameObject develop3;

    private bool Enemy1;
    private bool BossSpawn;

    public float BossSpawnTime;

    protected override void Start()
    {
        SpawnPoint = this.gameObject;
        Instantiate(develop1, SpawnPoint.transform.position, Quaternion.identity);
        Instantiate(develop2, SpawnPoint.transform.position, Quaternion.identity);
    }

    protected override void Update()
    {
        SpawnTime += Time.deltaTime;
        BossSpawnTime += Time.deltaTime;

        if (SpawnTime >= 40)
        {
            Enemy1 = false;
            Instantiate(develop2, SpawnPoint.transform.position, Quaternion.identity);
            SpawnTime = 0;
        }

        if (SpawnTime >= 20 && !Enemy1)
        {
            Enemy1 = true;
            Instantiate(develop1, SpawnPoint.transform.position, Quaternion.identity);
        }

        if (BossSpawnTime >= 44 && !BossSpawn)
        {
            BossSpawn = true;
            Instantiate(BossEffect,EffectPoint.transform.position, Quaternion.identity);
            Instantiate(develop3, SpawnPoint.transform.position, Quaternion.identity);
            BossSpawnTime = 0;
        }
    }
}
