using System;
using UnityEngine;

[CreateAssetMenu(menuName = "EngKids/Course")]
public sealed class EngKidsCourse : ScriptableObject
{
    [Serializable]
    public struct Letter
    {
        public string Label;
        public AudioClip Audio;
    }

    [Serializable]
    public struct Word
    {
        public string Label;
        public string Clue;
        public AudioClip Audio;
    }

    public Letter[] Letters;
    public Word[] Words;
    public AudioClip CorrectSound;
    public AudioClip RetrySound;
}
