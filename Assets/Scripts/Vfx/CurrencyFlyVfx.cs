using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace TestTabs.Vfx
{
    /// <summary>
    /// Проигрывает анимацию полета текста начисленной валюты.
    /// </summary>
    public sealed class CurrencyFlyVfx : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI valueLabel;
        [SerializeField, Min(0.05f)] private float duration = 0.65f;
        [SerializeField] private AnimationCurve heightCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        private CancellationTokenSource _playCts;

        public void Play(Vector3 startWorldPosition, Vector3 endWorldPosition, string text, Action<CurrencyFlyVfx> onCompleted)
        {
            if (valueLabel != null)
            {
                valueLabel.text = text;
            }

            CancelCurrent();
            gameObject.SetActive(true);
            transform.position = startWorldPosition;
            _playCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
            PlayAsync(startWorldPosition, endWorldPosition, onCompleted, _playCts.Token).Forget();
        }

        private async UniTaskVoid PlayAsync(Vector3 startWorldPosition, Vector3 endWorldPosition, Action<CurrencyFlyVfx> onCompleted, CancellationToken cancellationToken)
        {
            try
            {
                float time = 0f;

                while (time < duration)
                {
                    time += Time.deltaTime;
                    float progress = Mathf.Clamp01(time / duration);
                    float eased = heightCurve.Evaluate(progress);
                    transform.position = Vector3.Lerp(startWorldPosition, endWorldPosition, eased);
                    await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
                }

                transform.position = endWorldPosition;
                onCompleted?.Invoke(this);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private void CancelCurrent()
        {
            if (_playCts == null)
            {
                return;
            }

            _playCts.Cancel();
            _playCts.Dispose();
            _playCts = null;
        }

        private void OnDisable()
        {
            CancelCurrent();
        }

        private void OnDestroy()
        {
            CancelCurrent();
        }
    }
}
