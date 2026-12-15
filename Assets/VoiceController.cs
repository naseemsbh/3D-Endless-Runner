using UnityEngine;
using System.Speech.Recognition;  // Add this using statement

public class VoiceController : MonoBehaviour
{
    SpeechRecognitionEngine recognizer;
    public PlayerMovement player;  // Link to your player script

    void Start()
    {
        recognizer = new SpeechRecognitionEngine();

        Choices commands = new Choices(new string[] { "left", "right", "jump", "slide" });
        GrammarBuilder gb = new GrammarBuilder(commands);
        Grammar grammar = new Grammar(gb);
        recognizer.LoadGrammar(grammar);

        recognizer.SpeechRecognized += OnSpeechRecognized;
        recognizer.SetInputToDefaultAudioDevice();
        recognizer.RecognizeAsync(RecognizeMode.Multiple);
    }

    void OnSpeechRecognized(object sender, SpeechRecognizedEventArgs e)
    {
        Debug.Log("Voice: " + e.Result.Text);
        switch (e.Result.Text)
        {
            case "left": player.MoveLeft(); break;
            case "right": player.MoveRight(); break;
            case "jump": player.Jump(); break;
            case "slide": player.Slide(); break;
        }
    }

    void OnApplicationQuit()
    {
        recognizer.RecognizeAsyncStop();
    }
}

