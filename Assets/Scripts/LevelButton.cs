using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum LevelState { Locked, Current, Completed }

public class LevelButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _background;
    [SerializeField] private TMP_Text _label;

    [Header("Sprites")]
    [SerializeField] private Sprite _current;      // level
    [SerializeField] private Sprite _completed;    // level_compl
    [SerializeField] private Sprite _locked;       // level_blocked
    [SerializeField] private bool _hideNumberWhenLocked = true;

    public void Setup(int number, LevelState state, Action<int> onClick)
    {
        _label.SetText("{0}", number);
        _label.gameObject.SetActive(!(state == LevelState.Locked && _hideNumberWhenLocked));

        _background.sprite = state switch
        {
            LevelState.Completed => _completed,
            LevelState.Locked    => _locked,
            _                    => _current
        };

        _button.interactable = state != LevelState.Locked;
        _button.onClick.RemoveAllListeners();
        if (state != LevelState.Locked)
            _button.onClick.AddListener(() => onClick(number));
    }
}