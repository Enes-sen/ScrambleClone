using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapMoveController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // Start the coroutine to move the map
        StartCoroutine(MoveMap());
    }

    private IEnumerator MoveMap(){
        // Move the map to the left continuously
        while (true)
        {
            transform.position += new Vector3(-0.1f,0f,0f);
            yield return new WaitForSeconds(0.1f);
        }
    }
}
