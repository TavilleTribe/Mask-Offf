using UnityEngine;
using System.Collections.Generic;

public class DialogueLoader : MonoBehaviour
{
    public DialogueDataList dialogueList;

    void Awake()
    {
        LoadDialogue("dialogs");
    }

    void LoadDialogue(string fileName)
    {
        TextAsset jsonText = Resources.Load<TextAsset>(fileName);

        if (jsonText == null)
        {
            Debug.LogError("找不到 JSON 文件: " + fileName);
            return;
        }

        dialogueList = JsonUtility.FromJson<DialogueDataList>(jsonText.text);

        Debug.Log("读取到对话数量: " + dialogueList.dialogues.Count);
    }
}