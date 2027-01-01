using Danmaku;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueWindow : MonoBehaviour
{
    class Portrait
    {
        public readonly Image Image;
        public readonly Vector2 Home;
        public readonly float Side;
        public bool Visible;
        public float Appear;
        public float Speak;

        public Portrait(Image image, float side)
        {
            Image = image;
            Home = image.rectTransform.anchoredPosition;
            Side = side;
        }

        public void Apply(PortraitCue cue)
        {
            if(cue.Sprite != null) Image.sprite = cue.Sprite;
            if(cue.State != PortraitState.Keep) Visible = cue.State == PortraitState.Show;
        }
    }

    [SerializeField] CanvasGroup _root;
    [SerializeField] Image _player;
    [SerializeField] Image _other;
    [SerializeField] TMP_Text _text;

    [SerializeField, Min(1)] int _fadeFrames = 15;
    [SerializeField, Range(0.01f, 1f)] float _followRate = 0.15f;       
    [SerializeField] Vector2 _listenOffset = new Vector2(60f, -60f);
    [SerializeField] Vector2 _exitOffset = new Vector2(300f, -300f);

    Portrait _left;
    Portrait _right;
    DialogueLine _shown;

    void Awake()
    {
        _left = new Portrait(_player, -1f);
        _right = new Portrait(_other, 1f);
        _root.alpha = 0f;
    }

    void LateUpdate()
    {
        if(Time.timeScale == 0f) return;

        DialogueLine line = Simulation.Line;
        if(line != _shown)
        {
            _shown = line;
            Show(line);
        }

        bool talking = line != null;
        _root.alpha = Mathf.MoveTowards(_root.alpha, talking ? 1f : 0f, 1f / _fadeFrames);

        Move(_left, talking, talking && line.IsPlayer);
        Move(_right, talking, talking && !line.IsPlayer);
    }

    void Show(DialogueLine line)
    {
        if(line == null)
        {
            _left.Visible = false;
            _right.Visible = false;
            return;
        }

        _text.text = line.Text;
        _left.Apply(line.Player);
        _right.Apply(line.Other);
    }

    void Move(Portrait p, bool talking, bool speaking)
    {
        if(p.Appear <= 0f) p.Speak = speaking ? 1f : 0f;
        else if(talking) p.Speak = Follow(p.Speak, speaking ? 1f : 0f);

        p.Appear = Follow(p.Appear, p.Visible ? 1f : 0f);
        p.Image.enabled = p.Appear > 0f;

        Vector2 exit = new Vector2(p.Side * _exitOffset.x, _exitOffset.y) * (1f - p.Appear);
        Vector2 listen = new Vector2(p.Side * _listenOffset.x, _listenOffset.y) * (1f - p.Speak);
        p.Image.rectTransform.anchoredPosition = p.Home + exit + listen;

        Color color = Color.Lerp(Color.gray, Color.white, p.Speak);
        color.a = p.Appear;
        p.Image.color = color;
    }

    float Follow(float value, float target)
    {
        value = Mathf.Lerp(value, target, _followRate);
        return Mathf.Abs(target - value) < 0.005f ? target : value;     // 거의 다 오면 딱 맞춤
    }
}
