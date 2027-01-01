using TMPro;
using UnityEngine;

namespace Danmaku
{
    public class BossHud : MonoBehaviour
    {
        [Header("이름 / 라이프 / 타이머")]
        [SerializeField] CanvasGroup _infoGroup;
        [SerializeField] TMP_Text _nameText;
        [SerializeField] GameObject[] _lifeIcons;
        [SerializeField] TMP_Text _timerText;
        [SerializeField, Range(0.01f, 1f)] float _timerFollow = 0.12f; 
        [SerializeField] int _fadeTicks = 20;

        [Header("스펠카드 이름")]
        [SerializeField] CanvasGroup _spellGroup;
        [SerializeField] TMP_Text _spellText;
        [SerializeField] float _slideDistance = 620f;
        [SerializeField] float _dropDistance = 820f;
        [SerializeField] int _slideTicks = 30;
        [SerializeField] int _holdTicks = 40;
        [SerializeField] int _riseTicks = 45;

        RectTransform _timerRect;
        Vector2 _timerHome;
        float _timerDrop;

        RectTransform _spellRect;
        Vector2 _spellHome;
        string _shownSpell;
        int _spellTick;

        void Awake()
        {
            _infoGroup.alpha = 0f;
            _timerText.enabled = false;
            _timerRect = _timerText.rectTransform;
            _timerHome = _timerRect.anchoredPosition;

            _spellRect = (RectTransform)_spellGroup.transform;
            _spellHome = _spellRect.anchoredPosition;
            _spellGroup.alpha = 0f;
        }

        void LateUpdate()
        {
            if(Time.timeScale == 0f) return;

            Boss boss = Simulation.Boss;
            bool show = boss != null;

            ShowInfo(boss, show);
            ShowTimer(show ? boss.TimeLeft : -1);
            ShowSpell(show ? boss.SpellName : null);
            MoveTimer();
        }

        void ShowInfo(Boss boss, bool show)
        {
            _infoGroup.alpha = Fade(_infoGroup.alpha, show);
            if(!show) return;

            _nameText.text = boss.DisplayName;
            for(int i=0; i<_lifeIcons.Length; i++)
                _lifeIcons[i].SetActive(i < boss.LivesLeft);
        }

        void ShowTimer(int ticks)
        {
            _timerText.enabled = ticks >= 0;
            if(ticks < 0) return;

            _timerText.SetText("<mspace=0.6em>{0:00.00}</mspace>", ticks / 60f);
        }

        void ShowSpell(string spell)
        {
            if(spell != _shownSpell)
            {
                _shownSpell = spell;
                _spellTick = 0;
                if(spell != null) _spellText.text = spell;
            }

            if(spell == null)
            {
                _spellGroup.alpha = Fade(_spellGroup.alpha, false);
                return;
            }

            _spellTick++;
            float slide = Mathf.Clamp01((float)_spellTick / _slideTicks);
            slide = 1f - Mathf.Pow(1f - slide, 3f);
            float rise = Mathf.SmoothStep(0f, 1f, (float)(_spellTick - _slideTicks - _holdTicks) / _riseTicks);

            _spellGroup.alpha = 1f;
            _spellRect.anchoredPosition = _spellHome
                + new Vector2(_slideDistance * (1f - slide), -_dropDistance * (1f - rise));
        }

        void MoveTimer()
        {
            bool down = _shownSpell != null && _spellTick > _slideTicks + _holdTicks;
            _timerDrop = Mathf.Lerp(_timerDrop, down ? 1f : 0f, _timerFollow);
            _timerRect.anchoredPosition = _timerHome + Vector2.down * (_spellRect.rect.height * _timerDrop);
        }

        float Fade(float alpha, bool show) => Mathf.MoveTowards(alpha, show ? 1f : 0f, 1f / _fadeTicks);
    }
}