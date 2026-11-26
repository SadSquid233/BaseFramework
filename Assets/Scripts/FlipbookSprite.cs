using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FlipbookSprite : MonoBehaviour
{
    [SerializeField] private int fps;
    [SerializeField] private List<Sprite> sprites;
    private SpriteRenderer targetSprite;
    private string sortingLayerName;
    private int sortingLayerId;
    private CancellationToken token;
    private int playIndex;

    private void Awake()
    {
        token = this.GetCancellationTokenOnDestroy();
        targetSprite = GetComponent<SpriteRenderer>();
    }

    public void Initialize(Func<List<Sprite>> spritesGetter, bool playOnAwake)
    {
        sprites = spritesGetter();
    }
    public async UniTaskVoid PlayAnimation()
    {
        if (sprites == null || sprites.Count == 0) return;
        float deltaTime = 1f / fps;
        var stream = UniTaskAsyncEnumerable.Interval(TimeSpan.FromSeconds(deltaTime));
        await foreach (var _ in stream.WithCancellation(token))
        {
            if (playIndex >= sprites.Count) break;
            targetSprite.sprite = sprites[playIndex];
            playIndex++;
        }

        targetSprite.sprite = null;
        playIndex = 0;
    }
}

[CustomEditor(typeof(FlipbookSprite))]
[CanEditMultipleObjects]
public class FlipbookSpriteEditor : Editor
{
    private int layer;
    public override async void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Play Animation", GUILayout.Height(30)))
        {
            var self = (FlipbookSprite)target;
            self.PlayAnimation();
        }

        //layer = EditorGUILayout.LayerField("Layer", layer);
    }
}
