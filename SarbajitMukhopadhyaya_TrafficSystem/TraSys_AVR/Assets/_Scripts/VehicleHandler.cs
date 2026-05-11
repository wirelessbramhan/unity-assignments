using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class VehicleHandler : MonoBehaviour
{
    [Header("Audio Attributes"), Space(10), SerializeField]
    private float _hornWaitTime = 1.0f;
    [SerializeField]
    private AudioClip _horn, _engine, _idle;
    public bool _moving = false;

    private AudioSource _speaker;
    float _timer;
    private void Awake()
    {
        _speaker = GetComponent<AudioSource>();
        _speaker.playOnAwake = false;

        //Randomised horn sounds for organic effect
        _hornWaitTime += Random.Range(0.0f, _hornWaitTime);
    }

    private void Start()
    {
        _timer = 0.0f;
        
        //Setting engine clip to play through mixer channel
        if (_engine)
        {
            _speaker.clip = _engine;
        }

        _speaker.Play();

        //StartCoroutine(SwitchClip(_idle));
    }

    private void Update()
    {
        if (!_moving) 
        {
            _timer += Time.deltaTime;
        }

        else
        {
            _timer = 0;
        }

        //Using repeated horns for busy traffic sounds
        if(_horn && _timer > _hornWaitTime)
        {
            _speaker.PlayOneShot(_horn);
            _timer = 0.0f;
        }
    }

    //private IEnumerator SwitchClip(AudioClip clip)
    //{
    //    yield return new WaitUntil(() => _moving = false);
        
    //    //setting clip to idle
    //    _speaker.clip = clip;
    //    yield return null;

    //    _speaker.Play();
    //    yield return null;
    //}

    //private void OnDisable()
    //{
    //    StopAllCoroutines();
    //}
}
