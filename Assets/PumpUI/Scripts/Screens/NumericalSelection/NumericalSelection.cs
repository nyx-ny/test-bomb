using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Text;

namespace PumpUI.Screens.NumericalSelection {
    public class NumericalSelection : Redirect
    {
        public GameObject optionParent;
        [HideInInspector]
        public NumericalOption[] options;
        private int _highlightIndex = 0;

        void Start()
        {
            options = optionParent.GetComponentsInChildren<NumericalOption>();

            OnClick(Buttons.Type.Up, () => CurrentOption().Add());
            OnClick(Buttons.Type.Down, () => CurrentOption().Subtract());
            OnClick(Buttons.Type.Left, () => {
                var left = LeftOption();
                if(left == null) return;

                left.SetHighlight(true);
                CurrentOption().SetHighlight(false);
                _highlightIndex--;
            });
            OnClick(Buttons.Type.Right, () => {
                var right = RightOption();
                if(right == null) return;

                right.SetHighlight(true);
                CurrentOption().SetHighlight(false);
                _highlightIndex++;
            });

            ResetUI();
        }

        public string GetValue()
        {
            var concatenatedValues = new StringBuilder();

            foreach (var option in options)
            {
                int value = option.GetValue();
                concatenatedValues.Append(value.ToString());
            }

            return concatenatedValues.ToString();
        }

        private void ResetUI()
        {
            CurrentOption().SetHighlight(false);
            _highlightIndex = 0;
            CurrentOption().SetHighlight(true);
        }

        private NumericalOption LeftOption() => _highlightIndex == 0 ? null : options[_highlightIndex - 1];

        private NumericalOption RightOption() => _highlightIndex == (options.Length - 1) ? null : options[_highlightIndex + 1];

        private NumericalOption CurrentOption() => options[_highlightIndex];
    }
}
