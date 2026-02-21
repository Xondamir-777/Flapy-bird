using UnityEngine;

public class Spawner : MonoBehaviour
{
    public float waitTime = 10f;
    private float time = 0f;
    public GameObject obstacles;
    public float direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        if(time > waitTime)
        {
            GameObject go = Instantiate(obstacles);
            go.transform.position = transform.position + new Vector3(0f, Random.Range(-direction, direction), 0f);
            time = 0f;

            Destroy(go, 5);
        }
        time += Time.deltaTime;
    }
}
