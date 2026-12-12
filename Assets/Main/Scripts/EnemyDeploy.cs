using UnityEngine;

public class EnemyDeploy : MonoBehaviour
{
    public float SpawnTime;
    public GameObject SpawnPoint;
    public GameObject develop1;

    protected virtual void Start()
    {
        SpawnPoint = this.gameObject;
    }

    protected virtual void Update()
    {
        SpawnTime += Time.deltaTime;

        if (SpawnTime >= 15)
        {
            EnemySpawn();
        }
    }

    public virtual void EnemySpawn()
    {
        Instantiate(develop1, SpawnPoint.transform.position, Quaternion.identity);
        SpawnTime = 0;
    }
}
