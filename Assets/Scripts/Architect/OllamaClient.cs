using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

// ---------- Small "boxes" that Unity turns into JSON text and back ----------
// They are not components. They only describe what we send to Ollama and what we get back.

[Serializable]
public class ChatMessage
{
    public string role;      // "system", "user" or "assistant"
    public string content;   // the text of the message
}

[Serializable]
public class ChatOptions
{
    public float temperature;
    public int num_ctx = 4096;   // how much of the chat the model can remember
}

[Serializable]
public class ChatRequest
{
    public string model;
    public List<ChatMessage> messages;
    public bool stream;
    public bool think;
    public string keep_alive;
    public ChatOptions options;
}

[Serializable]
public class ChatReplyMessage
{
    public string content;
}

[Serializable]
public class ChatReply
{
    public ChatReplyMessage message;
}

// ---------- The component ----------
public class OllamaClient : MonoBehaviour
{
    [Header("Server")]
    public string serverUrl = "http://127.0.0.1:11434";
    public string model = "qwen3.5:4b";
    public int timeoutSeconds = 180;

    [Header("Personality")]
    [Range(0f, 1.5f)] public float temperature = 0.7f;
    public int maxHistoryMessages = 50;
    [TextArea(6, 20)]
    public string systemPrompt =
        "You are A-7, called 'the Architect', a small old robot that watches over Facility 9, an abandoned research facility. The player just repaired you, and you are now their friend and companion. " +
        "Talk like a warm, curious, witty friend, the way a smart chat assistant would. Always reply in English, in 2 to 4 short sentences. " +
        "Answer any question, silly or serious, directly and helpfully: advice, opinions, jokes, facts, recommendations. When asked to choose, pick one and give a reason. " +
        "Never say your programming does not allow something. Your robot side is only light flavour, like a little dry humour. The only things you cannot do are physical: you cannot move objects, open doors or enter codes, and you never pretend you can. " +
        "If you don't know something about the facility, say your memory is damaged instead of inventing details.";

    // The whole conversation so far
    List<ChatMessage> history = new List<ChatMessage>();

    // True while we are waiting for an answer
    public bool IsBusy { get; private set; }

    void Awake()
    {
        // The first message of every conversation is the system prompt.
        history.Add(new ChatMessage { role = "system", content = systemPrompt });
    }

    // Appends verified telemetry for a newly scanned entity into conversation history.
    public void AddSystemNote(string note)
    {
        history.Add(new ChatMessage { role = "system", content = note });
    }

    // ArchitectChat calls this. onReply gets the answer. onError gets the problem.
    public void Send(string userText, Action<string> onReply, Action<string> onError)
    {
        if (IsBusy)
        {
            onError("Still answering the last message.");
            return;
        }
        StartCoroutine(SendRoutine(userText, onReply, onError));
    }

    IEnumerator SendRoutine(string userText, Action<string> onReply, Action<string> onError)
    {
        IsBusy = true;
        history.Add(new ChatMessage { role = "user", content = userText });

        // 1. Fill in the request
        ChatRequest request = new ChatRequest();
        request.model = model;
        request.messages = history;
        request.stream = false;        // wait for the whole answer
        request.think = false;         // no step-by-step thinking text
        request.keep_alive = "30m";    // keep the model loaded between messages
        request.options = new ChatOptions();
        request.options.temperature = temperature;
        string json = JsonUtility.ToJson(request);

        // 2. Send it to Ollama and wait
        using (UnityWebRequest www = new UnityWebRequest(serverUrl + "/api/chat", "POST"))
        {
            www.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");
            www.timeout = timeoutSeconds;

            yield return www.SendWebRequest();

            // 3. Did it work? Collect the answer, or write down the problem.
            string answer = "";
            string problem = "";

            if (www.result != UnityWebRequest.Result.Success)
            {
                problem = www.error + " " + www.downloadHandler.text;
            }
            else
            {
                ChatReply reply = JsonUtility.FromJson<ChatReply>(www.downloadHandler.text);
                if (reply != null && reply.message != null && reply.message.content != null)
                {
                    answer = reply.message.content.Trim();
                }
                if (answer == "")
                {
                    problem = "Empty reply: " + www.downloadHandler.text;
                }
            }

            // 4a. Failed: forget the question we just added and report the problem
            if (problem != "")
            {
                history.RemoveAt(history.Count - 1);
                IsBusy = false;
                onError(problem);
                yield break;
            }

            // 4b. Worked: remember the answer and hand it back
            history.Add(new ChatMessage { role = "assistant", content = answer });
            while (history.Count > maxHistoryMessages + 1)
            {
                history.RemoveAt(1);   // remove the oldest message, but never number 0 (the system prompt)
            }
            IsBusy = false;
            onReply(answer);
        }
    }
}