using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace PumpUI.Screens.Selection {
    public class Selection : Redirect
    {
        [System.Serializable]
        public class OnSelectedEvent : UnityEvent<int, string> {}
        [Header("Arrows")]

        public Sprite upArrow;
        public Sprite downArrow;
        public Sprite leftArrow;
        public OnSelectedEvent onSelected;
        public GameObject optionParent;
        [HideInInspector]
        public Option[] options;
        private string _selectedName;
        private int _highlightIndex = 0;

        void Start()
        {
            options = optionParent.GetComponentsInChildren<Option>(true);

            OnClick(Buttons.Type.Up, () => {
                if(UpOption(_highlightIndex) == null) return;

                ChangeHighlighted(_highlightIndex - 1);
            });

            OnClick(Buttons.Type.Down, () => {
                if(DownOption(_highlightIndex) == null) return;

                ChangeHighlighted(_highlightIndex + 1);
            });

            OnClick(Buttons.Type.Left, () => {
                var selected = options[_highlightIndex];
                _selectedName = selected.gameObject.name;
                selected.Select();
                ResetUI();
            });

            ResetUI();
        }

        public string GetValue() => _selectedName;

        private void ResetUI()
        {
            foreach (var option in options) { option.TurnOff(); }

            _highlightIndex = 0;
            var current = options[_highlightIndex];

            current.TurnOnWithArrow(leftArrow);
            current.SetHighlight(true);

            var down = DownOption(_highlightIndex);
            down?.TurnOnWithArrow(downArrow);
            down?.SetHighlight(false);

            var downDown = DownOption(_highlightIndex + 1);
            downDown?.gameObject.SetActive(true);
            downDown?.TurnArrowOff();
            downDown?.SetHighlight(false);
        }

        private void ChangeHighlighted(int newIndex)
        {
            var oldIndex = _highlightIndex;
            var oldHighlighted = options[oldIndex];
            var newHighlighted = options[newIndex];
            newHighlighted.TurnOnWithArrow(leftArrow);

            if(oldHighlighted == UpOption(newIndex)) {
                if(DownOption(newIndex) == null)
                {
                    UpOption(oldIndex)?.TurnArrowOff();
                } else {
                    UpOption(oldIndex)?.TurnOff();
                }

                oldHighlighted.TurnOnWithArrow(upArrow);
                DownOption(newIndex)?.TurnOnWithArrow(downArrow);
            } else { // when oldHighlighted == DownOption(newIndex)
                if(UpOption(newIndex) == null)
                {
                    DownOption(oldIndex)?.TurnArrowOff();
                } else {
                    DownOption(oldIndex)?.TurnOff();
                }
                oldHighlighted.TurnOnWithArrow(downArrow);
                UpOption(newIndex)?.TurnOnWithArrow(upArrow);
            }

            oldHighlighted.SetHighlight(false);
            newHighlighted.SetHighlight(true);

            _highlightIndex = newIndex;
        }

        private Option UpOption(int index) => index == 0 ? null : options[index - 1];

        private Option DownOption(int index) => index == (options.Length - 1) ? null : options[index + 1];
    }
}
