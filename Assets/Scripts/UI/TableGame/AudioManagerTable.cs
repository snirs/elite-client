using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.Audio;

public class AudioManagerTable : MonoBehaviour
{

    //public AudioSource[] audioSources;
    public AudioClip audioClipShuffle;
    public AudioClip[] audioClipThrowChips;

    public AudioClip audioClipCollectChips;
    public AudioClip audioClipDealCards;
    public AudioClip audioClipFlipCards;
    public AudioClip audioClipButtonClick;
    public AudioClip audioClipCheck;
    public AudioClip audioClipJackpotWinner;
    public AudioClip audioClipJackpotLoopFinish;

    public AudioSource audioSourceJackpotLoop;

    private AudioSource audioSource;


    public int currentAudioSource = 0;


    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayRandomChipSound()
    {

        int random = Random.Range(0, audioClipThrowChips.Length - 1);
        audioSource.PlayOneShot(audioClipThrowChips[random]);
    }

    // Update is called once per frame
    public void Play(SoundClip soundClip)
    {

        switch (soundClip)
        {
            case SoundClip.JACKPOT_LOOP:
                audioSourceJackpotLoop.Play();
                break;
            case SoundClip.JACKPOT_WINNER:
                audioSource.PlayOneShot(audioClipJackpotWinner);
                break;
            case SoundClip.JACKPOT_LOOP_FINISH:
                audioSource.PlayOneShot(audioClipJackpotLoopFinish);
                break;
            case SoundClip.COLLECT_CHIPS:
                audioSource.PlayOneShot(audioClipCollectChips);
                break;
            case SoundClip.DEAL_CARD:
                audioSource.PlayOneShot(audioClipDealCards);
                break;
            case SoundClip.SHUFFLE:
                audioSource.PlayOneShot(audioClipShuffle);
                break;
            case SoundClip.BUTTON_CLICK:
                audioSource.PlayOneShot(audioClipButtonClick);
                break;
            case SoundClip.FLIP_CARD:
                audioSource.PlayOneShot(audioClipFlipCards);
                break;
            case SoundClip.CHECK:
                audioSource.PlayOneShot(audioClipCheck);
                break;

        }
     
    }

    public void StopLoop(SoundClip soundClip)
    {
        switch (soundClip)
        {
            case SoundClip.JACKPOT_LOOP:
                audioSourceJackpotLoop.Stop();
                break;
        }
    }

    //private void UseNextAndPlay(AudioClip audioClip)
    //{
    //    audioSources++;
    //    if (currentAudioSource > audioSources.Length)
    //}
}
