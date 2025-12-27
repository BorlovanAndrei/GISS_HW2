using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject obstacolPrefab; 
    public Transform[] bucatiDrum;    

    void Start()
    {
        GenerareObstacole();
    }

    void GenerareObstacole()
    {
        foreach (Transform drum in bucatiDrum)
        {
            
            float randomX = Random.Range(-2f, 2f);

            Vector3 pozitieObstacol = drum.position + new Vector3(randomX, 1f, 0);

            Instantiate(obstacolPrefab, pozitieObstacol, drum.rotation);
        }
    }
}
