using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace PumpUI.Screens.Selection {
    public class SelectionScreen : Screen
    {
        [System.Serializable]
        public class OnSelectedEvent : UnityEvent<int, string> {}

        public Option[] options;
        public Sprite upArrow;
        public Sprite downArrow;
        public Sprite leftArrow;
        public OnSelectedEvent onSelected;
        private int _highlightIndex = 0;

        void Start()
        {
            OnClick(Buttons.Type.Up, () => {
                if(UpOption(_highlightIndex) == null) return;

                ChangeHighlighted(_highlightIndex - 1);
            });

            OnClick(Buttons.Type.Down, () => {
                if(DownOption(_highlightIndex) == null) return;

                ChangeHighlighted(_highlightIndex + 1);
            });

            OnClick(Buttons.Type.Left, () => {
                onSelected?.Invoke(_highlightIndex, options[_highlightIndex].gameObject.name);
                ChangeHighlighted(0);
            });

            ChangeHighlighted(0);
        }

        private void ChangeHighlighted(int newIndex)
        {
            var oldIndex = _highlightIndex;
            var oldHighlighted = options[oldIndex];
            var newHighlighted = options[newIndex];

            if(oldHighlighted == UpOption(newIndex)) {
                UpOption(oldIndex)?.SetArrow(null);
                oldHighlighted.SetArrow(upArrow);
                DownOption(newIndex)?.SetArrow(downArrow);
            } else {
                UpOption(newIndex)?.SetArrow(upArrow);
                oldHighlighted.SetArrow(downArrow);
                DownOption(oldIndex)?.SetArrow(null);
            }

            oldHighlighted.SetHighlight(false);
            newHighlighted.SetHighlight(true);

            _highlightIndex = newIndex;
        }

        private Option UpOption(int index) => index == 0 ? null : options[index + 1];

        private Option DownOption(int index) => index == (options.Length - 1) ? null : options[index + 1];
    }
}
