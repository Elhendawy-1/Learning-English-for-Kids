using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public sealed class EngKidsApp : MonoBehaviour
{
    [SerializeField] EngKidsCourse course;
    [SerializeField] EngKidsScreen home;
    [SerializeField] EngKidsScreen lessons;
    [SerializeField] EngKidsScreen alphabet;
    [SerializeField] Button previousLetterButton;
    [SerializeField] Text alphabetPlayedProgress;
    [SerializeField] EngKidsScreen forest;
    [SerializeField] Button previousWordButton;
    [SerializeField] EngKidsScreen matching;
    [SerializeField] Button previousMatchButton;
    [SerializeField] EngKidsScreen spelling;
    [SerializeField] Button undoSpellingButton;
    [SerializeField] Button nextSpellingButton;
    [SerializeField] Button spellingHintButton;
    [SerializeField] Text spellingRoundLabel;
    [SerializeField] EngKidsScreen cauldron;
    [SerializeField] Button previousCauldronButton;
    [SerializeField] Button nextCauldronButton;
    [SerializeField] Text cauldronRoundLabel;
    [SerializeField] EngKidsScreen dashboard;

    AudioSource audioSource;
    int letterIndex;
    int wordIndex;
    int matchingIndex;
    int solvedMatchCount;
    int score;
    int spelledCount;
    int spellTarget;
    int cauldronTarget;
    int spellingRound;
    int cauldronRound;
    int cauldronSolved;

    int SpellingRounds => Mathf.Min(3, course.Words.Length);
    int CauldronRounds => Mathf.Min(5, course.Words.Length);
    bool lessonComplete;

    public EngKidsScreen[] Screens => new[] { home, lessons, alphabet, forest, matching, spelling, cauldron, dashboard };

    void Start()
    {
        Application.targetFrameRate = 60;
        audioSource = GetComponent<AudioSource>();
        score = PlayerPrefs.GetInt("coins");
        if (!course || course.Letters.Length == 0 || course.Words.Length == 0)
            throw new InvalidOperationException("Assign an EngKids course with letters and words.");
        ShowHome();
    }

    void Show(EngKidsScreen screen)
    {
        lessonComplete = false;
        foreach (var item in Screens) item.gameObject.SetActive(item == screen);
    }

    public void ShowHome() => Show(home);

    public void ShowLessons()
    {
        Show(lessons);
        lessons.Message.text = "";
        Action[] open = { ShowAlphabet, ShowForest, ShowMatching, ShowSpelling, ShowCauldron };
        for (int i = 0; i < open.Length; i++)
        {
            int index = i;
            bool unlocked = i == 0 || PlayerPrefs.GetInt("lesson" + i) == 1;
            var button = lessons.Choices[i];
            var marker = button.transform.Find("Locked");
            if (marker) marker.gameObject.SetActive(!unlocked);
            Bind(button, () =>
            {
                if (unlocked) open[index]();
                else lessons.Message.text = "Finish the previous lesson first!";
            });
        }
    }

    public void ShowAlphabet()
    {
        letterIndex = 0;
        Show(alphabet);
        RefreshAlphabet();
    }

    void RefreshAlphabet()
    {
        alphabet.Message.text = "Tap HEAR LETTER to listen.";
        alphabet.Card.text = course.Letters[letterIndex].Label;
        previousLetterButton.interactable = letterIndex > 0;
        alphabet.Progress.text = $"{letterIndex + 1} / {course.Letters.Length}";
        ShowPlayedLetterCount(HeardLetterCount());
    }

    public void HearLetter()
    {
        var letter = course.Letters[letterIndex];
        if (!letter.Audio || letter.Audio.samples == 0)
        {
            alphabet.Message.text = $"Audio for {letter.Label} is unavailable.";
            return;
        }

        Play(letter.Audio);
        if (!audioSource.isPlaying) return;
        PlayerPrefs.SetInt(HeardKey(letterIndex), 1);
        PlayerPrefs.Save();
        ShowPlayedLetterCount(HeardLetterCount());
        alphabet.Message.text = $"This is {letter.Label}.";
    }

    void ShowPlayedLetterCount(int count) =>
        alphabetPlayedProgress.text = $"Played: {count} / {course.Letters.Length}";

    public void PreviousLetter()
    {
        if (letterIndex == 0) return;
        letterIndex--;
        RefreshAlphabet();
    }

    public void NextLetter()
    {
        if (letterIndex + 1 < course.Letters.Length)
        {
            letterIndex++;
            RefreshAlphabet();
            return;
        }

        Unlock(1);
    }

    string HeardKey(int index) => "heardLetter:" + course.Letters[index].Label;

    bool HasHeard(int index) => PlayerPrefs.GetInt(HeardKey(index)) == 1;

    int HeardLetterCount()
    {
        int count = 0;
        for (int i = 0; i < course.Letters.Length; i++)
            if (HasHeard(i)) count++;
        return count;
    }

    public void ShowForest()
    {
        wordIndex = 0;
        Show(forest);
        RefreshForest();
    }

    void RefreshForest()
    {
        previousWordButton.interactable = wordIndex > 0;
        var word = course.Words[wordIndex];
        forest.Message.text = "Tap HEAR WORD to listen";
        forest.Card.text = word.Label.ToUpperInvariant();
        forest.Clue.text = word.Clue;
        forest.Progress.text = $"{wordIndex + 1} / {course.Words.Length}";
    }

    public void HearWord()
    {
        var word = course.Words[wordIndex];
        if (!word.Audio || word.Audio.samples == 0)
        {
            forest.Message.text = $"Audio for {word.Label} is unavailable.";
            return;
        }

        Play(word.Audio);
        if (!audioSource.isPlaying) return;
        PlayerPrefs.SetInt(HeardWordKey(wordIndex), 1);
        PlayerPrefs.Save();
        forest.Message.text = $"Great! {word.Label}.";
    }

    public void PreviousWord()
    {
        if (wordIndex == 0) return;
        wordIndex--;
        RefreshForest();
    }

    public void NextWord()
    {
        if (wordIndex + 1 == course.Words.Length) Unlock(2);
        else { wordIndex++; RefreshForest(); }
    }

    string HeardWordKey(int index) => "heardWord:" + course.Words[index].Label;

    int HeardWordCount()
    {
        int count = 0;
        for (int i = 0; i < course.Words.Length; i++)
            if (PlayerPrefs.GetInt(HeardWordKey(i)) == 1) count++;
        return count;
    }

    public void ShowMatching()
    {
        Show(matching);
        previousMatchButton.interactable = matchingIndex > 0;
        matching.Message.text = "Which word matches this clue?";
        matching.Clue.text = course.Words[matchingIndex].Clue;
        SetWordChoices(matching, matchingIndex, 3, 7, MatchAnswer);
    }

    public void PreviousMatch()
    {
        if (matchingIndex == 0) return;
        matchingIndex--;
        ShowMatching();
    }

    void MatchAnswer(int answer)
    {
        if (answer != matchingIndex)
        {
            Retry(matching, "Try again!");
            return;
        }

        if (matchingIndex == solvedMatchCount)
        {
            AwardCoins();
            solvedMatchCount++;
        }

        if (++matchingIndex == course.Words.Length)
        {
            matchingIndex = solvedMatchCount = 0;
            Unlock(3);
        }
        else ShowMatching();
    }

    public void ShowSpelling()
    {
        Show(spelling);
        spellingRound = 0;
        LoadSpellingRound();
    }

    void LoadSpellingRound()
    {
        lessonComplete = false;
        nextSpellingButton.interactable = false;
        spellingHintButton.interactable = true;
        spellingRoundLabel.text = $"{spellingRound + 1} / {SpellingRounds}";
        spellTarget = (wordIndex + 2 + spellingRound) % course.Words.Length;
        var word = course.Words[spellTarget];
        spelledCount = 0;
        spelling.Message.text = "Tap the letters in order";
        spelling.Clue.text = word.Clue;
        UpdateSpelling();
        var letters = new List<char>(word.Label.ToUpperInvariant().ToCharArray()) { 'X', 'A' };
        Shuffle(letters);

        int count = Mathf.Min(letters.Count, spelling.Choices.Length);
        for (int i = 0; i < spelling.Choices.Length; i++)
        {
            var key = spelling.Choices[i];
            key.gameObject.SetActive(i < count);
            if (i >= count) continue;
            char letter = letters[i];
            key.GetComponentInChildren<Text>().text = letter.ToString();
            Bind(key, () => Spell(letter));
        }
    }

    public void ShowSpellingHint()
    {
        if (lessonComplete) return;
        var word = course.Words[spellTarget];
        char letter = char.ToUpperInvariant(word.Label[spelledCount]);
        spelling.Message.text = $"Hint: letter {spelledCount + 1} is {letter}.";
        Play(word.Audio);
    }

    public void UndoSpellingLetter()
    {
        if (lessonComplete || spelledCount == 0) return;
        spelledCount--;
        spelling.Message.text = "Tap the letters in order";
        UpdateSpelling();
    }

    void UpdateSpelling()
    {
        undoSpellingButton.interactable = !lessonComplete && spelledCount > 0;
        string word = course.Words[spellTarget].Label.ToUpperInvariant();
        var slots = new string[word.Length];
        for (int i = 0; i < slots.Length; i++) slots[i] = i < spelledCount ? word[i].ToString() : "_";
        spelling.Progress.text = string.Join(" ", slots);
    }

    void Spell(char letter)
    {
        if (lessonComplete) return;
        string word = course.Words[spellTarget].Label;
        if (char.ToUpperInvariant(word[spelledCount]) != letter)
        {
            Retry(spelling, "Try the next letter");
            return;
        }

        spelledCount++;
        UpdateSpelling();
        if (spelledCount == word.Length)
        {
            lessonComplete = true;
            undoSpellingButton.interactable = false;
            spellingHintButton.interactable = false;
            nextSpellingButton.interactable = true;
            AwardCoins();
            if (spellingRound + 1 == SpellingRounds) PlayerPrefs.SetInt("lesson4", 1);
            spelling.Message.text = "Excellent spelling! +10 coins";
        }
        else Play(course.CorrectSound);
    }

    public void NextSpellingRound()
    {
        if (!lessonComplete) return;
        if (spellingRound + 1 == SpellingRounds) ShowLessons();
        else
        {
            spellingRound++;
            LoadSpellingRound();
        }
    }

    public void ShowCauldron()
    {
        Show(cauldron);
        cauldronRound = cauldronSolved = 0;
        LoadCauldronRound();
    }

    void LoadCauldronRound()
    {
        cauldronTarget = (wordIndex + 5 + cauldronRound) % course.Words.Length;
        cauldronRoundLabel.text = $"{cauldronRound + 1} / {CauldronRounds}";
        bool solved = cauldronRound < cauldronSolved;
        previousCauldronButton.interactable = cauldronRound > 0;
        nextCauldronButton.interactable = solved;
        cauldron.Message.text = solved ? "Already solved. Tap NEXT to continue." : "Listen to Boo, then choose the ingredient.";
        if (!solved) RepeatCauldronAudio();
        SetWordChoices(cauldron, cauldronTarget, -1, 3, CauldronAnswer);
    }

    public void RepeatCauldronAudio()
    {
        Play(course.Words[cauldronTarget].Audio);
    }

    public void PreviousCauldronRound()
    {
        if (cauldronRound == 0) return;
        cauldronRound--;
        LoadCauldronRound();
    }

    public void NextCauldronRound()
    {
        if (cauldronRound >= cauldronSolved) return;
        if (cauldronRound + 1 == CauldronRounds) ShowLessons();
        else
        {
            cauldronRound++;
            LoadCauldronRound();
        }
    }

    void CauldronAnswer(int answer)
    {
        if (cauldronRound < cauldronSolved) return;
        if (answer != cauldronTarget)
        {
            Retry(cauldron, "That ingredient is not correct.");
            return;
        }

        cauldronSolved++;
        AwardCoins();
        nextCauldronButton.interactable = true;
        if (cauldronSolved == CauldronRounds) PlayerPrefs.SetInt("lesson5", 1);
        cauldron.Message.text = "Correct ingredient! +10 coins";
    }

    void SetWordChoices(EngKidsScreen screen, int target, int firstOffset, int secondOffset, Action<int> submit)
    {
        int count = course.Words.Length;
        var options = new List<int> { target };
        foreach (int offset in new[] { firstOffset, secondOffset })
        {
            int candidate = (target + offset + count) % count;
            if (!options.Contains(candidate)) options.Add(candidate);
        }

        for (int i = 0; i < count && options.Count < screen.Choices.Length; i++)
            if (!options.Contains(i)) options.Add(i);
        Shuffle(options);

        for (int i = 0; i < screen.Choices.Length; i++)
        {
            var choice = screen.Choices[i];
            choice.gameObject.SetActive(i < options.Count);
            if (i >= options.Count) continue;
            int answer = options[i];
            choice.GetComponentInChildren<Text>().text = course.Words[answer].Label.ToUpperInvariant();
            Bind(choice, () => submit(answer));
        }
    }

    public void ShowDashboard()
    {
        Show(dashboard);
        dashboard.Statistics[0].text = $"Letters learned: {HeardLetterCount()} / {course.Letters.Length}";
        dashboard.Statistics[1].text = $"Words learned: {HeardWordCount()} / {course.Words.Length}";
        dashboard.Statistics[2].text = $"Coins: {score}";
    }

    public void ResetProgress()
    {
        ClearProgress();
        ShowDashboard();
    }

    public void ResetFromLessonMenu()
    {
        ClearProgress();
        ShowLessons();
    }

    void ClearProgress()
    {
        audioSource.Stop();
        for (int i = 1; i <= 5; i++) PlayerPrefs.DeleteKey("lesson" + i);
        for (int i = 0; i < course.Letters.Length; i++) PlayerPrefs.DeleteKey(HeardKey(i));
        PlayerPrefs.DeleteKey("lettersLearned");
        for (int i = 0; i < course.Words.Length; i++) PlayerPrefs.DeleteKey(HeardWordKey(i));
        PlayerPrefs.DeleteKey("wordsLearned");
        PlayerPrefs.DeleteKey("coins");
        PlayerPrefs.Save();
        letterIndex = wordIndex = matchingIndex = solvedMatchCount = score = 0;
    }

    void AwardCoins()
    {
        score += 10;
        PlayerPrefs.SetInt("coins", score);
        Play(course.CorrectSound);
    }

    void Unlock(int lesson)
    {
        PlayerPrefs.SetInt("lesson" + lesson, 1);
        ShowLessons();
    }

    void Retry(EngKidsScreen screen, string message)
    {
        screen.Message.text = message;
        Play(course.RetrySound);
    }

    void Play(AudioClip clip)
    {
        if (!clip) return;
        audioSource.clip = clip;
        audioSource.Play();
    }

    static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    static void Shuffle<T>(IList<T> values)
    {
        for (int i = values.Count - 1; i > 0; i--)
        {
            int other = UnityEngine.Random.Range(0, i + 1);
            (values[i], values[other]) = (values[other], values[i]);
        }
    }
}
