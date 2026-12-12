using UnityEngine;

public class Stage4 : EnemyDeploy
{
    public GameObject develop2;
    public GameObject develop3;

    private bool Enemy1;
    private bool Enemy2;
    private bool EnemyRushStop;
    [SerializeField] private float EnemyRushTime;
    private int EnemyRushCount = 0;

    protected override void Start()
    {
        SpawnPoint = this.gameObject;
    }

    protected override void Update()
    {
        SpawnTime += Time.deltaTime;
        EnemyRushTime += Time.deltaTime;

        if (SpawnTime >= 36)
        {
            Enemy1 = false;
            Instantiate(develop2, SpawnPoint.transform.position, Quaternion.identity);
            SpawnTime = 0;
        }

        if (SpawnTime >= 24 && !Enemy1)
        {
            Enemy1 = true;
            Instantiate(develop1, SpawnPoint.transform.position, Quaternion.identity);
        }

        if (EnemyRushTime >= 25 && !EnemyRushStop)
        {
            EnemyRushCount++;
            Instantiate(develop3, SpawnPoint.transform.position, Quaternion.identity);
            EnemyRushTime = 0;

            if (EnemyRushCount == 5)
            {
                EnemyRushTime = 0;
                EnemyRushStop = true;
            }
        }

        if (EnemyRushTime >= 12 && !Enemy2)
        {
            Enemy2 = true;
            EnemyRushTime = 0;
            Instantiate(develop3, SpawnPoint.transform.position, Quaternion.identity);
        }
    }
}
