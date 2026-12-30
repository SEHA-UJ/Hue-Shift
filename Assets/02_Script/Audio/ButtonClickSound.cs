using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class ButtonClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip clickClip;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        
        Button[] buttons = GetComponentsInChildren<Button>(true);

        for (int i = 0; i < buttons.Length; i++)
            buttons[i].onClick.AddListener(PlayClick);
    }
    
    private void PlayClick()
    {
        audioSource.PlayOneShot(clickClip);
    }
}
