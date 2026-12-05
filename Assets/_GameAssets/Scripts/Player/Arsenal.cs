using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arsenal : MonoBehaviour, IDestroyable
{
    [SerializeField] private float destroyDelay = 0.8f;
    [SerializeField] private bool _isMissile;
    [SerializeField] private AudioClip _explodeSfx;
    [SerializeField] private Animator _animator;
    public void Destroy()
    {
        if(_isMissile)
        {
            SfxManager.Instance.Playsfx(_explodeSfx,transform.position);
            _animator.SetTrigger(Consts.PlayerStrings.MissileDestroyed);
        }
        Destroy(gameObject, _isMissile ? destroyDelay : 0f);
        
    }

    private void OnCollisionEnter2D(Collision2D target)
    {
        if(target.transform.TryGetComponent<IPlayer>(out IPlayer _)) return;
        if (target.transform.TryGetComponent<ITargetable>(out ITargetable _))
        {
            if (target.transform.TryGetComponent<IDestroyable>(out var targetAble))
            {
                targetAble.Destroy();
            }
        }
        Destroy();
    }
}
