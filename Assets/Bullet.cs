using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float speed;

    private float timer;
    private float timeLimit = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = Random.Range(0.5f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        //speed = Random.Range(-1f, 1f);
        transform.Translate(Vector3.forward * speed);

        // delete self after a timers
        timer += Time.deltaTime;
        if (timer > timeLimit)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
