using System.Collections;
using System.Collections.Generic;
using PredefineEnums;
using Tool;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Help = Tool.Help;

public enum TransitionMode
{
    FixedTime,
    FixedSpeed,
}

[RequireComponent(typeof(Slider))]
public class TransitionalSlider : MonoBehaviour
{
    public TransitionMode TransitionMode_ => transitionMode;
    [SerializeField] private Color backgroundColor;
    [SerializeField] private Color fillColor;
    [SerializeField] private Color transitionColor;
    [SerializeField] private TransitionMode transitionMode;
    
    [SerializeField]
    [HideInInspector]
    private float time;
    [SerializeField]
    [HideInInspector]
    private float speed;
    [SerializeField] 
    [HideInInspector] 
    private float progress;
    
    private Slider slider;
    private Image helpFill;
    private float varyProgress;
    private bool isVarying;
    private float startValue;
    private float endValue;
    private float timer;
    
    private float lastProgress;

    private void Awake()
    {
        GetReferences();
    }

    private void Update()
    {
        UpdateVisual();
    }

    private void OnValidate()
    {
    }

    private void GetReferences()
    {
        slider ??= GetComponent<Slider>();
        helpFill ??= this.transform.Find("Background/HelpFill").GetComponent<Image>();
    }

    private void UpdateVisual()
    {
        progress = Mathf.Clamp01(progress);
        if (transitionMode == TransitionMode.FixedTime)
        {
            // if (lastProgress != 0 && !Calculate.IsCanEquals(progress, lastProgress, 0.001f))
            // {
            //     isVarying = false;
            // }
            if (!isVarying)
            {
                if (slider.value < progress)
                {
                    startValue = slider.value;
                    endValue = progress;
                    helpFill.fillAmount = progress;
                    timer = 0;
                    isVarying = true;
                    lastProgress = progress;
                }
                else if (slider.value > progress)
                {
                    startValue = helpFill.fillAmount;
                    endValue = progress;
                    slider.value = progress;
                    timer = 0;
                    isVarying = true;
                    lastProgress = progress;
                }
            }
            else
            {
                if (time == 0) return;
                timer += Time.deltaTime;
                varyProgress = timer / time;
                varyProgress = Mathf.Clamp01(varyProgress);
                if (varyProgress < 1)
                {
                    if (startValue < endValue)
                    {
                        slider.value = Mathf.Lerp(startValue, endValue, varyProgress);
                    }
                    else if (startValue > endValue)
                    {
                        helpFill.fillAmount = Mathf.Lerp(startValue, endValue, varyProgress);
                    }
                }
                else
                {
                    isVarying = false;
                    if (startValue < endValue)
                    {
                        slider.value = endValue;
                    }
                    else if (startValue > endValue)
                    {
                        helpFill.fillAmount = endValue;
                    }
                    startValue = endValue = timer = varyProgress = 0;
                }
            }
        }
        else if (transitionMode == TransitionMode.FixedSpeed)
        {
            
        }
    }
}

[CustomEditor(typeof(TransitionalSlider))]
[CanEditMultipleObjects]
public class TransitionalSliderEditor : Editor
{
    private SerializedProperty timeProperty;
    private SerializedProperty speedProperty;
    private SerializedProperty progressProperty;

    private void OnEnable()
    {
        timeProperty = serializedObject.FindProperty("time");
        speedProperty = serializedObject.FindProperty("speed");
        progressProperty = serializedObject.FindProperty("progress");
    }
    
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        var slider = (TransitionalSlider)target;
        if (slider.TransitionMode_ == TransitionMode.FixedTime)
        {
            timeProperty.floatValue = EditorGUILayout.FloatField("time", timeProperty.floatValue);
        }
        else if (slider.TransitionMode_ == TransitionMode.FixedSpeed)
        {
            speedProperty.floatValue = EditorGUILayout.FloatField("speed", speedProperty.floatValue);
        }

        progressProperty.floatValue = EditorGUILayout.Slider("Progress", progressProperty.floatValue, 0f, 1f);
        serializedObject.ApplyModifiedProperties();
    }
}
