using System;
using System.Collections.Generic;

[Serializable]
public class DialogueData
{
    public string id;
    public string speaker;
    public string content;
}

[Serializable]
public class DialogueDataList
{
    public List<DialogueData> dialogues;
}