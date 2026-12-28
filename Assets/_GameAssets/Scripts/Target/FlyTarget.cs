using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyTarget : MonoBehaviour,IMoveable,IDestroyable, ITargetable
{
    [Header("Target Fields")]
    [SerializeField] private TargetFieldsSO _targetFieldsSO;
    [SerializeField] private Animator _animator;
    [SerializeField] private float _speed;
    private bool _islaunched;
    private bool _canLaunch;
    private float randomTime;
    private Rigidbody2D _rb2D;
    void Awake()
    {
        _rb2D = GetComponent<Rigidbody2D>();
        randomTime = (float)Random.Range(10, 30);
        _islaunched = false;
        _canLaunch = randomTime % 2 == 0f? true : false;
    }
    public void Destroy()
    {
        if (_islaunched && _targetFieldsSO.TargetType == TargetEnum.alienShipNormal)
        {
            float points = _targetFieldsSO.Points + 30f;
            ScoreManager.Instance.UpdateScore((int)points);
        }
        else
        {
            ScoreManager.Instance.UpdateScore(_targetFieldsSO.Points);
        }
        switch (_targetFieldsSO.TargetType)
            {
                case TargetEnum.alienShipNormal:
                case TargetEnum.None:
                    _animator.SetTrigger(Consts.TargetStrings.RocketDestroyed);
                    break;
                case TargetEnum.alienShipBig:
                    _animator.SetTrigger(Consts.TargetStrings.BaseDestroyed);
                    break;
                case TargetEnum.Saucer:
                    _animator.SetTrigger(Consts.TargetStrings.UFODestroyed);
                    break;
            }
        SfxManager.Instance.Playsfx(_targetFieldsSO.SfxClips[0],transform.position);
        Destroy(gameObject, 0.8f);
    }

    public void Move(Vector2 mDir)
    {
        if (_targetFieldsSO.TargetType != TargetEnum.Saucer && !_islaunched)
        {
            _animator.SetTrigger(_targetFieldsSO.TargetType == TargetEnum.alienShipNormal ? Consts.TargetStrings.RocketLaunched 
            : Consts.TargetStrings.BaseLaunched);
        }
        _islaunched = true;
        _rb2D.AddForce(_speed * Time.deltaTime * mDir,ForceMode2D.Force);
    }
    void Update()
    {
        if (Time.time > randomTime)
        {
            Move(Vector2.up);
        }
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
