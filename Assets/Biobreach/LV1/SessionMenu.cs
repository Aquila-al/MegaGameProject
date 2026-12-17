using UnityEngine;
using UnityEngine.SceneManagement;

namespace Biobreach.LV1
{
    // IMGUI может вызываться несколько раз за кадр. Команды обрабатываем один раз в Tick.
    public sealed class SessionMenu
    {
        readonly Mission mission;
        readonly CalistoAudio audio;
        bool continueRequested, quitRequested, leaving;

        public SessionMenu(Mission mission, CalistoAudio audio)
        {
            this.mission = mission;
            this.audio = audio;
        }

        public void Continue() => continueRequested = true;
        public void Quit() => quitRequested = true;

        public bool Handle()
        {
            if (leaving) return true;
            if (quitRequested)
            {
                leaving = true;
                audio.Save();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                return true;
            }
            if (!mission.Stopped) return false;
            ShowResult();
            if (!continueRequested && !Input.GetKeyDown(KeyCode.Return) &&
                !Input.GetKeyDown(KeyCode.KeypadEnter)) return true;

            continueRequested = false;
            if (mission.Stage == Mission.Phase.Victory)
            {
                leaving = true;
                audio.Save();
                Time.timeScale = 1;
                // Новый SceneContext создаст чистые пулы, инвентарь и таймер.
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
            }
            else
            {
                mission.Retry();
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            return true;
        }

        public void ShowResult()
        {
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
