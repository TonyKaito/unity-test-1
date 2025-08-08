using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject cube;
    public GameObject greenCube;
    public GameObject blueCube;


    private float posX;
    private float posZ;
    private Vector3 randomPos;

    private int randomNum;

    private float timer;
    private float tomerLimit = 1f; // 1 second

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer > tomerLimit)
        {
            timer = 0; // resets timer

            posX = Random.Range(-10, 10);
            posZ = Random.Range(-10, 10);
            randomPos = new Vector3(posX, 0.5f, posZ);

            randomNum = Random.Range(0, 3);

            Instantiate(cube, randomPos, Quaternion.identity);
        }
    }
}
