using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

[CustomEditor(typeof(BasePanel), true)]
[CanEditMultipleObjects]
public class AutoElementBinder : Editor
{
    private const string FixedFilesPath = "Assets/Scripts/UI/General";

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("点击抓取组件  生成绑定代码", GUILayout.Height(30)))
        {
            string result = GenerateCodeText();
            if (!string.IsNullOrEmpty(result))
            {
                EditorUtility.DisplayDialog("发生错误！", result, "OK");
            }
        }
    }

    private string GenerateCodeText()
    {
        BasePanel panel = (BasePanel)target;
        string typeName = panel.GetType().Name;
        List<BindNode> nodes = panel.GetComponentsInChildren<BindNode>().ToList();
        StringBuilder content = new();

        //判断是否有同名节点
        List<string> nodeNames = nodes.Select(node => GetFieldName(node.name)).ToList();
        HashSet<string> detected = new();
        foreach (string nodeName in nodeNames)
        {
            if (!detected.Add(nodeName))
            {
                return $"无法执行：存在直接或间接的同名节点({nodeName})";
            }
        }

        //写入文件内容
        content.AppendLine($"using System;");
        content.AppendLine($"using System.Collections.Generic;");
        content.AppendLine($"using UnityEngine;");
        content.AppendLine($"using UnityEngine.UI;");
        content.AppendLine($"public partial class {target.GetType().Name}");
        content.AppendLine("{");
        foreach (BindNode node in nodes)
        {
            string nodeName = node.name;
            string filedType = GetComponentType(nodeName);
            string fieldName = GetFieldName(nodeName);
            content.AppendLine($"   private {filedType} {fieldName};");
        }

        content.AppendLine($"   private void Awake()");
        content.AppendLine("   {");
        content.AppendLine(
            $"        _ = this.GetComponent<{typeName}>() ?? this.gameObject.AddComponent<{typeName}>();");
        content.AppendLine("        _AutoBindComponents();");
        content.AppendLine("        NewAwake();");
        content.AppendLine("   }");
        content.AppendLine($"   private void _AutoBindComponents()");
        content.AppendLine("   {");
        foreach (BindNode node in nodes)
        {
            string nodeName = node.name;
            string fieldName = GetFieldName(nodeName);
            string nodePath = GetNodePath(panel.Root, node.transform);
            string filedType = GetComponentType(nodeName);
            content.AppendLine(
                $"       {fieldName} = this.transform.Find(\"{nodePath}\").GetComponent<{filedType}>();");
        }

        content.AppendLine("   }");
        content.AppendLine("}");
        try
        {
            #error ProblemMaybe
            File.WriteAllText($"{FixedFilesPath}/Fixed{typeName}.cs", $"{content}");
        }
        catch (Exception ex)
        {
            StringBuilder logError = new();
            logError.AppendLine($"无法执行：文件内部错误");
            logError.AppendLine($"{ex.GetType().Name}");
            logError.AppendLine($"{ex.Message}");
            return $"{logError}";
        }

        return null;
    }

    private string GetComponentType(string nodeName)
    {
        return nodeName switch
        {
            _ when nodeName.Contains("Btn") => "Button",
            _ when nodeName.Contains("Button") => "Button",
            _ when nodeName.Contains("Txt") => "TextMeshProUGUI",
            _ when nodeName.Contains("Text") => "TextMeshProUGUI",
            _ when nodeName.Contains("Img") => "Image",
            _ when nodeName.Contains("Image") => "Image",
            _ when nodeName.Contains("Sli") => "Slider",
            _ when nodeName.Contains("Sld") => "Slider",
            _ when nodeName.Contains("Slider") => "Slider",
            _ when nodeName.Contains("Tog") => "Toggle",
            _ when nodeName.Contains("Tgl") => "Toggle",
            _ when nodeName.Contains("Toggle") => "Toggle",
            _ when nodeName.Contains("Ipt") => "InputField",
            _ when nodeName.Contains("Input") => "InputField",
            _ when nodeName.Contains("InputField") => "InputField",
            _ when nodeName.Contains("Drop") => "Dropdown",
            _ when nodeName.Contains("Dropdown") => "Dropdown",
            _ when nodeName.Contains("ScrollView") => "ScrollRect",
            _ => "RectTransform",
        };
    }

    private string GetFieldName(string nodeName)
    {
        if (string.IsNullOrEmpty(nodeName)) return null;
        char i = nodeName[0];
        if (char.IsUpper(i))
        {
            nodeName = $"_{char.ToLower(i)}{nodeName.Substring(1)}";
        }

        List<char> chars = nodeName.ToCharArray().ToList();
        chars.RemoveAll(c => c == ' ' || c == '(' || c == ')');
        nodeName = new string(chars.ToArray());
        return nodeName;
    }

    private string GetNodePath(Transform root, Transform node)
    {
        StringBuilder path = new();
        path.Append(node.name);
        Transform ptr = node;
        while (ptr.parent != null && ptr.parent != root)
        {
            ptr = ptr.parent;
            path.Insert(0, $"{ptr.name}/");
        }

        path.Insert(0, $"Root/");
        return $"{path}";
    }
}