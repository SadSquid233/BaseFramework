using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class FlipbookImage : MonoBehaviour
{
    [SerializeField] private int fps;
    [SerializeField] private List<Sprite> sprites;
    private Image targetImage;
    private CancellationToken token;
    
    private void Awake()
    {
        targetImage = GetComponent<Image>();
    }
    public void PlayAnimation()
    {
        
    }
}
