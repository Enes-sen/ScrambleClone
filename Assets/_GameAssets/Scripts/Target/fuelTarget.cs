using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fuelTarget : MonoBehaviour,IDestroyable, ITargetable
{
    [Header("Target Fields")]
    [SerializeField] private TargetFieldsSO _targetFieldsSO;
    [SerializeField] private Animator _animator;

    public void Destroy()
    {
        ScoreManager.Instance.UpdateScore(_targetFieldsSO.Points);
        UiManager.Instance.ResetFuel();
        SfxManager.Instance.Playsfx(_targetFieldsSO.SfxClips[0],transform.position);
        _animator.SetTrigger(Consts.TargetStrings.FuelDestroyed);
        Destroy(gameObject, 0.8f);
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.transform.TryGetComponent(out IPlayer player))
        {
            if (other.transform.TryGetComponent(out IDestroyable destroyable))
            {
                destroyable.Destroy();
                Destroy();
            }
        }
    }

    
}
