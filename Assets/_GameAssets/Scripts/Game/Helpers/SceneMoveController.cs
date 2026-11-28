using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneMoveController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(MoveMap());
    }

    private IEnumerator MoveMap(){
        while (true)
        {
            transform.position += new Vector3(-0.1f,0f,0f);
            yield return new WaitForSeconds(0.1f);
        }
    }
}
