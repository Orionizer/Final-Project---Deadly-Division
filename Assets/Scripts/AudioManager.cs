using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioClip BallHitSFX;
    [SerializeField][Range(0, 1)] float ballVolume = 1f;

    public void playBallSFX()
    {
        if (BallHitSFX != null)
        {
            AudioSource.PlayClipAtPoint(BallHitSFX, Camera.main.transform.position, ballVolume);
        }
    }
}
