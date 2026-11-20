using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    private GameObject breathPrefab;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Attack()
    {
        GameObject breathClone = Instantiate(breathPrefab);
        breathClone.transform.position = this.transform.position;
        // 正面方向のVector3
        Vector3 dir = this.transform.forward;
        breathClone.transform.rotation = Quaternion.LookRotation(dir);
    }
}
