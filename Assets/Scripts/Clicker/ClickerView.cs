using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TestTabs.Clicker
{
    /// <summary>
    /// Отображает вкладку кликера и воспроизводит визуальный и звуковой отклик на сбор.
    /// </summary>
    public sealed class ClickerView : MonoBehaviour
    {
        [Header("Texts")]
        [SerializeField] private TextMeshProUGUI currencyLabel;
        [SerializeField] private TextMeshProUGUI energyLabel;

        [Header("Click button")]
        [SerializeField] private Button clickButton;
        [SerializeField] private RectTransform clickButtonTransform;
        [SerializeField, Min(0.01f)] private float buttonPunchDuration = 0.12f;
        [SerializeField, Min(0f)] private float buttonPunchScale = 0.1f;

        [Header("VFX/SFX")]
        [SerializeField] private ParticleSystem clickParticles;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip clickClip;
        [SerializeField] private RectTransform currencyFlyStart;
        [SerializeField] private RectTransform currencyFlyEnd;

        private CancellationTokenSource _buttonPunchCts;

        public event Action ClickRequested;

        public Vector3 CurrencyFlyStartPosition => currencyFlyStart != null ? currencyFlyStart.position : clickButtonTransform.position;
        public Vector3 CurrencyFlyEndPosition => currencyFlyEnd != null ? currencyFlyEnd.position : currencyLabel.transform.position;
        public bool IsVisible => gameObject.activeInHierarchy;

        public void Initialize()
        {
            clickButton.onClick.AddListener(OnClickButtonClicked);
        }

        public void Dispose()
        {
            clickButton.onClick.RemoveListener(OnClickButtonClicked);
            CancelButtonPunch();
        }

        public void SetCurrency(int value)
        {
            currencyLabel.text = value.ToString();
        }

        public void SetEnergy(int value, int maxValue)
        {
            energyLabel.text = $"{value}/{maxValue}";
        }

        public void PlayClickFeedback()
        {
            if (!IsVisible)
            {
                return;
            }

            if (clickParticles != null)
            {
                clickParticles.Play(true);
            }

            if (audioSource != null)
            {
                if (clickClip != null)
                {
                    audioSource.PlayOneShot(clickClip);
                }
                else if (audioSource.clip != null)
                {
                    audioSource.Play();
                }
            }

            if (clickButtonTransform != null)
            {
                CancelButtonPunch();
                _buttonPunchCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
                PunchButtonAsync(_buttonPunchCts.Token).Forget();
            }
        }

        private async UniTaskVoid PunchButtonAsync(CancellationToken cancellationToken)
        {
            Vector3 baseScale = Vector3.one;
            Vector3 punchScale = baseScale * (1f + buttonPunchScale);
            float halfDuration = buttonPunchDuration * 0.5f;

            try
            {
                float time = 0f;

                while (time < halfDuration)
                {
                    time += Time.deltaTime;
                    clickButtonTransform.localScale = Vector3.Lerp(baseScale, punchScale, time / halfDuration);
                    await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
                }

                time = 0f;

                while (time < halfDuration)
                {
                    time += Time.deltaTime;
                    clickButtonTransform.localScale = Vector3.Lerp(punchScale, baseScale, time / halfDuration);
                    await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
                }

                clickButtonTransform.localScale = baseScale;
            }
            catch (OperationCanceledException)
            {
                if (clickButtonTransform != null)
                {
                    clickButtonTransform.localScale = baseScale;
                }
            }
        }

        private void CancelButtonPunch()
        {
            if (_buttonPunchCts == null)
            {
                return;
            }

            _buttonPunchCts.Cancel();
            _buttonPunchCts.Dispose();
            _buttonPunchCts = null;
        }

        private void OnDestroy()
        {
            CancelButtonPunch();
        }

        private void OnClickButtonClicked()
        {
            ClickRequested?.Invoke();
        }
    }
}
