using UnityEngine;

public class Stage1 : EnemyDeploy
{
    protected override void Start()
    {
        SpawnPoint = this.gameObject;
        Instantiate(develop1, SpawnPoint.transform.position, Quaternion.identity);
    }

    protected override void Update()
    {
        SpawnTime += Time.deltaTime;

        if (SpawnTime >= 15)
        {
            Instantiate(develop1, SpawnPoint.transform.position, Quaternion.identity);
            SpawnTime = 0;
        }
    }
}
