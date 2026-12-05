using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MysteryTarget : MonoBehaviour,IDestroyable, ITargetable
{
    [Header("Target Fields")]
    [SerializeField] private TargetFieldsSO _targetFieldsSO;
    [SerializeField] private TextMesh _targetText;
    [SerializeField] private Animator _animator;
    [SerializeField] private int[] _targetmultipliers;
    private int _targetMultiplier;
    private void Awake()
    {
        _targetText.text = "";
        int randomIndex = Random.Range(0, _targetmultipliers.Length);
        _targetMultiplier = _targetmultipliers[randomIndex];
    }
    
    public void Destroy()
    {
        int score = _targetFieldsSO.Points * _targetMultiplier;
        _targetText.text = score.ToString();
        ScoreManager.Instance.UpdateScore(score);
        _animator.SetTrigger(Consts.TargetStrings.MysteryDestroyed);
        SfxManager.Instance.Playsfx(_targetFieldsSO.SfxClips[0],transform.position);
        Destroy(gameObject, 0.1f);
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
