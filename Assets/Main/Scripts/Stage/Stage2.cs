using UnityEngine;

public class Stage2 : EnemyDeploy
{
    public GameObject develop2;
    private bool Enemy1;
    private bool Enemy2;

    protected override void Start()
    {
        SpawnPoint = this.gameObject;
        Instantiate(develop1, SpawnPoint.transform.position, Quaternion.identity);
    }

    protected override void Update()
    {
        SpawnTime += Time.deltaTime;

        if (SpawnTime >= 5 && !Enemy2)
        {
            Enemy2 = true;
            Instantiate(develop2, SpawnPoint.transform.position, Quaternion.identity);
        }

        if (SpawnTime >= 21)
        {
            Enemy1 = false;
            Instantiate(develop2, SpawnPoint.transform.position, Quaternion.identity);
            SpawnTime = 0;
        }

        if (SpawnTime >= 14 && !Enemy1)
        {
            Enemy1 = true;
            Instantiate(develop1, SpawnPoint.transform.position, Quaternion.identity);
        }
    }
}
