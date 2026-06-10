using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class managerText : MonoBehaviour
{
    public Text diamondText;
    private int diamondCount = 0;
    public ScoreData scoreData;
    public AudioSource levelSound;
    public AudioClip gemsound;
    public AudioClip shieldsound;
    public AudioClip jumpSound;
    public AudioClip playerAttackSound;
    public AudioClip mushroomDeathSound;


    void Start()
    {
        diamondCount = scoreData.diamondScore;
        diamondText.text = "x " + diamondCount;
    }

    public void AddPoints()
    {
        diamondCount++;
        diamondText.text = "x " + diamondCount;
        levelSound.PlayOneShot(gemsound);
    }

    public void ChangeScene()
    {
        scoreData.diamondScore = diamondCount;
        SceneManager.LoadScene("Main Menu");
    }

    public void ShieldSound()
    {
        levelSound.PlayOneShot(shieldsound);
    }

    public void JumpSound()
    {
        levelSound.PlayOneShot(jumpSound);
    }

    public void PlayerAttackSound()
    {
        levelSound.PlayOneShot(playerAttackSound);
    }

    public void MushroomDeathSound()
    {
        levelSound.PlayOneShot(mushroomDeathSound);
    }

}
