using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    private float _timeRemaining = 1f;

    private void OnEnable()
    {
        _timeRemaining = 1f;
    }

    private void Update()
    {
        _timeRemaining -= Time.deltaTime;

        if (_timeRemaining <= 0)
        {
            Destroy(gameObject);
        }
    }
}
