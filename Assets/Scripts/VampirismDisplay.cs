using UnityEngine;
using UnityEngine.UI;

public class VampirismDisplay : MonoBehaviour
{
    private const float FullFillAmount = 1f;

    [SerializeField] private VampirismAbility _vampirismAbility;
    [SerializeField] private Image _barImage;
    [SerializeField] private SpriteRenderer _areaSprite;

    private void Awake()
    {
        if (_areaSprite != null)
        {
            _areaSprite.enabled = false;
        }
    }

    private void OnEnable()
    {
        _vampirismAbility.RatioChanged += OnRatioChanged;
        _vampirismAbility.Started += OnStarted;
        _vampirismAbility.Ended += OnEnded;
    }

    private void OnDisable()
    {
        _vampirismAbility.RatioChanged -= OnRatioChanged;
        _vampirismAbility.Started -= OnStarted;
        _vampirismAbility.Ended -= OnEnded;
    }

    private void Start()
    {
        _barImage.fillAmount = FullFillAmount;
    }

    private void OnRatioChanged(float ratio)
    {
        _barImage.fillAmount = ratio;
    }

    private void OnStarted()
    {
        if (_areaSprite != null)
        {
            _areaSprite.enabled = true;
        }
    }

    private void OnEnded()
    {
        if (_areaSprite != null)
        {
            _areaSprite.enabled = false;
        }
    }
}