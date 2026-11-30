using System.Collections;
using UnityEngine;

public class MapGeneration : MonoBehaviour
{
    public GameObject mapUp;
    public GameObject mapDown;
    public Vector3 Pos1;
    public Vector3 Pos2;
    public Vector3 Pos3;
    bool Asked = false;
    float seconds;
    public static bool Started;
    public GameObject Wall;
    
    void Start()
    {
    }

    void Update()
    {
        if (Started)
        {
            seconds = Random.Range(1f, 3f);
            StartCoroutine(WaitForSeconds1());
            Started = false;
        }

        if(Asked)
        {
            Pos1.y = Random.Range(8f, 5f);
            Pos2.y = Random.Range(-6f, -5f);
            Asked = false;
            Instantiate(mapUp, Pos1, Quaternion.identity);
            Instantiate(mapDown, Pos2, Quaternion.identity);
            seconds = Random.Range(1f, 3f);
            StartCoroutine(WaitForSeconds1());
        }
    }

    IEnumerator WaitForSeconds1()
    {
        yield return new WaitForSeconds(seconds);
        Asked = true;   
        var r = Random.Range(1, 6);
        if(r == 5)
        {
            Pos3 = new Vector3(10f, 0.5f, Vector3.zero.z);
            Instantiate(Wall, Pos3, Quaternion.identity);
        }
    }
}
