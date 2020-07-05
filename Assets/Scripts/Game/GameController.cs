using com.lvinagre.utils;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Advertisements;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace com.lvinagre.biblemen
{
    /// <summary>
    /// Game controller.
    /// Controls all game logic.
    /// </summary>
    public class GameController : MonoBehaviour, IUnityAdsListener
    {
        /// <summary>
        /// The gameId identifier from Unity Advertisements.
        /// </summary>
        string gameId = "2941345";

        /// <summary>
        /// The placement identifier from Unity Advertisements.
        /// </summary>
        string placementId = "rewardedVideo";

        /// <summary>
        /// The loading delay for loading levels.
        /// </summary>
        public int loadingDelay = 5;

        /// <summary>
        /// The default mana amount when starting new game.
        /// </summary>
        int defaultManaAmount = 5;

        /// <summary>
        /// The player's mana.
        /// </summary>
        Mana mana;

        /// <summary>
        /// The bible object.
        /// </summary>
        public Bible bible;

        /// <summary>
        /// The Bible book object.
        /// </summary>
        Book book;

        /// <summary>
        /// The book chapter object.
        /// </summary>
        Chapter chapter;
        int randomChapter;

        /// <summary>
        /// The chapter verse object.
        /// </summary>
        string verse;
        int randomVerse;

        /// <summary>
        /// The guessing word.
        /// </summary>
        string guessingWord;

        /// <summary>
        /// Event to control the game flow.
        /// </summary>
        UnityEvent OnConfigEnded, OnCheckingEnded, OnGameEnded;

        /// <summary>
        /// Game Canvas Text reference.
        /// </summary>
        Text guessWordText, verseText, verseLocationText;

        /// <summary>
        /// The Game Controller's audio source.
        /// </summary>
        AudioSource bgAudioSource, fgAudioSource;

        [SerializeField]
        AudioClip startBg, gameBg, guessCorrect, guessWrong, endRemembered, manaAds;

        /// <summary>
        /// The ads canvas.
        /// </summary>
        AdsCanvasController adsCanvas;

        /// <summary>
        /// The end canvas.
        /// </summary>
        EndCanvasController endCanvas;

        /// <summary>
        /// The error canvas.
        /// </summary>
        ErrorCanvasController errorCanvas;

        /// <summary>
        /// The keyboard canvas.
        /// </summary>
        KeyboardCanvasController keyboardCanvas;

        /// <summary>
        /// The loading canvas.
        /// </summary>
        LoadingCanvasController loadingCanvas;

        /// <summary>
        /// The mana canvas.
        /// </summary>
        ManaCanvasController manaCanvas;

        void Awake()
        {
            Advertisement.AddListener(this);
            Advertisement.Initialize(gameId, false);
        }

        /// <summary>
        /// Set up level load manager when game starts
        /// </summary>
        void Start()
        {
            SceneManager.sceneLoaded += OnLevelLoaded;
        }

        /// <summary>
        /// Handle each level setup.
        /// Used on SceneManager.sceneLoaded
        /// </summary>
        /// <param name="scene">The Scene.</param>
        /// <param name="mode">The Scene load mode.</param>
        void OnLevelLoaded(Scene scene, LoadSceneMode mode)
        {
            loadingCanvas = GameObject.Find("LoadingCanvas").GetComponent<LoadingCanvasController>();
            errorCanvas = GameObject.Find("ErrorCanvas").GetComponent<ErrorCanvasController>();

            if (scene.name == "Start")
                ConfigStartLevel();

            if (scene.name == "Game")
                ConfigGameLevel();
        }

        /// <summary>
        /// Configs the "Start" level.
        /// </summary>
        void ConfigStartLevel()
        {
            bgAudioSource = transform.Find("bgSound").GetComponent<AudioSource>();
            bgAudioSource.clip = startBg;
            bgAudioSource.Play();
            Destroy(GetComponent<BootstrapController>());
        }

        /// <summary>
        /// Configs the "Game" level and start the game (first game state).
        /// </summary>
        void ConfigGameLevel()
        {
            // Sound
            bgAudioSource.clip = gameBg;
            bgAudioSource.Play();
            fgAudioSource = transform.Find("fgSound").GetComponent<AudioSource>();


            // Reset guessing word
            guessingWord = "";

            // Get Canvas' references
            adsCanvas = GameObject.Find("AdsCanvas").GetComponent<AdsCanvasController>();
            endCanvas = GameObject.Find("EndCanvas").GetComponent<EndCanvasController>();
            keyboardCanvas = GameObject.Find("KeyboardCanvas").GetComponent<KeyboardCanvasController>();
            manaCanvas = GameObject.Find("ManaCanvas").GetComponent<ManaCanvasController>();

            // Get Object references
            Transform gameCanvasTree = GameObject.Find("GameCanvas").transform.Find("GameCanvasTree");
            guessWordText = gameCanvasTree.transform.Find("GuessWord").GetComponent<Text>();
            verseText = gameCanvasTree.transform.Find("Verse").GetComponent<Text>();
            verseLocationText = gameCanvasTree.transform.Find("VerseLocation").GetComponent<Text>();

            SetGameEvents();
            LoadPlayerMana();
        }

        /// <summary>
        /// Sets the game events.
        /// </summary>
        void SetGameEvents()
        {
            OnConfigEnded = new UnityEvent();
            OnCheckingEnded = new UnityEvent();
            OnGameEnded = new UnityEvent();

            OnConfigEnded.AddListener(GameStart);
            OnCheckingEnded.AddListener(GameCheckEnd);
            OnGameEnded.AddListener(GameEnd);
        }

        /// <summary>
        /// Game state: Game Start
        /// </summary>
        void GameStart()
        {
            GetRandomBibleVerse();
            SetGuessingWord();

            if (mana.Amount > 0)
            {
                keyboardCanvas.EnableLetters();
            }
            else
            {
                bgAudioSource.Pause();
                fgAudioSource.PlayOneShot(manaAds);
                adsCanvas.DisplayAds(true, () =>
                {
                    Advertisement.Show(placementId);
                });
            }
        }

        /// <summary>
        /// Game state: Guess word
        /// used by letters buttons (GuessController)
        /// </summary>
        public void GameGuessWord(char[] guessingLetters)
        {
            keyboardCanvas.DisableLetters();
            if (mana.Amount > 0)
            {
                mana.Amount--;
                SavePlayerMana(() =>
                {
                    CheckWord(guessingLetters);
                });
            }
            else
            {
                adsCanvas.DisplayAds(true, () =>
                {
                    Advertisement.Show(placementId);
                });
            }
        }

        /// <summary>
        /// Game state: Checking word
        /// </summary>
        void CheckWord(char[] letters)
        {
            bool foundLetter = false;
            foreach (char letter in letters)
            {
                for (int i = 0; i < guessingWord.Length; i++)
                {
                    if (guessingWord[i].ToString().ToLower() == letter.ToString().ToLower())
                    {
                        foundLetter = true;
                        fgAudioSource.PlayOneShot(guessCorrect);
                        StringBuilder tmpWord = new StringBuilder(guessWordText.text);
                        tmpWord[i] = guessingWord[i];
                        verseText.text = Regex.Replace(verse, "\\b" + guessingWord + "\\b", tmpWord.ToString());
                        guessWordText.text = tmpWord.ToString();
                    }
                }
            }

            if (foundLetter == true)
            {
                mana.Amount++;
                SavePlayerMana(() =>
                {
                    OnCheckingEnded.Invoke();
                });
            }
            else
            {
                fgAudioSource.PlayOneShot(guessWrong);
                manaCanvas.AnimateArrowDown();
                OnCheckingEnded.Invoke();
            }
        }

        /// <summary>
        /// Game state: Checking if End
        /// </summary>
        void GameCheckEnd()
        {
            if (guessWordText.text != guessingWord)
            {
                if (mana.Amount > 0)
                {
                    keyboardCanvas.EnableLetters();
                }
                else
                {
                    bgAudioSource.Pause();
                    fgAudioSource.PlayOneShot(manaAds);
                    adsCanvas.DisplayAds(true, () =>
                    {
                        Advertisement.Show(placementId);
                    });
                }
            }
            else
            {
                OnGameEnded.Invoke();
            }
        }

        /// <summary>
        /// Game state: Game ended
        /// </summary>
        void GameEnd()
        {
            // Reset guessing word.
            mana.Amount += defaultManaAmount;
            keyboardCanvas.ShowKeyboard(false);
            SavePlayerMana(() =>
            {
                manaCanvas.SetError(false);
                manaCanvas.AnimateArrowUp();
                endCanvas.SetEndCanvas(verse, book.Name + " " + (randomChapter + 1) + "." + (randomVerse + 1));
                bgAudioSource.Stop();
                fgAudioSource.PlayOneShot(endRemembered);
                endCanvas.DisplayCanvas(true);
            });
        }

        /// <summary>
        /// Gets a random bible verse.
        /// </summary>
        /// <returns>The random bible verse.</returns>
        public void GetRandomBibleVerse()
        {
            book = bible.GetBook(Random.Range(0, bible.Books.Count));
            randomChapter = Random.Range(0, book.Chapters.Count);
            chapter = book.GetChapter(randomChapter);
            randomVerse = Random.Range(0, chapter.Verses.Count);
            verse = chapter.GetVerse(randomVerse);
        }

        public string ShowRandomBibleVerse()
        {
            GetRandomBibleVerse();
            return verse + "\n\n" + book.Name + " " + (randomChapter + 1) + "." + (randomVerse + 1);
        }

        /// <summary>
        /// Load saved Mana or start a new counting (first time playing).
        /// </summary>
        void LoadPlayerMana()
        {
            StartCoroutine(
                FS.LoadJsonFile2Obj<Mana>(
                    Application.persistentDataPath + "/" + i18n.GetString("key_manaFileName"),
                    fsLoadResult =>
                    {
                        mana = fsLoadResult;
                        if (mana.RefreshDate < System.Int32.Parse(System.DateTime.Today.ToString("yyyyMMdd")))
                        {
                            mana.Amount += defaultManaAmount;
                            mana.RefreshDate = System.Int32.Parse(System.DateTime.Today.ToString("yyyyMMdd"));
                            SavePlayerMana(() =>
                            {
                                manaCanvas.SetError(false);
                                OnConfigEnded.Invoke();
                            });
                        }
                        else
                        {
                            manaCanvas.SetManaAmount(mana.Amount.ToString());
                            manaCanvas.SetError(false);
                            OnConfigEnded.Invoke();
                        }
                    },
                    fsLoadError =>
                    {
                        if (Regex.IsMatch(fsLoadError.ToLower(), ".*not found.*"))
                        {
                            mana = new Mana
                            {
                                Amount = defaultManaAmount,
                                RefreshDate = System.Int32.Parse(System.DateTime.Today.ToString("yyyyMMdd"))
                            };
                            SavePlayerMana(() =>
                            {
                                manaCanvas.SetError(false);
                                OnConfigEnded.Invoke();
                            });
                        }
                        else
                        {
                            manaCanvas.SetError(true);
                            errorCanvas.SetError(
                                i18n.GetString("key_error_manaLoading"),
                                () =>
                                {
                                    errorCanvas.DisplayError(false);
                                    loadingCanvas.ShowLoadingCanvas(true, ShowRandomBibleVerse());
                                    StartCoroutine(LevelLoader.LoadLevel("Start", loadingDelay));
                                }
                            );
                            errorCanvas.DisplayError(true);
                        }
                    }
                )
            );
        }

        /// <summary>
        /// Gets a word from the verse to be used in-game.
        /// </summary>
        void SetGuessingWord()
        {
            string[] words = Regex.Replace(verse, "[^\\w\\s-]", "").Split(' ');
            while (guessingWord.Length < 4)
            {
                guessingWord = words[Random.Range(0, words.Length)];
            }
            guessWordText.text = Regex.Replace(guessingWord, "[^-]", "_");
            verseText.text = Regex.Replace(verse, "\\b" + guessingWord + "\\b", guessWordText.text);
            verseLocationText.text = book.Name;
        }

        /// <summary>
        /// Saves the player mana.
        /// </summary>
        void SavePlayerMana(System.Action saved)
        {
            StartCoroutine(
                FS.SaveObj2JsonFile<Mana>(
                    mana,
                    Application.persistentDataPath + "/" + i18n.GetString("key_manaFileName"),
                    fsSaveResult =>
                    {
                        manaCanvas.SetManaAmount(mana.Amount.ToString());
                        manaCanvas.SetError(false);
                        saved();
                    },
                    fsSaveError =>
                    {
                        manaCanvas.SetManaAmount(mana.Amount.ToString());
                        manaCanvas.SetError(true);
                        SavePlayerMana(saved);
                    }
                )
            );
        }

        // 	IUnityAdsListener stub
        public void OnUnityAdsReady(string placementId)
        {

        }

        // 	IUnityAdsListener stub
        public void OnUnityAdsDidError(string message)
        {

        }

        // 	IUnityAdsListener stub
        public void OnUnityAdsDidStart(string placementId)
        {

        }

        /// <summary>
        /// Check the result from Ads video.
        /// </summary>
        /// <param name="result">Result.</param>
        public void OnUnityAdsDidFinish(string placementId, ShowResult result)
        {
            if (result == ShowResult.Finished)
            {
                loadingCanvas.ShowLoadingCanvas(true, i18n.GetString("key_manaSaveFromAds"));
                mana.Amount += defaultManaAmount;
                SavePlayerMana(() =>
                {
                    adsCanvas.DisplayAds(false);
                    keyboardCanvas.EnableLetters();
                    loadingCanvas.ShowLoadingCanvas(false);
                    manaCanvas.AnimateArrowUp();
                });
            }
            bgAudioSource.UnPause();
        }

        // Remove the listener from UnityAds
        public void OnDestroy()
        {
            Advertisement.RemoveListener(this);
        }
    }
}