using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapMoveController : MonoBehaviour
{
    // Start is called before the first frame update
    private GameObject _map;
    void Start()
    {
        _map = transform.parent.gameObject;
        // Start the coroutine to move the map
        StartCoroutine(MoveMap());
    }

    private IEnumerator MoveMap(){
        // Move the map to the left continuously
        while (true)
        {
            _map.transform.position += new Vector3(-0.3f,0f,0f);
            yield return new WaitForSeconds(0.1f);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.transform.TryGetComponent(out ITargetable targetable))
        {
            return; // Do nothing if the collided object is ITargetable
        }
        if (other.transform.TryGetComponent(out IPlayer Player))
        {
            if (other.transform.TryGetComponent(out IDestroyable destroyable))
            {
                if(Player.PlayerHp <= 0)
                {
                    StopCoroutine(MoveMap());
                }
                destroyable.Destroy();
                    
            }
        }
    }
}
