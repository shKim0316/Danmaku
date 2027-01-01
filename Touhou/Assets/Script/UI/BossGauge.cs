using UnityEngine;
using UnityEngine.UI;

namespace Danmaku
{
    public class BossGauge : MonoBehaviour
    {
        [SerializeField] CanvasGroup _group;
        [SerializeField] Image _fillImage;
        [SerializeField] RectTransform _mark;

        [SerializeField] int _refillTicks = 40;
        [SerializeField] int _fadeTicks = 20;
        [SerializeField, Range(0f, 1f)] float _dropRate = 0.1f;

        Boss _boss;
        float _fill;

        void Awake()
        {
            _boss = GetComponentInParent<Boss>();
        }

        void OnEnable()
        {
            _fill = 0f;
            _fillImage.fillAmount = 0f;
            _group.alpha = 0f;
        }

        void LateUpdate()
        {
            if(Time.timeScale == 0f) return;

            bool show = _boss.ShowGauge;
            _group.alpha = Mathf.MoveTowards(_group.alpha, show ? 1f : 0f, 1f / _fadeTicks);
            if(!show) return;

            float target = _boss.HpRatio;
            _fill = target > _fill
                ? Mathf.MoveTowards(_fill, target, 1f / _refillTicks)
                : Mathf.Lerp(_fill, target, _dropRate);
            _fillImage.fillAmount = _fill;

            _mark.gameObject.SetActive(_boss.SpellMark > 0f);
            _mark.localRotation = Quaternion.Euler(0f, 0f, _boss.SpellMark * 360f);
        }
    }
}
