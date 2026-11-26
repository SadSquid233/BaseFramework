using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class FlipbookAnimationGenerator : EditorWindow
{
    private const string DefaultOutputPath = "Assets/FlipbookAnimations";
    private DefaultAsset inputSingleFolder;
    private DefaultAsset inputMultipleFolder;
    private bool isLoop;
    private int fps;

    [MenuItem("Custom/序列帧动画生成器")]
    public static void ShowWindow()
    {
        GetWindow<FlipbookAnimationGenerator>("序列帧动画生成器");
    }

    private void OnGUI()
    {
        GUILayout.Space(15);
        inputSingleFolder =
            (DefaultAsset)EditorGUILayout.ObjectField("文件夹:", inputSingleFolder, typeof(DefaultAsset), false);
        GUILayout.Space(15);
        inputMultipleFolder =
            (DefaultAsset)EditorGUILayout.ObjectField("根文件夹:", inputMultipleFolder, typeof(DefaultAsset), false);
        GUILayout.Space(15);
        isLoop = EditorGUILayout.Toggle("是否循环:", isLoop);
        GUILayout.Space(15);
        fps = EditorGUILayout.IntField("每秒帧数:", fps);
        GUILayout.Space(15);
        if (inputSingleFolder && !inputMultipleFolder)
        {
            if (GUILayout.Button("开始生成动画", GUILayout.Height(40)))
            {
                SingleGenerateAnimaion();
            }
        }

        if (inputMultipleFolder && !inputSingleFolder)
        {
            if (GUILayout.Button("开始批量生成动画", GUILayout.Height(40)))
            {
                MultipleGenarateAnimation();
            }
        }
    }

    private void SingleGenerateAnimaion()
    {
        string inputPath = AssetDatabase.GetAssetPath(inputSingleFolder);
        string outputPath = null;
        string folderName = Path.GetFileName(inputPath);
        SetPathByFolderName(ref folderName);
        outputPath = $"{DefaultOutputPath}/{folderName}";
        bool result = SaveAnimation(inputPath, outputPath);
        if (result)
        {
            EditorUtility.DisplayDialog("提示", "成功", "确定");
        }
        else
        {
            EditorUtility.DisplayDialog("提示", "失败", "确定");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private void MultipleGenarateAnimation()
    {
        string inputRootPath = AssetDatabase.GetAssetPath(inputMultipleFolder);
        string outputPath = null;
        string rootFolderName = Path.GetFileName(inputRootPath);
        SetPathByFolderName(ref rootFolderName);
        string[] subFolders = AssetDatabase.GetSubFolders(inputRootPath);
        if (subFolders == null || subFolders.Length == 0)
        {
            EditorUtility.DisplayDialog("提示", "根文件夹下没有任何子文件夹", "退出");
            return;
        }

        bool isProblematic = false;
        try
        {
            AssetDatabase.StartAssetEditing();
            List<bool> results = new();
            for (int i = 0; i < subFolders.Length; i++)
            {
                string inputPath = subFolders[i];
                outputPath = $"{DefaultOutputPath}/{rootFolderName}/{i + 1}";
                AssetDatabase.CreateFolder($"{DefaultOutputPath}/{rootFolderName}", $"{i + 1}");
                bool result = SaveAnimation(inputPath, outputPath);
                results.Add(result);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            AssetDatabase.CreateFolder($"{DefaultOutputPath}/{rootFolderName}", "PreviewPrefabs");
            for (int i = 0; i < subFolders.Length; i++)
            {
                CopyPrefab4Preview($"{DefaultOutputPath}/{rootFolderName}", $"{i + 1}");
            }

            bool allCompleted = results.All(result => result) && results.Count == subFolders.Length;
            if (allCompleted)
            {
                EditorUtility.DisplayDialog("提示", "全部成功", "退出");
            }
            else
            {
                EditorUtility.DisplayDialog("提示", "未全部成功", "退出");
            }
        }
        catch (Exception e)
        {
            isProblematic = true;
            throw;
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            if (!isProblematic)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }
    }

    private void SetPathByFolderName(ref string folderName)
    {
        if (AssetDatabase.IsValidFolder($"{DefaultOutputPath}/{folderName}"))
        {
            //选择是否覆盖文件夹
            bool isOverwrite = EditorUtility.DisplayDialog("提示", $"已存在同名文件夹:{folderName} 是否覆盖该文件夹", "覆盖", "新建");
            if (isOverwrite)
            {
                //删除原有文件夹
                AssetDatabase.DeleteAsset($"{DefaultOutputPath}/{folderName}");
            }
            else
            {
                //生成新的未被占用的文件夹名称 并根据生成的名称创建新的文件夹
                int count = 0;
                string newFolderName = null;
                do
                {
                    count++;
                    newFolderName = $"{folderName} ({count})";
                } while (AssetDatabase.IsValidFolder($"{DefaultOutputPath}/{newFolderName}"));

                folderName = newFolderName;
            }
        }

        AssetDatabase.CreateFolder(DefaultOutputPath, folderName);
    }

    private bool SaveAnimation(string inputPath, string outputPath)
    {
        string usingPath = null;
        string[] guids = AssetDatabase.FindAssets("t:sprite", new[] { inputPath });
        if (guids == null || guids.Length == 0)
        {
            //EditorUtility.DisplayDialog("提示", "文件夹内没有任何有效文件", "确定");
            return false;
        }

        List<Sprite> oldSprites = new();
        List<Sprite> newSprites = new();
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            oldSprites.Add(sprite);
        }

        oldSprites = oldSprites.OrderBy(sprite => sprite.name, new NaturalStringComparer()).ToList();
        AssetDatabase.CreateFolder(outputPath, "sprites");
        usingPath = $"{outputPath}/sprites";
        for (int i = 0; i < oldSprites.Count; i++)
        {
            string oldPath = AssetDatabase.GetAssetPath(oldSprites[i]);
            string newPath = $"{usingPath}/{i + 1}.png";
            AssetDatabase.CopyAsset(oldPath, newPath);
            Sprite newSprite = AssetDatabase.LoadAssetAtPath<Sprite>(newPath);
            newSprites.Add(newSprite);
        }

        AnimationClip clip = new();
        clip.frameRate = fps;
        EditorCurveBinding spriteBinding = new();
        AnimationClipSettings setting = AnimationUtility.GetAnimationClipSettings(clip);
        setting.loopTime = isLoop;
        AnimationUtility.SetAnimationClipSettings(clip, setting);
        spriteBinding.type = typeof(SpriteRenderer);
        spriteBinding.path = "";
        spriteBinding.propertyName = "m_Sprite";
        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[newSprites.Count];
        float timePerFrame = 1f / fps;
        for (int i = 0; i < newSprites.Count; i++)
        {
            keyframes[i] = new();
            keyframes[i].time = i * timePerFrame;
            keyframes[i].value = newSprites[i];
        }

        AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keyframes);
        usingPath = $"{outputPath}/clip.anim";
        AssetDatabase.CreateAsset(clip, usingPath);
        usingPath = $"{outputPath}/controller.controller";
        var controller = AnimatorController.CreateAnimatorControllerAtPath(usingPath);
        var defaultStateMachine = controller.layers[0].stateMachine;
        var state = defaultStateMachine.AddState("default");
        state.motion = clip;
        defaultStateMachine.defaultState = state;
        GameObject obj = new();
        var renderer = obj.AddComponent<SpriteRenderer>();
        var animator = obj.AddComponent<Animator>();
        renderer.sprite = newSprites[0];
        animator.runtimeAnimatorController = controller;
        usingPath = $"{outputPath}/Prefab.prefab";
        PrefabUtility.SaveAsPrefabAsset(obj, usingPath);
        return true;
    }

    private void CopyPrefab4Preview(string rootFolderPath, string subFileName)
    {
        string sourcePath = $"{rootFolderPath}/{subFileName}/Prefab.prefab";
        string targetPath = $"{rootFolderPath}/PreviewPrefabs/{subFileName}.prefab";
        AssetDatabase.CopyAsset(sourcePath, targetPath);
    }

    private class NaturalStringComparer : IComparer<string>
    {
        public int Compare(string thisText, string thatText)
        {
            if (string.IsNullOrEmpty(thisText) && string.IsNullOrEmpty(thatText)) return 0;
            // 将字符串拆分为数字和非数字部分进行比较
            Regex regex = new Regex(@"(\d+)|(\D+)");
            List<string> thisDivideds = regex.Matches(thisText).Select(match => match.Value).ToList();
            List<string> thatDivideds = regex.Matches(thatText).Select(match => match.Value).ToList();
            int length = Mathf.Min(thisDivideds.Count, thatDivideds.Count);
            for (int i = 0; i < length; i++)
            {
                if (int.TryParse(thisDivideds[i], out int thisNum) && int.TryParse(thatDivideds[i], out int thatNum))
                {
                    if (thisNum != thatNum) return thisNum.CompareTo(thatNum);
                }
                else
                {
                    int strCompared = string.Compare(thisDivideds[i], thatDivideds[i],
                        StringComparison.OrdinalIgnoreCase);
                    if (strCompared != 0) return strCompared;
                }
            }

            return thisDivideds.Count.CompareTo(thatDivideds.Count);
        }
    }
}