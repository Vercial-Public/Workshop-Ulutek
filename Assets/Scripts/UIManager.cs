using TMPro;
using UnityEngine;

namespace Workshop
{
    public class UIManager : MonoBehaviour
    {
        [Header("Gostergeler")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text livesText;

        [Header("Oyun Sonu")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text finalScoreText;

        private void OnEnable()
        {
            GameManager.OnScoreChanged += SkorGuncelle;
            GameManager.OnLivesChanged += CanGuncelle;
            GameManager.OnGameOver += KaybettiGoster;
            GameManager.OnGameWon += KazandiGoster;
        }

        private void OnDisable()
        {
            GameManager.OnScoreChanged -= SkorGuncelle;
            GameManager.OnLivesChanged -= CanGuncelle;
            GameManager.OnGameOver -= KaybettiGoster;
            GameManager.OnGameWon -= KazandiGoster;
        }

        private void SkorGuncelle(int yeniSkor)
        {
            if (scoreText != null)
            {
                scoreText.text = "Skor: " + yeniSkor;
            }
        }

        private void CanGuncelle(int yeniCan)
        {
            if (livesText != null)
            {
                livesText.text = "Can: " + Mathf.Max(0, yeniCan);
            }
        }

        private void KaybettiGoster(int finalSkor)
        {
            PanelGoster("Oyun Bitti!", finalSkor);
        }

        private void KazandiGoster(int finalSkor)
        {
            PanelGoster("Kazandın!", finalSkor);
        }

        private void PanelGoster(string baslik, int finalSkor)
        {
            if (titleText != null)
            {
                titleText.text = baslik;
            }

            if (finalScoreText != null)
            {
                finalScoreText.text = "Skor: " + finalSkor;
            }

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }
    }
}
